import type { Locale } from '../i18n/types';
import { spokenLanguageName } from '../i18n/spokenLanguages';
import { messages } from '../i18n/messages';
import type {
  Certification,
  Contact,
  CustomSectionDetails,
  Education,
  FavoriteBook,
  Profile,
  Project,
  ProjectSummary,
  Skill,
  SpokenLanguage,
  WorkExperience,
} from '../types/contracts';
import { identity, personName, seoContent } from './content';
import { createMetadata, serializeStructuredData, type SeoOptions } from './metadata';
import { legalDocument, legalPaths, type LegalPageKind } from '../legal/legal';

/**
 * Published API content for one language. The build reads it once and writes it into plain HTML,
 * so search engines and AI crawlers (which usually don't run JavaScript) see the real résumé.
 * Every field is optional: without an API the pages fall back to the editorial copy in content.ts.
 */
export interface SnapshotData {
  profile?: Profile | null;
  projects?: ProjectSummary[];
  experience?: WorkExperience[];
  education?: Education[];
  skills?: Skill[];
  certifications?: Certification[];
  languages?: SpokenLanguage[];
  contacts?: Contact[];
}

export function escapeHtml(value: string) {
  return value.replace(
    /[&<>"']/g,
    (character) =>
      ({
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#39;',
      })[character]!,
  );
}

function paragraphs(value: string | null | undefined) {
  return (value || '')
    .split(/\n+/)
    .filter(Boolean)
    .map((text) => `<p>${escapeHtml(text)}</p>`)
    .join('\n');
}

function list(items: string[]) {
  return items.length ? `<ul>${items.map((item) => `<li>${item}</li>`).join('')}</ul>` : '';
}

// Only http(s), mailto and tel links (and site-relative paths) are written into static HTML.
function safeHref(value: string | null | undefined) {
  if (!value) return undefined;
  if (value.startsWith('/') && !value.startsWith('//')) return value;
  return /^(https?:|mailto:|tel:)/i.test(value) ? value : undefined;
}

function link(href: string | null | undefined, text: string) {
  const url = safeHref(href);
  return url ? `<a href="${escapeHtml(url)}">${escapeHtml(text)}</a>` : escapeHtml(text);
}

/** "Mar 2024" in the page language, like the React app shows it. */
function month(locale: Locale, value: string) {
  const date = new Date(`${value.slice(0, 10)}T12:00:00Z`);
  return Number.isNaN(date.getTime())
    ? value
    : new Intl.DateTimeFormat(locale, {
        month: 'short',
        year: 'numeric',
        timeZone: 'UTC',
        calendar: 'gregory',
      }).format(date);
}

function label(locale: Locale, value: string) {
  return (messages[locale] as Record<string, string>)[value] ?? value;
}

function flattenSkills(skills: Skill[]): string[] {
  return skills.flatMap((skill) => [skill.name, ...flattenSkills(skill.children)]);
}

function locationLine(locale: Locale, profile?: Profile | null) {
  const place = identity.location;
  return profile?.location || `${place.locality[locale]}, ${place.country[locale]}`;
}

function projectLinks(locale: Locale, projects: ProjectSummary[], heading = 'h2') {
  return projects
    .map(
      (project) =>
        `<article><${heading}><a href="/${locale}/projects/${project.id}">${escapeHtml(project.name)}</a></${heading}>${paragraphs(project.shortDescription)}</article>`,
    )
    .join('\n');
}

function experienceContent(locale: Locale, experience: WorkExperience[]) {
  if (!experience.length) return '';
  const copy = seoContent[locale];
  const entries = experience.map((job) => {
    const period = `${month(locale, job.startDate)} – ${job.endDate ? month(locale, job.endDate) : copy.presentLabel}`;
    const bullets = [...job.responsibilities, ...job.achievements].map(escapeHtml);
    const tech = job.skills.map((skill) => escapeHtml(skill.name)).join(' · ');
    return `<article>
    <h3>${escapeHtml(job.jobTitle)} — ${link(job.companyWebsite, job.companyName)}</h3>
    <p>${escapeHtml(period)}${job.location ? ` · ${escapeHtml(job.location)}` : ''}</p>
    ${paragraphs(job.description)}${list(bullets)}${tech ? `<p>${tech}</p>` : ''}
  </article>`;
  });
  return `<h2>${copy.experienceLabel}</h2>${entries.join('\n')}`;
}

function educationContent(locale: Locale, education: Education[]) {
  if (!education.length) return '';
  const entries = education.map(
    (degree) => `<article>
    <h3>${escapeHtml(degree.degreeName)}, ${escapeHtml(degree.fieldOfStudy)} — ${escapeHtml(degree.instituteName)}</h3>
    <p>${degree.startDate}${degree.endDate ? `–${degree.endDate}` : ''}${degree.grade ? ` · ${escapeHtml(degree.grade)}` : ''}</p>
    ${paragraphs(degree.description)}
  </article>`,
  );
  return `<h2>${seoContent[locale].educationLabel}</h2>${entries.join('\n')}`;
}

function skillsContent(locale: Locale, skills: Skill[]) {
  const copy = seoContent[locale];
  if (!skills.length)
    return `<h2>${copy.skillsLabel}</h2><p>${identity.topics.map(escapeHtml).join(' · ')}</p>`;
  const rows = skills.map((group) => {
    const names = flattenSkills(group.children.length ? group.children : [group]);
    return `<li><strong>${escapeHtml(group.name)}:</strong> ${names.map(escapeHtml).join(' · ')}</li>`;
  });
  return `<h2>${copy.skillsLabel}</h2><ul>${rows.join('')}</ul>`;
}

function certificationsContent(locale: Locale, items: Certification[]) {
  if (!items.length) return '';
  const rows = items.map(
    (item) =>
      `${link(item.credentialUrl, item.name)} — ${escapeHtml(item.institute)}${item.issueDate ? ` (${escapeHtml(month(locale, item.issueDate))})` : ''}`,
  );
  return `<h2>${seoContent[locale].certificationsLabel}</h2>${list(rows)}`;
}

function languagesContent(locale: Locale, items: SpokenLanguage[]) {
  if (!items.length) return '';
  const rows = items.map(
    (item) =>
      `${escapeHtml(spokenLanguageName(item.name, locale))}: ${escapeHtml(label(locale, item.level))}${item.certificate ? ` (${escapeHtml(item.certificate)})` : ''}`,
  );
  return `<h2>${seoContent[locale].languagesLabel}</h2>${list(rows)}`;
}

function contactContent(locale: Locale, contacts: Contact[], profile?: Profile | null) {
  const copy = seoContent[locale];
  const rows = contacts.map((contact) => link(contact.url, contact.value));
  const pdf = safeHref(profile?.resumeUrl);
  if (pdf) rows.push(link(pdf, copy.pdfLabel));
  return rows.length ? `<h2>${copy.contactLabel}</h2>${list(rows)}` : '';
}

function intro(locale: Locale, profile?: Profile | null) {
  const copy = seoContent[locale];
  return `<p>${escapeHtml(profile?.title || copy.jobTitle)}</p>
    <p>${escapeHtml(locationLine(locale, profile))}</p>`;
}

export function homeContent(locale: Locale, data: SnapshotData = {}) {
  const copy = seoContent[locale];
  const { profile, projects = [] } = data;
  return `<h1>${escapeHtml(personName(locale, profile))}</h1>
    ${intro(locale, profile)}
    ${paragraphs(profile?.description || copy.description)}
    ${paragraphs(profile?.aboutMe)}
    <p><a href="/${locale}/resume">${copy.resumeLabel}</a></p>
    <h2><a href="/${locale}/projects">${copy.projectsLabel}</a></h2>
    ${projectLinks(locale, projects, 'h3')}
    ${experienceContent(locale, data.experience ?? [])}
    ${educationContent(locale, data.education ?? [])}
    ${skillsContent(locale, data.skills ?? [])}
    ${contactContent(locale, data.contacts ?? [], profile)}`;
}

/** The full résumé as plain HTML: the page AI assistants should read about the owner. */
export function resumeContent(locale: Locale, data: SnapshotData = {}) {
  const copy = seoContent[locale];
  const { profile, projects = [] } = data;
  const featured = projects.filter((project) => project.isFeatured);
  const selected = featured.length ? featured : projects;
  return `<h1>${escapeHtml(personName(locale, profile))} – ${copy.resumeLabel}</h1>
    ${intro(locale, profile)}
    ${contactContent(locale, data.contacts ?? [], profile)}
    <h2>${copy.summaryLabel}</h2>
    ${paragraphs(profile?.aboutMe || profile?.description || copy.resumeDescription)}
    ${experienceContent(locale, data.experience ?? [])}
    ${selected.length ? `<h2>${copy.projectsSelectedLabel}</h2>${projectLinks(locale, selected, 'h3')}` : ''}
    ${educationContent(locale, data.education ?? [])}
    ${skillsContent(locale, data.skills ?? [])}
    ${certificationsContent(locale, data.certifications ?? [])}
    ${languagesContent(locale, data.languages ?? [])}`;
}

export function projectsContent(locale: Locale, projects: ProjectSummary[] = []) {
  const copy = seoContent[locale];
  return `<h1>${copy.projectsLabel}</h1>${paragraphs(copy.projectsDescription)}${projectLinks(locale, projects)}`;
}

export function projectContent(project: Project) {
  return `<h1>${escapeHtml(project.name)}</h1>${paragraphs(project.shortDescription)}
    ${paragraphs(project.overview)}${paragraphs(project.description)}${paragraphs(project.myResponsibilities)}
    <p>${[...project.technologySkills, ...project.architectureSkills].map((skill) => escapeHtml(skill.name)).join(' · ')}</p>`;
}

export function sectionContent(section: CustomSectionDetails) {
  return `<h1>${escapeHtml(section.name)}</h1>${paragraphs(section.shortDescription)}${paragraphs(section.description)}
    ${section.items.map((item) => `<article><h2>${escapeHtml(item.title)}</h2>${paragraphs(item.description)}</article>`).join('\n')}`;
}

export function booksContent(locale: Locale, books: FavoriteBook[] = []) {
  const copy = seoContent[locale];
  return `<h1>${escapeHtml(copy.booksTitle.split(' | ')[0] || copy.booksTitle)}</h1>${paragraphs(copy.booksDescription)}
    ${books.map((book) => `<article><h2>${escapeHtml(book.title)}</h2>${paragraphs(book.author)}${paragraphs(book.notes)}</article>`).join('\n')}`;
}

/** Impressum or Datenschutzerklärung, the same text as the React page (pages/LegalPage.tsx). */
export function legalContent(kind: LegalPageKind, locale: Locale) {
  const document = legalDocument(kind, locale);
  const sections = document.sections.map(
    (section) =>
      `<section><h2>${escapeHtml(section.heading)}</h2>${
        section.lines ? `<address>${section.lines.map(escapeHtml).join('<br />')}</address>` : ''
      }${(section.paragraphs ?? []).map((text) => `<p>${escapeHtml(text)}</p>`).join('')}${list(
        (section.items ?? []).map(escapeHtml),
      )}</section>`,
  );
  return `<h1>${escapeHtml(document.title)}</h1>${document.note ? `<p>${escapeHtml(document.note)}</p>` : ''}
    ${sections.join('\n    ')}
    <p>${escapeHtml(document.updated)}</p>`;
}

/** Shown (with HTTP 404) for any URL that is not a page of this site. Never indexed. */
export function notFoundContent() {
  return `<h1>Page not found</h1>
    <p>This page does not exist. Diese Seite gibt es nicht. این صفحه وجود ندارد.</p>
    <p><a href="/en">English</a> · <a href="/de">Deutsch</a> · <a href="/fa">فارسی</a></p>`;
}

export function renderPage(
  template: string,
  options: SeoOptions,
  content: string,
  siteUrl: string,
) {
  if (
    !template.includes('<!-- seo:start -->') ||
    !template.includes('<!-- seo:end -->') ||
    !template.includes('<div id="root"></div>')
  ) {
    throw new Error('The HTML template must contain the SEO markers and an empty React root.');
  }
  const metadata = createMetadata(options, siteUrl);
  const head = [
    `<title>${escapeHtml(metadata.title)}</title>`,
    ...metadata.meta.map(
      ({ name, property, content }) =>
        `<meta data-seo ${name ? `name="${name}"` : `property="${property}"`} content="${escapeHtml(content)}" />`,
    ),
    `<link data-seo rel="canonical" href="${escapeHtml(metadata.canonical)}" />`,
    ...metadata.alternates.map(
      ({ lang, href }) =>
        `<link data-seo rel="alternate" hreflang="${lang}" href="${escapeHtml(href)}" />`,
    ),
    ...(metadata.structuredData
      ? [
          `<script data-seo type="application/ld+json">${serializeStructuredData(metadata.structuredData)}</script>`,
        ]
      : []),
  ].join('\n');
  const copy = seoContent[options.locale];
  const base = `/${options.locale}`;
  const navigation = `<nav aria-label="Language"><a href="/en" lang="en">English</a> · <a href="/de" lang="de">Deutsch</a> · <a href="/fa" lang="fa">فارسی</a></nav>
    <nav><a href="${base}">${copy.homeLabel}</a> · <a href="${base}/projects">${copy.projectsLabel}</a> · <a href="${base}/resume">${copy.resumeLabel}</a> · <a href="${base}/books">${copy.booksLabel}</a></nav>`;
  const ui = messages[options.locale];
  const legalLinks = `<nav aria-label="Legal"><a href="${base}/${legalPaths.impressum}">${escapeHtml(ui.legalNotice)}</a> · <a href="${base}/${legalPaths.privacy}">${escapeHtml(ui.privacy)}</a></nav>`;

  return template
    .replace(
      /<html[^>]*>/,
      `<html lang="${options.locale}" dir="${options.locale === 'fa' ? 'rtl' : 'ltr'}" data-theme="dark">`,
    )
    .replace(
      /<!-- seo:start -->[\s\S]*?<!-- seo:end -->/,
      () => `<!-- seo:start -->\n${head}\n<!-- seo:end -->`,
    )
    .replace(
      '<div id="root"></div>',
      () =>
        `<div id="root"><main class="static-content">${navigation}${content}${legalLinks}</main></div>`,
    );
}

/** @param lastmod build date (YYYY-MM-DD). Builds run after every content change, so it is accurate. */
export function renderSitemap(pages: SeoOptions[], siteUrl: string, lastmod?: string) {
  const entries = pages
    .filter((page) => !page.noindex)
    .map((page) => {
      const metadata = createMetadata(page, siteUrl);
      const links = metadata.alternates
        .map(
          ({ lang, href }) =>
            `<xhtml:link rel="alternate" hreflang="${lang}" href="${escapeHtml(href)}" />`,
        )
        .join('');
      const date = lastmod ? `<lastmod>${escapeHtml(lastmod)}</lastmod>` : '';
      return `<url><loc>${escapeHtml(metadata.canonical)}</loc>${date}${links}</url>`;
    });
  return `<?xml version="1.0" encoding="UTF-8"?>\n<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9" xmlns:xhtml="http://www.w3.org/1999/xhtml">\n${entries.join('\n')}\n</urlset>\n`;
}

/**
 * Short facts in English. AI assistants quote facts, not navigation, so this comes first in llms.txt.
 * Everything here is either published API content or the editorial identity in content.ts.
 */
function llmsFacts(siteUrl: string, data: SnapshotData) {
  const text = (value: string) => value.replace(/[\r\n]+/g, ' ').trim();
  const { profile } = data;
  const place = identity.location;
  const facts = [
    `Name: ${personName('en', profile)} (Persian: ${identity.localizedName.fa})`,
    `Full name: ${profile?.fullName || identity.fullName}`,
    `Role: ${text(profile?.title || seoContent.en.jobTitle)}`,
    `Location: ${text(profile?.location || `${place.locality.en}, ${place.region.en}, ${place.country.en}`)}`,
  ];
  const jobs = data.experience ?? [];
  if (jobs.length)
    facts.push(
      `Experience: ${jobs
        .map(
          (job) =>
            `${text(job.jobTitle)} at ${text(job.companyName)} (${job.startDate.slice(0, 4)}–${job.endDate ? job.endDate.slice(0, 4) : 'present'})`,
        )
        .join('; ')}`,
    );
  if (data.education?.length)
    facts.push(
      `Education: ${data.education
        .map(
          (item) =>
            `${text(item.degreeName)}, ${text(item.fieldOfStudy)}, ${text(item.instituteName)} (${item.startDate}–${item.endDate ?? 'present'})`,
        )
        .join('; ')}`,
    );
  const skills = data.skills?.length ? flattenSkills(data.skills) : identity.topics;
  facts.push(`Skills: ${skills.map(text).join(', ')}`);
  if (data.certifications?.length)
    facts.push(
      `Certifications: ${data.certifications.map((item) => `${text(item.name)} (${text(item.institute)})`).join('; ')}`,
    );
  if (data.languages?.length)
    facts.push(
      `Languages: ${data.languages.map((item) => `${text(spokenLanguageName(item.name, 'en'))} ${item.level}`).join(', ')}`,
    );
  const contacts = (data.contacts ?? []).flatMap((contact) => {
    const value = safeHref(contact.url) ?? (contact.type === 'Email' ? contact.value : undefined);
    return value ? [`${contact.type}: ${value.replace(/^mailto:/i, '')}`] : [];
  });
  facts.push(
    ...(data.contacts === undefined
      ? [
          `Email: ${identity.email}`,
          `Website: ${identity.website}`,
          ...identity.sameAs.map((url) => `Profile: ${url}`),
        ]
      : contacts),
  );
  facts.push(`Résumé (HTML): ${siteUrl}/en/resume`);
  const pdf = safeHref(profile?.resumeUrl);
  if (pdf) facts.push(`Résumé (PDF): ${new URL(pdf, siteUrl).href}`);
  return facts.map((fact) => `- ${fact}`).join('\n');
}

// Agent guide: facts first, then every public page (same list as the sitemap).
export function renderLlmsText(pages: SeoOptions[], siteUrl: string, data: SnapshotData = {}) {
  const text = (value: string) => value.replace(/[\r\n]+/g, ' ').replace(/([\\[\]])/g, '\\$1');
  const sections = ['en', 'de', 'fa'].map((locale) => {
    const links = pages
      .filter((page) => page.locale === locale && !page.noindex)
      .map((page) => {
        const metadata = createMetadata(page, siteUrl);
        return `- [${text(metadata.title)}](${metadata.canonical}): ${text(metadata.description)}`;
      });
    return `## Pages (${locale === 'en' ? 'English' : locale === 'de' ? 'Deutsch' : 'فارسی'})\n\n${links.join('\n')}`;
  });
  const summary = data.profile?.description || seoContent.en.description;
  return `# ${identity.name}\n\n> ${text(summary)}\n\nEvery page listed below is served as pre-rendered HTML, so it can be read without JavaScript. The site is in English, German and Persian; the facts are the same in every language. This file is regenerated whenever published content changes.\n\n## Facts\n\n${llmsFacts(siteUrl, data)}\n\n${sections.join('\n\n')}\n`;
}
