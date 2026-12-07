// @vitest-environment jsdom
import { describe, expect, it } from 'vitest';
import { canonicalUrl, createMetadata, normalizeSiteUrl, seoLocales } from '../src/seo/metadata';
import { homeContent, projectContent, renderPage, renderSitemap } from '../src/seo/render';
import { profileFixture, projectFixture } from './fixtures';

const template =
  '<!doctype html><html lang="en"><head><!-- seo:start --><title>Old</title><!-- seo:end --></head><body><div id="root"></div></body></html>';
const site = 'https://sinahm.de';

describe('search metadata and build-time HTML', () => {
  it('uses the public domain and removes filters, fragments and trailing slashes', () => {
    expect(canonicalUrl('/de/projects/?q=C%23#results', site)).toBe(`${site}/de/projects`);
    expect(() => canonicalUrl('//other.example/path', site)).toThrow();
    expect(() => normalizeSiteUrl('https://sinahm.de/subfolder')).toThrow();
    expect(() => normalizeSiteUrl('https://user:password@sinahm.de')).toThrow();
  });

  it('links each translation to its siblings and the English fallback', () => {
    const metadata = createMetadata(
      { locale: 'de', pathname: '/de/projects/7', project: projectFixture },
      site,
    );
    expect(metadata.alternates).toEqual([
      { lang: 'en', href: `${site}/en/projects/7` },
      { lang: 'de', href: `${site}/de/projects/7` },
      { lang: 'fa', href: `${site}/fa/projects/7` },
      { lang: 'x-default', href: `${site}/en/projects/7` },
    ]);
  });

  it('renders Persian content and profile metadata before JavaScript runs', () => {
    const options = {
      locale: 'fa' as const,
      pathname: '/fa',
      page: 'home' as const,
      profile: profileFixture,
    };
    const document = new DOMParser().parseFromString(
      renderPage(template, options, homeContent('fa', profileFixture), site),
      'text/html',
    );
    expect(document.documentElement.lang).toBe('fa');
    expect(document.documentElement.dir).toBe('rtl');
    expect(document.querySelector('h1')?.textContent).toBe(profileFixture.fullName);
    expect(document.querySelector('link[rel="canonical"]')?.getAttribute('href')).toBe(
      `${site}/fa`,
    );
    expect(document.querySelector('meta[property="og:url"]')?.getAttribute('content')).toBe(
      `${site}/fa`,
    );
    const schema = JSON.parse(
      document.querySelector('script[type="application/ld+json"]')!.textContent!,
    );
    expect(schema['@type']).toBe('ProfilePage');
    expect(schema.mainEntity.name).toBe(profileFixture.fullName);
  });

  it('escapes CMS text in HTML and JSON-LD without altering literal replacement characters', () => {
    const name = '</script><img src=x onerror=alert(1)> $&';
    const project = { ...projectFixture, name, shortDescription: '"Quoted" & <text>' };
    const options = { locale: 'en' as const, pathname: '/en/projects/7', title: name, project };
    const document = new DOMParser().parseFromString(
      renderPage(template, options, projectContent(project), site),
      'text/html',
    );
    expect(document.querySelector('h1')?.textContent).toBe(name);
    expect(document.title).toBe(`${name} | Sina Hajianmanesh`);
    expect(document.querySelectorAll('img, [onerror]')).toHaveLength(0);
    expect(document.querySelectorAll('script')).toHaveLength(1);
    const schema = JSON.parse(document.querySelector('script')!.textContent!);
    expect(schema.name).toBe(name);
    expect(schema['@type']).toBe('CreativeWork');
  });

  it('omits language alternates and structured data for missing pages', () => {
    const metadata = createMetadata({ locale: 'en', pathname: '/en/missing', noindex: true }, site);
    expect(metadata.meta).toContainEqual({ name: 'robots', content: 'noindex, follow' });
    expect(metadata.structuredData).toBeUndefined();
    expect(metadata.alternates).toEqual([]);
  });

  it('emits a valid XML sitemap with reciprocal language links and no missing pages', () => {
    const pages = seoLocales.flatMap((locale) => [
      { locale, pathname: `/${locale}`, page: 'home' as const },
      { locale, pathname: `/${locale}/projects`, page: 'projects' as const },
    ]);
    const xml = renderSitemap(
      [...pages, { locale: 'en', pathname: '/en/missing', noindex: true }],
      site,
    );
    const document = new DOMParser().parseFromString(xml, 'application/xml');
    expect(document.querySelector('parsererror')).toBeNull();
    expect(document.querySelectorAll('url')).toHaveLength(6);
    expect(document.getElementsByTagNameNS('http://www.w3.org/1999/xhtml', 'link')).toHaveLength(
      24,
    );
    expect(xml).not.toContain('missing');
    expect(xml).not.toContain('localhost');
  });
});
