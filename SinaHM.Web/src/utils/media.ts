import builtMedia from 'virtual:media';

/** A picture from public/media as WebP files made by the build (scripts/vite-plugins.ts). */
export type OptimizedImage = { src: string; srcSet?: string; width: number; height: number };
export type MediaManifest = Record<string, OptimizedImage>;

/**
 * The build-made WebP version of a picture on this site, e.g. "/media/projects/x/cover.png".
 * Undefined for pictures on other sites and in development (originals are used there).
 */
export function optimizedImage(
  url: string,
  manifest: MediaManifest = builtMedia,
): OptimizedImage | undefined {
  try {
    const { origin, pathname, search } = new URL(url, window.location.origin);
    if (origin !== window.location.origin || search) return undefined;
    return Object.hasOwn(manifest, pathname) ? manifest[pathname] : undefined;
  } catch {
    return undefined;
  }
}

/** How wide pictures are shown, for `sizes` (the container is at most 1200px wide). */
export const imageSizes = {
  /** Project cards and screenshots: one column on phones, two above 600px. */
  card: '(max-width: 600px) 100vw, (max-width: 1264px) 50vw, 600px',
  /** Covers on detail pages: the full container width. */
  wide: '(max-width: 1264px) 100vw, 1200px',
};
