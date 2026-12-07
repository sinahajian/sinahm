import { spawn } from 'node:child_process';
import { mkdtemp, symlink, rm } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const projectDirectory = dirname(dirname(fileURLToPath(import.meta.url)));
const command = process.argv[2] || 'dev';

// Vite treats "#" as a URL fragment. This workspace has a "C#" parent folder.
// A temporary symlink gives the tools a safe path. Source files and dist still
// belong to the repository. Node must preserve this path for Vite's own modules.
if (/[#?]/.test(projectDirectory)) {
  const temporaryDirectory = await mkdtemp(join(tmpdir(), 'sinahm-web-'));
  const safePath = join(temporaryDirectory, 'web');
  try {
    await symlink(projectDirectory, safePath, 'dir');
    const child = spawn(
      process.execPath,
      [
        '--preserve-symlinks',
        '--preserve-symlinks-main',
        join(safePath, 'scripts/run.mjs'),
        command,
      ],
      { cwd: safePath, stdio: 'inherit' },
    );
    process.once('SIGINT', () => child.kill('SIGINT'));
    process.once('SIGTERM', () => child.kill('SIGTERM'));
    process.exitCode = await new Promise((resolve, reject) => {
      child.once('error', reject);
      child.once('exit', (code) => resolve(code ?? 0));
    });
  } finally {
    await rm(temporaryDirectory, { recursive: true, force: true });
  }
} else {
  await runTool();
}

async function runTool() {
  const config = {
    root: projectDirectory,
    configFile: join(projectDirectory, 'vite.config.ts'),
    resolve: { preserveSymlinks: true },
  };
  if (command === 'test') {
    const { startVitest } = await import('vitest/node');
    const tests = await startVitest('test', [], { ...config, run: true });
    if (!tests) process.exitCode = 1;
    await tests?.close();
    return;
  }
  const { build, createServer, preview } = await import('vite');
  if (command === 'build') {
    await build(config);
    const { generateSeo } = await import('./generate-seo.mjs');
    await generateSeo(projectDirectory, config);
    return;
  }
  if (command !== 'dev' && command !== 'preview') throw new Error(`Unknown command: ${command}`);
  const server = command === 'preview' ? await preview(config) : await createServer(config);
  if (command === 'dev') await server.listen();
  server.printUrls();
  const stop = async () => {
    if ('close' in server) await server.close();
    else await new Promise((resolve) => server.httpServer.close(resolve));
    process.exit(0);
  };
  process.once('SIGINT', stop);
  process.once('SIGTERM', stop);
}
