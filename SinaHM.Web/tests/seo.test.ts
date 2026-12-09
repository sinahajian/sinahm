// @vitest-environment jsdom
import { describe, expect, it } from 'vitest';
import { canonicalUrl, createMetadata, normalizeSiteUrl, seoLocales } from '../src/seo/metadata';
import {
  booksContent,
  homeContent,
  notFoundContent,
  projectContent,
  resumeContent,
  renderPage,
  renderSitemap,
  renderLlmsText,
} from '../src/seo/render';
import { profileFixture, projectFixture } from './fixtures';
import { identity, personName } from '../src/seo/content';
import type { WorkExperience } from '../src/types/contracts';

const jobFixture: WorkExperience = {
  id: 1,
  companyName: 'Test Company',
  jobTitle: 'Backend Developer',
  location: 'Cologne, Germany',
  description: 'Built APIs.',
  responsibilities: ['Designed the database'],
  achievements: ['Cut response time in half'],
  startDate: '2023-04-01',
  endDate: null,
  isCurrent: true,
  companyLogoUrl: null,
  companyWebsite: 'https://company.example',
  skills: [{ id: 1, name: 'C#', iconUrl: null, level: null }],
};

const template =
  '<!doctype html><html lang="en"><head><!-- seo:start --><title>Old</title><!-- seo:end --></head><body><div id="root"></div></body></html>';
const site = 'https://sinahm.de';

describe('search metadata and build-time HTML', () => {
  it('uses the display name while preserving the official name in structured data', () => {
    const profile = {
      ...profileFixture,
      fullName: 'Sina Hajianmanesh',
      displayName: 'Sina Manesh',
    };
    expect(personName('en', profile)).toBe('Sina Manesh');
    const metadata = createMetadata({ locale: 'en', pathname: '/en', page: 'home', profile }, site);
    expect(JSON.stringify(metadata)).toContain('Sina Hajianmanesh');
    expect(JSON.stringify(metadata)).toContain('https://orcid.org/0009-0004-5753-4035');
  });
  it('renders book content safely and gives the book tab its own localized metadata', () => {
    const options = { locale: 'de' as const, pathname: '/de/books', page: 'books' as const };
    const html = renderPage(
      template,
      options,
      booksContent('de', [
        {
          id: 1,
          title: '<script>Book</script>',
          notes: 'Read & enjoyed',
          author: 'An author',
          coverImageUrl: '/media/book.jpg',
        },
      ]),
      site,
    );
    const document = new DOMParser().parseFromString(html, 'text/html');
    expect(document.title).toContain('Lieblingsbücher');
    expect(document.querySelector('h2')?.textContent).toBe('<script>Book</script>');
    expect(document.querySelector('script')).toBeNull();
    expect(document.querySelector('link[rel="canonical"]')?.getAttribute('href')).toBe(
      `${site}/de/books`,
    );
  });
  it('guides agents to generated public pages without inventing project routes', () => {
    const guide = renderLlmsText(
      [
        { locale: 'en', pathname: '/en', page: 'home' },
        {
          locale: 'fa',
          pathname: '/fa/projects/7',
          title: 'Project [demo]\nTitle',
          project: projectFixture,
        },
        { locale: 'en', pathname: '/en/missing', noindex: true },
      ],
      'https://portfolio.example',
    );
    expect(guide).toContain('(https://portfolio.example/en)');
    expect(guide).toContain('(https://portfolio.example/fa/projects/7)');
    expect(guide).toContain('Project \\[demo\\] Title');
    expect(guide).not.toContain('missing');
    expect(guide).not.toContain('](https://sinahm.de');
    expect(guide).toContain(`Email: ${identity.email}`);
    expect(guide).not.toContain('/projects/8');
  });

  it('identifies the same author on standalone project and profile pages', () => {
    const project = createMetadata(
      { locale: 'de', pathname: '/de/projects/7', project: projectFixture },
      site,
    );
    const profile = createMetadata({ locale: 'de', pathname: '/de', page: 'home' }, site);
    const projectSchema = project.structuredData as { creator: { '@id': string } };
    const profileSchema = profile.structuredData as { mainEntity: { '@id': string } };
    expect(projectSchema.creator['@id']).toBe(profileSchema.mainEntity['@id']);
  });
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
      renderPage(template, options, homeContent('fa', { profile: profileFixture }), site),
      'text/html',
    );
    expect(document.documentElement.lang).toBe('fa');
    expect(document.documentElement.dir).toBe('rtl');
    // Persian pages write the name in Persian script, like their title.
    expect(document.querySelector('h1')?.textContent).toBe(identity.localizedName.fa);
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
    expect(document.title).toBe(`${name} | Sina Manesh`);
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

  it('writes the whole résumé into the HTML, so crawlers without JavaScript can read it', () => {
    const html = resumeContent('en', {
      profile: profileFixture,
      experience: [jobFixture],
      contacts: [{ id: 1, type: 'GitHub', value: 'tester', url: 'https://github.com/tester' }],
      languages: [{ id: 1, name: 'Deutsch', level: 'C1', certificate: 'telc C1' }],
    });
    const document = new DOMParser().parseFromString(html, 'text/html');
    const text = document.body.textContent ?? '';
    expect(text).toContain('Backend Developer');
    expect(text).toContain('Cut response time in half');
    expect(text).toContain('telc C1');
    expect(document.querySelector('a[href="https://github.com/tester"]')).not.toBeNull();
    expect(document.querySelector('a[href="/test-cv.pdf"]')).not.toBeNull();
  });

  it('describes where the owner lives, works and studied for local and AI search', () => {
    const metadata = createMetadata(
      {
        locale: 'de',
        pathname: '/de/resume',
        page: 'resume',
        facts: {
          experience: [jobFixture],
          education: [
            {
              id: 1,
              instituteName: 'Test University',
              degreeName: 'BSc',
              fieldOfStudy: 'Computer Science',
              description: null,
              startDate: 2015,
              endDate: 2019,
              grade: null,
              instituteLogoUrl: null,
            },
          ],
        },
      },
      site,
    );
    const schema = metadata.structuredData as {
      isPartOf: { '@type': string };
      mainEntity: {
        url: string;
        address: { addressLocality: string; addressCountry: string };
        worksFor: { name: string }[];
        alumniOf: { name: string }[];
        knowsLanguage: string[];
        hasCredential: { name: string }[];
      };
    };
    expect(schema.isPartOf['@type']).toBe('WebSite');
    const person = schema.mainEntity;
    expect(person.address).toMatchObject({ addressLocality: 'Köln', addressCountry: 'DE' });
    expect(person.worksFor[0]?.name).toBe('Test Company');
    expect(person.alumniOf[0]?.name).toBe('Test University');
    expect(person.knowsLanguage).toEqual(['fa', 'de', 'en']);
    // The same person on every language: one fixed URL.
    expect(person.url).toBe(`${site}/en`);
  });

  it('starts llms.txt with quotable facts and dates the sitemap', () => {
    const guide = renderLlmsText([{ locale: 'en', pathname: '/en', page: 'home' }], site, {
      profile: profileFixture,
      experience: [jobFixture],
    });
    expect(guide).toContain('## Facts');
    expect(guide).toContain('Backend Developer at Test Company (2023–present)');
    expect(guide).toContain(`Résumé (PDF): ${site}/test-cv.pdf`);
    const xml = renderSitemap(
      [{ locale: 'en', pathname: '/en', page: 'home' }],
      site,
      '2026-12-07',
    );
    expect(xml).toContain('<lastmod>2026-12-07</lastmod>');
  });

  it('renders a not-found page that search engines must not index', () => {
    const html = renderPage(
      template,
      { locale: 'en', pathname: '/404', title: 'Page not found', noindex: true },
      notFoundContent(),
      site,
    );
    const document = new DOMParser().parseFromString(html, 'text/html');
    expect(document.querySelector('meta[name="robots"]')?.getAttribute('content')).toBe(
      'noindex, follow',
    );
    expect(document.querySelector('script[type="application/ld+json"]')).toBeNull();
  });
});
