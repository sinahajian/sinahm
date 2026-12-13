import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { describe, expect, it } from 'vitest';

const read = (path: string) => readFileSync(fileURLToPath(new URL(path, import.meta.url)), 'utf8');

describe('Content-Security-Policy', () => {
  it('loads the theme script from this origin without permitting inline scripts', () => {
    const html = read('../index.html');
    const nginx = read('../nginx.conf');
    expect(
      [...html.matchAll(/<script(?:\s[^>]*)?>[\s\S]*?<\/script>/g)].every(([tag]) =>
        /\bsrc=/.test(tag),
      ),
    ).toBe(true);
    expect(html).toContain('<script src="/theme-init.js"></script>');
    expect(read('../public/theme-init.js').length).toBeGreaterThan(0);
    expect(nginx.match(/script-src ([^;]+);/)?.[1]).toBe("'self'");
  });
});
