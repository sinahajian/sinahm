import importlib.util
import os
from pathlib import Path
import subprocess
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('validate', ROOT / 'scripts/validate-seo-deploy.py')
validation = importlib.util.module_from_spec(spec)
spec.loader.exec_module(validation)


class SettingsTests(unittest.TestCase):
    def setUp(self):
        self.settings = dict(SITE_URL='https://portfolio.example', SEO_API_BASE_URL='https://portfolio.example/api',
                             DEPLOY_HOST='host.example', DEPLOY_USER='deploy', DEPLOY_PATH='/srv/portfolio',
                             SSH_KEY='fake-key', KNOWN_HOSTS='verified-host-key')

    def test_valid_configuration(self):
        validation.validate(self.settings)

    def test_missing_secret_fails_before_deploy(self):
        del self.settings['SSH_KEY']
        with self.assertRaisesRegex(ValueError, 'Missing SSH_KEY'):
            validation.validate(self.settings)

    def test_unreachable_fallback_is_not_allowed(self):
        self.settings['SEO_API_BASE_URL'] = ''
        with self.assertRaises(ValueError):
            validation.validate(self.settings)

    def test_unsafe_urls_and_ssh_destinations_are_rejected(self):
        for field, value in [('SITE_URL', 'http://example.test'), ('SITE_URL', 'https://example.test/subdir'),
                             ('SEO_API_BASE_URL', 'https://user:pass@example.test/api'),
                             ('DEPLOY_HOST', '-oProxyCommand=bad'), ('DEPLOY_USER', 'user;bad'),
                             ('DEPLOY_PATH', 'relative/path')]:
            with self.subTest(field=field, value=value):
                settings = {**self.settings, field: value}
                with self.assertRaises(ValueError):
                    validation.validate(settings)


class DeployScriptTests(unittest.TestCase):
    def run_deploy(self, fail_checks=False, fail_start=False):
        with tempfile.TemporaryDirectory() as temporary:
            directory = Path(temporary)
            (directory / 'docker-compose.yml').write_text('services: {}\n')
            executable = directory / 'bin'
            executable.mkdir()
            # Simulate Docker/SSH host behavior; never touch a real container or image.
            (executable / 'docker').write_text('''#!/bin/bash
printf '%s\\n' "$*" >> "$TEST_LOG"
case "$*" in
  *"ps -q web") echo previous-container ;;
  "inspect --format {{.Image}} previous-container") echo sha256:previous ;;
  load) cat >/dev/null ;;
  *"--force-recreate web") [[ "$FAIL_START" != true ]] ;;
  *"exec -T web"*) [[ "$FAIL_CHECKS" != true ]] ;;
esac
''')
            # macOS lacks flock; the production host requires it. This mock is only for shell flow.
            (executable / 'flock').write_text('#!/bin/bash\nexit 0\n')
            (executable / 'sleep').write_text('#!/bin/bash\nexit 0\n')
            (executable / 'gzip').write_text('#!/bin/bash\nexit 0\n')
            for file in executable.iterdir():
                file.chmod(0o755)
            env = {**os.environ, 'PATH': str(executable) + ':' + os.environ['PATH'],
                   'TEST_LOG': str(directory / 'calls'), 'FAIL_CHECKS': str(fail_checks).lower(),
                   'FAIL_START': str(fail_start).lower()}
            # The mocked gzip does not read a real archive; the cleanup path is unused and unique.
            result = subprocess.run(['bash', str(ROOT / 'scripts/deploy-seo.sh'), str(directory),
                                     'sinahm-web:seo-123-1', '/tmp/sinahm-seo-123-1.tar.gz'], env=env,
                                    capture_output=True, text=True)
            return result.returncode, (directory / '.seo-web.override.yml').read_text(), (directory / 'calls').read_text()

    def test_success_only_replaces_web(self):
        status, override, calls = self.run_deploy()
        self.assertEqual(status, 0)
        self.assertIn('image: sinahm-web:seo-123-1', override)
        self.assertIn('up -d --no-deps --no-build --force-recreate web', calls)
        self.assertNotIn('down', calls)

    def test_failed_checks_restore_previous_image(self):
        status, override, calls = self.run_deploy(fail_checks=True)
        self.assertNotEqual(status, 0)
        self.assertIn('image: sha256:previous', override)
        self.assertIn('up -d --no-deps --no-build web', calls)

    def test_failed_container_start_restores_previous_image(self):
        status, override, calls = self.run_deploy(fail_start=True)
        self.assertNotEqual(status, 0)
        self.assertIn('image: sha256:previous', override)


if __name__ == '__main__':
    unittest.main()
