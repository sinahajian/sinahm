// @vitest-environment jsdom
import { describe, expect, it } from 'vitest';
import { optimizedImage, type MediaManifest } from '../src/utils/media';

const cover = {
  src: '/media/projects/x/cover-1200w.0123456789.webp',
  srcSet:
    '/media/projects/x/cover-480w.0123456789.webp 480w, /media/projects/x/cover-1200w.0123456789.webp 1200w',
  width: 1200,
  height: 630,
};
const manifest: MediaManifest = { '/media/projects/x/cover.png': cover };

describe('optimizedImage', () => {
  it('finds the build-made WebP version of a picture on this site', () => {
    expect(optimizedImage('/media/projects/x/cover.png', manifest)).toBe(cover);
    expect(optimizedImage(`${window.location.origin}/media/projects/x/cover.png`, manifest)).toBe(
      cover,
    );
  });

  it('keeps other pictures as they are', () => {
    expect(optimizedImage('/media/projects/y/cover.png', manifest)).toBeUndefined();
    expect(optimizedImage('/media/projects/x/cover.png?v=2', manifest)).toBeUndefined();
    expect(
      optimizedImage('https://example.com/media/projects/x/cover.png', manifest),
    ).toBeUndefined();
    expect(optimizedImage('/toString', manifest)).toBeUndefined();
  });

  it('is empty outside production builds', () => {
    expect(optimizedImage('/media/projects/x/cover.png')).toBeUndefined();
  });
});
