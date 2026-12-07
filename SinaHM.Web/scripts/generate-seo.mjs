import { mkdir, readFile, writeFile } from 'node:fs/promises';
import { dirname, join } from 'node:path';

// Vite loads our shared TypeScript renderer; Node owns only file and network I/O.
export async function generateSeo(projectDirectory, config) {
  const { createServer, loadEnv } = await import('vite');
  const env = { ...loadEnv('production', projectDirectory, ''), ...process.env };
  const server = await createServer({
    ...config,
    mode: 'production',
    server: { middlewareMode: true, hmr: false, watch: null, ws: false },
    optimizeDeps: { noDiscovery: true, include: [] },
    appType: 'custom',
  });
  try {
    const { seoLocales, normalizeSiteUrl } = await server.ssrLoadModule('/src/seo/metadata.ts');
    const {
      homeContent,
      projectsContent,
      resumeContent,
      projectContent,
      sectionContent,
      renderPage,
      renderSitemap,
    } = await server.ssrLoadModule('/src/seo/render.ts');
    const siteUrl = normalizeSiteUrl(env.VITE_SITE_URL || 'https://sinahm.de');
    const output = join(projectDirectory, 'dist');
    const template = await readFile(join(output, 'index.html'), 'utf8');
    const pages = [];

    async function writePage(options, content, filename) {
      const path = join(output, filename || `${options.pathname.slice(1)}/index.html`);
      await mkdir(dirname(path), { recursive: true });
      await writeFile(path, renderPage(template, options, content, siteUrl));
      if (!filename) pages.push(options);
    }

    const apiBase = env.SEO_API_BASE_URL?.replace(/\/+$/, '');
    async function readApi(path, locale) {
      const url = new URL(`${apiBase}${path}`);
      if (locale) url.searchParams.set('lang', locale);
      const response = await fetch(url, {
        signal: AbortSignal.timeout(15000),
        headers: { Accept: 'application/json' },
      });
      if (!response.ok || !response.headers.get('content-type')?.includes('application/json')) {
        throw new Error(
          `SEO snapshot failed for ${url.pathname}: HTTP ${response.status}. Check SEO_API_BASE_URL and seed the API first.`,
        );
      }
      return response.json();
    }

    if (apiBase) {
      const languages = await readApi('/supported-languages');
      if (!seoLocales.every((locale) => languages.some((language) => language.code === locale))) {
        throw new Error(
          'SEO snapshots require published en, de and fa content. Enable these languages or build without SEO_API_BASE_URL.',
        );
      }
    }

    for (const locale of seoLocales) {
      const [profile, projects, experience, education, sections] = apiBase
        ? await Promise.all([
            readApi('/profile/', locale),
            readApi('/projects/', locale),
            readApi('/work-experiences', locale),
            readApi('/educations', locale),
            readApi('/custom-sections/', locale),
          ])
        : [null, [], [], [], []];
      await writePage(
        { locale, pathname: `/${locale}`, page: 'home', profile },
        homeContent(locale, profile, projects, experience, education),
      );
      await writePage(
        { locale, pathname: `/${locale}/projects`, page: 'projects' },
        projectsContent(locale, projects),
      );
      await writePage(
        { locale, pathname: `/${locale}/resume`, page: 'resume', profile },
        resumeContent(locale, profile, experience, education),
      );

      for (const summary of projects) {
        if (!Number.isSafeInteger(summary.id) || summary.id < 1)
          throw new Error('Invalid project id in SEO snapshot');
        const project = await readApi(`/projects/${summary.id}`, locale);
        await writePage(
          {
            locale,
            pathname: `/${locale}/projects/${summary.id}`,
            title: project.name,
            description: project.shortDescription,
            project,
          },
          projectContent(project),
        );
      }
      for (const summary of sections) {
        if (!/^[a-z0-9]+(?:-[a-z0-9]+)*$/.test(summary.slug))
          throw new Error('Invalid section slug in SEO snapshot');
        const section = await readApi(`/custom-sections/${summary.slug}`, locale);
        await writePage(
          {
            locale,
            pathname: `/${locale}/sections/${summary.slug}`,
            title: section.name,
            description: section.shortDescription,
            image: section.coverImageUrl,
          },
          sectionContent(section),
        );
      }
    }

    // '/' defaults to English; unknown SPA routes start with neutral metadata until React resolves them.
    await writePage(
      { locale: 'en', pathname: '/en', page: 'home' },
      homeContent('en'),
      'index.html',
    );
    await writeFile(join(output, 'spa.html'), template);
    await writeFile(join(output, 'sitemap.xml'), renderSitemap(pages, siteUrl));
    await writeFile(
      join(output, 'robots.txt'),
      `User-agent: *\nAllow: /\nDisallow: /api/\n\nSitemap: ${siteUrl}/sitemap.xml\n`,
    );
    console.log(
      `SEO: generated ${pages.length} localized pages, sitemap.xml and robots.txt${apiBase ? ' from the public API' : ' (set SEO_API_BASE_URL to include published case studies)'}.`,
    );
  } finally {
    await server.close();
  }
}
