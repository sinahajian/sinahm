import type { Locale } from '../i18n/types';
import type {
  Certification,
  Contact,
  Education,
  Profile,
  Project,
  WorkExperience,
} from '../types/contracts';
import { identity, seoContent } from './content';

export const seoLocales: Locale[] = ['en', 'de', 'fa'];
const openGraphLocales = { en: 'en_US', de: 'de_DE', fa: 'fa_IR' };

export interface SeoOptions {
  locale: Locale;
  pathname: string;
  page?: 'home' | 'projects' | 'resume' | 'books';
  title?: string;
  description?: string;
  image?: string | null;
  profile?: Profile | null;
  project?: Project | null;
  noindex?: boolean;
  /** Extra résumé facts for the Person schema (employer, universities, certificates, e-mail). */
  facts?: PersonFacts;
}

export interface PersonFacts {
  experience?: WorkExperience[];
  education?: Education[];
  certifications?: Certification[];
  contacts?: Contact[];
}

/** Drops empty values so the JSON-LD only states what is known. */
function compact<T extends Record<string, unknown>>(value: T): T {
  return Object.fromEntries(
    Object.entries(value).filter(
      ([, item]) =>
        item !== undefined &&
        item !== null &&
        item !== '' &&
        !(Array.isArray(item) && !item.length),
    ),
  ) as T;
}

/**
 * Who the site is about, as schema.org data. Search engines and AI assistants read this to answer
 * "who is …, where does he live, where does he work, what does he know".
 */
export function personSchema(
  locale: Locale,
  siteUrl: string,
  profile?: Profile | null,
  facts: PersonFacts = {},
) {
  const copy = seoContent[locale];
  const place = identity.location;
  const address = {
    '@type': 'PostalAddress',
    addressLocality: place.locality[locale],
    addressRegion: place.region[locale],
    addressCountry: place.countryCode,
  };
  const email =
    facts.contacts === undefined
      ? identity.email
      : facts.contacts.find((contact) => contact.type === 'Email')?.value;
  const currentJobs = (facts.experience ?? []).filter((job) => job.isCurrent || !job.endDate);
  const schools = [...new Set((facts.education ?? []).map((item) => item.instituteName))];
  return compact({
    '@type': 'Person',
    '@id': `${siteUrl}/#person`,
    name: profile?.displayName || profile?.fullName || identity.name,
    alternateName: [profile?.fullName || identity.fullName, identity.localizedName.fa],
    url: canonicalUrl('/en', siteUrl),
    image: publicImage(profile?.photoUrl || identity.photo, siteUrl),
    jobTitle: profile?.title || copy.jobTitle,
    description: profile?.description || copy.description,
    email,
    address,
    homeLocation: {
      '@type': 'Place',
      name: `${place.locality[locale]}, ${place.country[locale]}`,
      address,
    },
    knowsLanguage: identity.languages,
    knowsAbout: identity.topics,
    sameAs:
      facts.contacts === undefined
        ? identity.sameAs
        : facts.contacts
            .filter((contact) => ['LinkedIn', 'GitHub', 'ORCID'].includes(contact.type))
            .map((contact) => contact.url)
            .filter(Boolean),
    worksFor: currentJobs.map((job) =>
      compact({
        '@type': 'Organization',
        name: job.companyName,
        url: job.companyWebsite ?? undefined,
      }),
    ),
    alumniOf: schools.map((name) => ({ '@type': 'CollegeOrUniversity', name })),
    hasCredential: (facts.certifications ?? []).map((item) =>
      compact({
        '@type': 'EducationalOccupationalCredential',
        name: item.name,
        credentialCategory: 'certificate',
        recognizedBy: { '@type': 'Organization', name: item.institute },
        url: item.credentialUrl ?? undefined,
      }),
    ),
  });
}

/** The whole site, so every page can say which site (and owner) it belongs to. */
function websiteSchema(siteUrl: string) {
  return {
    '@type': 'WebSite',
    '@id': `${siteUrl}/#website`,
    url: `${siteUrl}/`,
    name: identity.name,
    inLanguage: seoLocales,
    publisher: { '@id': `${siteUrl}/#person` },
  };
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
    : page === 'books'
      ? copy.booksTitle
      : page === 'projects'
        ? copy.projectsTitle
        : page === 'resume'
          ? copy.resumeTitle
          : copy.homeTitle;
  const description =
    options.description ||
    (page === 'home' ? profile?.description : undefined) ||
    (page === 'books'
      ? copy.booksDescription
      : page === 'projects'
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
  const person = personSchema(locale, siteUrl, profile, options.facts);
  // Pages other than the profile only point at the person by @id.
  const author = { '@type': 'Person', '@id': person['@id'], name: person.name, url: person.url };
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
          isPartOf: websiteSchema(siteUrl),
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
            isPartOf: { '@id': `${siteUrl}/#website` },
            creator: author,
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
    description,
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
