import type { Locale } from '../i18n/types';
import type { Profile, Project } from '../types/contracts';
import { identity, seoContent } from './content';

export const seoLocales: Locale[] = ['en', 'de', 'fa'];
const openGraphLocales = { en: 'en_US', de: 'de_DE', fa: 'fa_IR' };

export interface SeoOptions {
  locale: Locale;
  pathname: string;
  page?: 'home' | 'projects' | 'resume';
  title?: string;
  description?: string;
  image?: string | null;
  profile?: Profile | null;
  project?: Project | null;
  noindex?: boolean;
}

export function normalizeSiteUrl(value: string) {
  const url = new URL(value);
  if (
    !['https:', 'http:'].includes(url.protocol) ||
    url.username ||
    url.password ||
    url.pathname !== '/' ||
    url.search ||
    url.hash
  ) {
    throw new Error(
      'VITE_SITE_URL must be an absolute http(s) origin, for example https://sinahm.de',
    );
  }
  return url.origin;
}

export function canonicalUrl(pathname: string, siteUrl: string) {
  // Query filters and anchors are views of a page, not separate documents.
  const path = pathname.split(/[?#]/)[0]?.replace(/\/+$/, '') || '/';
  if (!path.startsWith('/') || path.startsWith('//')) throw new Error('Expected a local route');
  const url = new URL(path, normalizeSiteUrl(siteUrl));
  if (url.origin !== normalizeSiteUrl(siteUrl)) throw new Error('Expected a local route');
  return url.href;
}

function publicImage(value: string | null | undefined, siteUrl: string) {
  if (!value) return undefined;
  try {
    const url = new URL(value, siteUrl);
    return ['https:', 'http:'].includes(url.protocol) ? url.href : undefined;
  } catch {
    return undefined;
  }
}

export function createMetadata(
  options: SeoOptions,
  configuredSiteUrl = import.meta.env.VITE_SITE_URL || 'https://sinahm.de',
) {
  const siteUrl = normalizeSiteUrl(configuredSiteUrl);
  const { locale, page, profile, project, noindex = false } = options;
  const copy = seoContent[locale];
  const canonical = canonicalUrl(options.pathname, siteUrl);
  const title = options.title
    ? `${options.title} | ${identity.name}`
    : page === 'projects'
      ? copy.projectsTitle
      : page === 'resume'
        ? copy.resumeTitle
        : copy.homeTitle;
  const description =
    options.description ||
    (page === 'home' ? profile?.description : undefined) ||
    (page === 'projects'
      ? copy.projectsDescription
      : page === 'resume'
        ? copy.resumeDescription
        : copy.description);
  const image = publicImage(
    options.image || project?.coverImageUrl || profile?.photoUrl || identity.photo,
    siteUrl,
  );
  const alternatePath = new URL(canonical).pathname.replace(/^\/(en|de|fa)(?=\/|$)/, '');
  const alternates = noindex
    ? []
    : [
        ...seoLocales.map((lang) => ({
          lang,
          href: canonicalUrl(`/${lang}${alternatePath === '/' ? '' : alternatePath}`, siteUrl),
        })),
        {
          lang: 'x-default',
          href: canonicalUrl(`/en${alternatePath === '/' ? '' : alternatePath}`, siteUrl),
        },
      ];
  const person = {
    '@type': 'Person',
    '@id': `${siteUrl}/#person`,
    name: profile?.fullName || identity.name,
    url: canonicalUrl(`/${locale}`, siteUrl),
    image: publicImage(profile?.photoUrl || identity.photo, siteUrl),
    jobTitle: profile?.title || copy.jobTitle,
    description: profile?.description || copy.description,
    sameAs: identity.sameAs,
    knowsAbout: identity.topics,
  };
  const structuredData = noindex
    ? undefined
    : page === 'home' || page === 'resume'
      ? {
          '@context': 'https://schema.org',
          '@type': 'ProfilePage',
          '@id': `${canonical}#profile`,
          url: canonical,
          name: title,
          description,
          inLanguage: locale,
          mainEntity: person,
        }
      : project
        ? {
            '@context': 'https://schema.org',
            '@type': 'CreativeWork',
            '@id': `${canonical}#project`,
            url: canonical,
            name: project.name,
            description: project.shortDescription,
            inLanguage: locale,
            creator: { '@type': 'Person', '@id': person['@id'], name: identity.name },
            keywords: [...project.technologySkills, ...project.architectureSkills].map(
              (skill) => skill.name,
            ),
            ...(publicImage(project.coverImageUrl, siteUrl)
              ? { image: publicImage(project.coverImageUrl, siteUrl) }
              : {}),
          }
        : undefined;

  return {
    title,
    canonical,
    alternates,
    structuredData,
    meta: [
      { name: 'description', content: description },
      {
        name: 'robots',
        content: noindex ? 'noindex, follow' : 'index, follow, max-image-preview:large',
      },
      { property: 'og:site_name', content: identity.name },
      {
        property: 'og:type',
        content: page === 'home' || page === 'resume' ? 'profile' : 'website',
      },
      { property: 'og:title', content: title },
      { property: 'og:description', content: description },
      { property: 'og:url', content: canonical },
      { property: 'og:locale', content: openGraphLocales[locale] },
      ...seoLocales
        .filter((lang) => lang !== locale)
        .map((lang) => ({ property: 'og:locale:alternate', content: openGraphLocales[lang] })),
      { name: 'twitter:card', content: 'summary' },
      { name: 'twitter:title', content: title },
      { name: 'twitter:description', content: description },
      ...(image
        ? [
            { property: 'og:image', content: image },
            {
              property: 'og:image:alt',
              content: project?.coverImageUrl ? project.name : identity.name,
            },
            { name: 'twitter:image', content: image },
          ]
        : []),
    ],
  };
}

// JSON-LD belongs inside a script element. Escaping '<' prevents content from closing it.
export function serializeStructuredData(value: unknown) {
  return JSON.stringify(value).replace(/</g, '\\u003c');
}
