#!/usr/bin/env python3
"""Real HTTP/PostgreSQL admin checks. Requires .NET SDK, Docker and postgres:17-alpine.
Creates its own container, credentials and database; removes them on success or failure.
No existing database, application secrets or external publishing service is used.
"""
import base64
import copy
import hashlib
import hmac
import json
import os
from pathlib import Path
import secrets
import socket
import subprocess
import tempfile
import time
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen

ROOT = Path(__file__).resolve().parents[2]
RESOURCES = ['profiles', 'skills', 'projects', 'educations', 'certifications', 'languages',
             'favorite-books', 'researches', 'work-experiences', 'contacts',
             'custom-sections', 'custom-section-items', 'supported-languages']


def command(*args):
    return subprocess.check_output(args, cwd=ROOT, text=True, stderr=subprocess.STDOUT).strip()


def canonical(value):
    if isinstance(value, dict):
        return {key: canonical(item) for key, item in value.items() if key != 'id'}
    if isinstance(value, list):
        result = [canonical(item) for item in value]
        if result and isinstance(result[0], dict) and 'langCode' in result[0]:
            result.sort(key=lambda item: item['langCode'])
        return result
    return value


class Checks:
    def __init__(self, base, key, password):
        self.base, self.key, self.password = base, key, password
        self.token = None
        self.count = 0

    def call(self, method, path, body=None, status=200, token=True):
        headers = {'Content-Type': 'application/json'}
        credential = self.token if token is True else token
        if credential:
            headers['Authorization'] = f'Bearer {credential}'
        request = Request(self.base + path, json.dumps(body).encode() if body is not None else None,
                          headers, method=method)
        try:
            response = urlopen(request, timeout=15)
        except HTTPError as error:
            response = error
        data = response.read()
        assert response.status == status, f'{method} {path}: expected {status}, got {response.status}: {data[:500]!r}'
        self.count += 1
        return json.loads(data) if data else None

    def create(self, resource, body):
        return self.call('POST', f'/api/admin/{resource}', body, 201)['id']

    def update(self, resource, identifier, body):
        self.call('PUT', f'/api/admin/{resource}/{identifier}', body, 204)

    def get(self, resource, identifier):
        return self.call('GET', f'/api/admin/{resource}/{identifier}')

    def delete(self, resource, identifier, status=204):
        return self.call('DELETE', f'/api/admin/{resource}/{identifier}', status=status)

    def translations(self, **fields):
        return [dict(langCode=code, **{key: (f'{code} {value}' if isinstance(value, str) else value)
                                     for key, value in fields.items()}) for code in ['en', 'de', 'fa', 'fr']]

    def expired_token(self):
        def encode(data):
            return base64.urlsafe_b64encode(json.dumps(data).encode()).rstrip(b'=')
        header = encode({'alg': 'HS256', 'typ': 'JWT'})
        claims = encode({'sub': '1', 'iss': 'admin-checks', 'aud': 'admin-checks',
                         'nbf': int(time.time()) - 3600, 'exp': int(time.time()) - 600})
        content = header + b'.' + claims
        signature = base64.urlsafe_b64encode(hmac.new(self.key.encode(), content, hashlib.sha256).digest()).rstrip(b'=')
        return (content + b'.' + signature).decode()

    def run(self):
        self.call('POST', '/api/auth/login', {'userName': 'admin', 'password': 'wrong-password'}, 401, token=False)
        self.token = self.call('POST', '/api/auth/login', {'userName': 'admin', 'password': self.password}, token=False)['accessToken']
        for resource in RESOURCES:
            for method, suffix, body in [('GET', '', None), ('GET', '/1', None), ('POST', '', {}),
                                         ('PUT', '/1', {}), ('DELETE', '/1', None)]:
                self.call(method, f'/api/admin/{resource}{suffix}', body, 401, token=False)
        for method, path in [('POST', '/api/admin/users'), ('DELETE', '/api/admin/users/1'),
                             ('PUT', '/api/admin/users/me/password')]:
            self.call(method, path, {} if method != 'DELETE' else None, 401, token=False)
        for path in ['/api/admin/users', '/api/admin/projects']:
            self.call('GET', path, status=401, token='invalid-token')
            self.call('GET', path, status=401, token=self.expired_token())
        self.call('GET', '/api/admin/users', status=401, token=self.token[:-12] + 'abcdefghijkl')
        print('PASS invalid login, missing/tampered/expired JWT and protected CRUD routes', flush=True)

        language_ids = {}
        for index, code in enumerate(['en', 'de', 'fa', 'fr']):
            language_ids[code] = self.create('supported-languages', dict(code=code, name=code,
                nativeName=code, isDefault=code == 'en', isEnabled=code != 'fr', isRtl=code == 'fa',
                displayOrder=index, isVisible=True))
        sortable = dict(displayOrder=5, isVisible=True)
        skill = dict(sortable, parentId=None, level='Advanced', iconUrl=None,
                     translations=self.translations(name='Skill', description='Description'))
        skill_id = self.create('skills', skill)
        section = dict(sortable, slug='admin-checks', iconUrl=None, coverImageUrl=None, images=[],
                       externalUrl=None, showInDock=True, translations=self.translations(name='Section', shortDescription='Summary', description='Details'))
        section_id = self.create('custom-sections', section)
        fixtures = {
            'profiles': dict(sortable, firstName='Admin', lastName='Checks', displayName=None, isAvailable=True,
                photoUrl=None, translations=self.translations(title='Developer', description='Summary', aboutMe='About', location='Berlin', hobbies=['Reading'], resumeUrl=None)),
            'skills': dict(skill, parentId=skill_id),
            'projects': dict(sortable, technologySkillIds=[skill_id], architectureSkillIds=[skill_id], androidUrl=None,
                iosUrl=None, gitHubUrl='https://example.com/code', demoUrl=None, websiteUrl=None, coverImageUrl=None,
                images=['/media/test.png'], startDate='2025-01-02', endDate=None, status='InProgress', type='Personal',
                isFeatured=True, translations=self.translations(name='Project', shortDescription='Summary', description='Description', overview='Overview', myResponsibilities=None)),
            'educations': dict(sortable, startDate=2020, endDate=None, grade=None, instituteLogoUrl=None,
                translations=self.translations(instituteName='Institute', degreeName='Degree', fieldOfStudy='Computing', description=None)),
            'certifications': dict(sortable, institute='Institute', level=None, issueDate='2025-01-02', expirationDate=None,
                credentialId='test', credentialUrl=None, imageUrl=None, translations=self.translations(name='Certificate', description=None)),
            'languages': dict(sortable, name='German', level='B1', certificate=None),
            'favorite-books': dict(sortable, coverImageUrl='/media/book.png', author='Author', translations=self.translations(title='Book', notes='Notes')),
            'researches': dict(sortable, authors=['Author'], publisher=None, conferenceName=None, doi=None, publicationUrl=None,
                gitHubUrl=None, publicationDate=None, status='InProgress', translations=self.translations(title='Research', abstract='Abstract', keywords=['keyword'])),
            'work-experiences': dict(sortable, companyName='Company', startDate='2024-01-01', endDate=None,
                companyLogoUrl=None, companyWebsite=None, skillIds=[skill_id], translations=self.translations(jobTitle='Developer', location='Berlin', description='Description', responsibilities=['Build'], achievements=['Ship'])),
            'contacts': dict(sortable, type='Email', value='test@example.com', url='mailto:test@example.com'),
            'custom-sections': dict(section, slug='second-section'),
            'custom-section-items': dict(sortable, customSectionId=section_id, imageUrl=None, link=None,
                translations=self.translations(title='Item', description='Description')),
        }
        identifiers = {}
        for resource, body in fixtures.items():
            identifier = identifiers[resource] = self.create(resource, body)
            actual = self.get(resource, identifier)
            assert canonical(actual) == canonical(body), f'{resource}: create/read lost fields'
            assert any(row['id'] == identifier for row in self.call('GET', f'/api/admin/{resource}'))
            # Saving an unchanged GET must preserve all fields, hidden links and disabled-language translations.
            self.update(resource, identifier, actual)
            assert canonical(self.get(resource, identifier)) == canonical(body), f'{resource}: unchanged save lost fields'
            changed = copy.deepcopy(body)
            changed['displayOrder'] = -5
            changed['isVisible'] = False
            if 'translations' in changed:
                for translation in changed['translations']:
                    first_text = next(key for key, value in translation.items() if key != 'langCode' and isinstance(value, str))
                    translation[first_text] += ' updated'
            self.update(resource, identifier, changed)
            assert canonical(self.get(resource, identifier)) == canonical(changed), f'{resource}: update did not persist'
            assert any(row['id'] == identifier and not row['isVisible'] for row in self.call('GET', f'/api/admin/{resource}'))
            self.call('GET', f'/api/admin/{resource}/2147483647', status=404)
        print('PASS create/read/update for every content resource, all translations and hidden records', flush=True)

        # All public list endpoints must exclude hidden records.
        for resource in fixtures:
            if resource in ['profiles', 'custom-section-items']:
                continue
            public_rows = self.call('GET', f'/api/{resource}?lang=en')
            assert identifiers[resource] not in [row['id'] for row in public_rows], f'{resource}: hidden record leaked'
        self.call('GET', '/api/profile?lang=en', status=404)
        self.call('GET', f'/api/projects/{identifiers["projects"]}?lang=en', status=404)
        self.call('GET', '/api/custom-sections/second-section?lang=en', status=404)
        assert self.call('GET', '/api/custom-sections/admin-checks?lang=en')['items'] == []

        project_id = identifiers['projects']
        project = copy.deepcopy(fixtures['projects'])
        self.update('projects', project_id, project)
        for code in ['en', 'de', 'fa']:
            assert self.call('GET', f'/api/projects/{project_id}?lang={code}')['name'] == f'{code} Project'
        assert self.call('GET', f'/api/projects/{project_id}?lang=fr')['name'] == 'en Project'
        assert self.call('GET', f'/api/projects/{project_id}?lang=unknown')['name'] == 'en Project'
        earlier = self.create('projects', dict(project, displayOrder=-10))
        assert [row['id'] for row in self.call('GET', '/api/projects?lang=en')] == [earlier, project_id]
        project['translations'][0]['name'] = 'Published update'
        self.update('projects', project_id, project)
        assert self.call('GET', f'/api/projects/{project_id}?lang=en')['name'] == 'Published update'
        self.delete('projects', earlier)
        print('PASS public visibility, ordering, translation fallback and immediate content updates', flush=True)

        # Failed validation must not partially persist changes.
        invalid = copy.deepcopy(project)
        invalid['endDate'] = '2020-01-01'
        self.call('PUT', f'/api/admin/projects/{project_id}', invalid, 400)
        assert self.get('projects', project_id)['endDate'] is None
        self.delete('supported-languages', language_ids['en'], 409)
        self.delete('supported-languages', language_ids['fr'], 409)
        german = self.get('supported-languages', language_ids['de'])
        german['isDefault'] = True
        self.update('supported-languages', language_ids['de'], german)
        assert not self.get('supported-languages', language_ids['en'])['isDefault']
        german['isEnabled'] = False
        self.call('PUT', f'/api/admin/supported-languages/{language_ids["de"]}', german, 400)
        # A language referenced only by a book must also be protected.
        spanish_id = self.create('supported-languages', dict(sortable, code='es', name='Spanish', nativeName='Español', isDefault=False, isEnabled=False, isRtl=False))
        book_id = identifiers['favorite-books']
        book = self.get('favorite-books', book_id)
        book['translations'].append(dict(langCode='es', title='Libro', notes='Notas'))
        self.update('favorite-books', book_id, book)
        self.delete('supported-languages', spanish_id, 409)
        print('PASS validation atomicity, default-language switching and language deletion protection', flush=True)

        user_id = self.create('users', {'userName': 'second-admin', 'password': self.password})
        self.call('POST', '/api/admin/users', {'userName': 'second-admin', 'password': self.password}, 409)
        self.call('PUT', '/api/admin/users/me/password', {'currentPassword': 'wrong', 'newPassword': self.password + '-new'}, 400)
        self.call('PUT', '/api/admin/users/me/password', {'currentPassword': self.password, 'newPassword': self.password + '-new'}, 204)
        self.call('POST', '/api/auth/login', {'userName': 'admin', 'password': self.password}, 401, token=False)
        self.call('POST', '/api/auth/login', {'userName': 'admin', 'password': self.password + '-new'}, token=False)
        self.delete('users', user_id)
        only_user = self.call('GET', '/api/admin/users')[0]
        self.delete('users', only_user['id'], 409)
        print('PASS user creation/conflicts, password change/login and last-account protection', flush=True)

        # Delete dependants before the referenced resources.
        for resource in ['custom-section-items', 'projects', 'work-experiences', 'skills', 'profiles',
                         'educations', 'certifications', 'languages', 'favorite-books', 'researches',
                         'contacts', 'custom-sections']:
            self.delete(resource, identifiers[resource])
            self.call('GET', f'/api/admin/{resource}/{identifiers[resource]}', status=404)
        self.delete('supported-languages', spanish_id)
        # Verify the documented custom-section cascade on real rows.
        item = copy.deepcopy(fixtures['custom-section-items'])
        item_id = self.create('custom-section-items', item)
        self.delete('custom-sections', section_id)
        self.call('GET', f'/api/admin/custom-section-items/{item_id}', status=404)
        self.delete('skills', skill_id)
        print(f'PASS deletion and section-item cascade; {self.count} HTTP assertions passed', flush=True)


def main():
    name = 'sinahm-admin-checks-' + secrets.token_hex(5)
    password, key = secrets.token_urlsafe(24), secrets.token_urlsafe(48)
    app = None
    container_started = False
    with tempfile.TemporaryDirectory(prefix='sinahm-admin-checks-') as temporary:
        log = Path(temporary) / 'api.log'
        try:
            print('Building API…', flush=True)
            command('dotnet', 'build', 'Presentation.Api', '--no-restore', '--disable-build-servers', '-m:1', '-p:UseSharedCompilation=false')
            command('docker', 'run', '--pull=never', '-d', '--name', name, '-e', f'POSTGRES_PASSWORD={password}',
                    '-e', 'POSTGRES_DB=admin_checks', '-p', '127.0.0.1::5432', 'postgres:17-alpine')
            container_started = True
            port = command('docker', 'port', name, '5432/tcp').rsplit(':', 1)[1]
            for _ in range(60):
                if subprocess.run(['docker', 'exec', name, 'pg_isready', '-U', 'postgres'], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL).returncode == 0:
                    break
                time.sleep(.5)
            else:
                raise RuntimeError('Temporary PostgreSQL did not become ready.')
            with socket.socket() as server_socket:
                server_socket.bind(('127.0.0.1', 0))
                api_port = server_socket.getsockname()[1]
            base = f'http://127.0.0.1:{api_port}'
            env = dict(os.environ, ASPNETCORE_ENVIRONMENT='Production', DOTNET_ENVIRONMENT='Production',
                ASPNETCORE_URLS=base, ConnectionStrings__Default=f'Host=127.0.0.1;Port={port};Database=admin_checks;Username=postgres;Password={password}',
                Jwt__Issuer='admin-checks', Jwt__Audience='admin-checks', Jwt__Key=key,
                AdminSeed__UserName='admin', AdminSeed__Password=password, Database__MigrateOnStartup='true',
                ResumeSeed__Enabled='false', ContentPublishing__Enabled='false', ForwardedHeaders__Enabled='true',
                Logging__LogLevel__Default='Warning')
            with log.open('w') as output:
                app = subprocess.Popen(['dotnet', str(ROOT / 'Presentation.Api/bin/Debug/net11.0/Presentation.Api.dll')], cwd=ROOT / 'Presentation.Api', env=env, stdout=output, stderr=output)
                for _ in range(120):
                    if app.poll() is not None:
                        raise RuntimeError('API exited during startup.\n' + log.read_text()[-4000:])
                    try:
                        if urlopen(base + '/health', timeout=1).status == 200:
                            break
                    except (URLError, TimeoutError):
                        pass
                    time.sleep(.5)
                else:
                    raise RuntimeError('API did not become healthy.\n' + log.read_text()[-4000:])
                Checks(base, key, password).run()
        finally:
            if app is not None:
                app.terminate()
                try:
                    app.wait(timeout=10)
                except subprocess.TimeoutExpired:
                    app.kill()
                    app.wait()
            if container_started:
                command('docker', 'rm', '-f', name)
            print('Temporary API and database cleaned up.', flush=True)


if __name__ == '__main__':
    main()
