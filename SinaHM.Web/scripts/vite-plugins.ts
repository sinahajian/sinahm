import { createHash } from 'node:crypto';
import { readdir, readFile } from 'node:fs/promises';
import { join, relative, sep } from 'node:path';
import type { Plugin } from 'vite';
import type { MediaManifest } from '../src/utils/media';

/**
 * Build-time images for public/media. Content keeps the original URLs (for example
 * /media/projects/x/cover.png, also used by og:image); the app swaps them for these WebP
 * files, sized for phones and desktops (see src/utils/media.ts).
 * File names contain a hash of the source picture, so nginx caches them for a year and a
 * replaced picture still shows up at once: it gets a new name.
 */
export function optimizedMedia(): Plugin {
  const moduleId = 'virtual:media';
  let mediaDirectory = '';
  let building = false;
  let manifest: MediaManifest = {};
  let files: { fileName: string; source: Buffer }[] = [];

  return {
    name: 'sinahm-optimized-media',
    configResolved(config) {
      mediaDirectory = join(config.publicDir, 'media');
      building = config.command === 'build' && !config.build.ssr;
    },
    async buildStart() {
      // The dev server and the tests use the original files.
      if (building) ({ manifest, files } = await optimizeMedia(mediaDirectory));
    },
    resolveId(id) {
      return id === moduleId ? `\0${moduleId}` : undefined;
    },
    load(id) {
      return id === `\0${moduleId}` ? `export default ${JSON.stringify(manifest)};` : undefined;
    },
    generateBundle() {
      for (const { fileName, source } of files) this.emitFile({ type: 'asset', fileName, source });
    },
  };
}

const WIDTHS = [480, 800, 1200];
const QUALITY = 78;
const IMAGE = /\.(png|jpe?g|webp)$/i;

async function optimizeMedia(directory: string) {
  const { default: sharp } = await import('sharp');
  const manifest: MediaManifest = {};
  const files: { fileName: string; source: Buffer }[] = [];
  for (const path of await listImages(directory)) {
    const input = await readFile(path);
    const { width = 0, height = 0 } = await sharp(input).metadata();
    if (!width || !height) continue;
    const hash = createHash('sha256')
      .update(input)
      .update(`${WIDTHS}|${QUALITY}`)
      .digest('hex')
      .slice(0, 10);
    const name = relative(directory, path).split(sep).join('/');
    const largest = Math.min(width, WIDTHS.at(-1)!);
    const widths = [...WIDTHS.filter((size) => size < largest), largest];
    const variants = [];
    for (const size of widths) {
      const fileName = `media/${name.replace(IMAGE, '')}-${size}w.${hash}.webp`;
      const source = await sharp(input)
        .resize({ width: size, withoutEnlargement: true })
        .webp({ quality: QUALITY, effort: 6 })
        .toBuffer();
      files.push({ fileName, source });
      variants.push({ url: `/${fileName}`, size });
    }
    manifest[`/media/${name}`] = {
      src: variants.at(-1)!.url,
      ...(variants.length > 1 && {
        srcSet: variants.map(({ url, size }) => `${url} ${size}w`).join(', '),
      }),
      width: largest,
      height: Math.round((height * largest) / width),
    };
  }
  return { manifest, files };
}

async function listImages(directory: string) {
  const entries = await readdir(directory, { recursive: true, withFileTypes: true }).catch(
    () => [],
  );
  return entries
    .filter((entry) => entry.isFile() && IMAGE.test(entry.name))
    .map((entry) => join(entry.parentPath, entry.name))
    .sort();
}

/**
 * The main stylesheet (about 10 KB gzipped) goes into the HTML itself, so the first paint needs
 * no second request: on a phone the page and its styles arrive in the same round trip.
 * Lazy pages with their own styles (the architecture graph) still load theirs as files.
 */
export function inlineEntryCss(): Plugin {
  return {
    name: 'sinahm-inline-entry-css',
    apply: 'build',
    transformIndexHtml: {
      order: 'post',
      handler(html, { bundle }) {
        if (!bundle) return html;
        return html.replace(
          /<link rel="stylesheet"(?: crossorigin)? href="\/(assets\/[^"]+\.css)">/g,
          (tag, fileName: string) => {
            const asset = bundle[fileName];
            const css = asset?.type === 'asset' ? String(asset.source) : '';
            return css && !css.includes('</style') ? `<style>${css}</style>` : tag;
          },
        );
      },
    },
  };
}
