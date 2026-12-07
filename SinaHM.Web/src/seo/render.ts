import type { Locale } from '../i18n/types';
import type {
  CustomSectionDetails,
  Education,
  Profile,
  Project,
  ProjectSummary,
  WorkExperience,
} from '../types/contracts';
import { identity, seoContent } from './content';
import { createMetadata, serializeStructuredData, type SeoOptions } from './metadata';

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

function projectLinks(locale: Locale, projects: ProjectSummary[]) {
  return projects
    .map(
      (project) =>
        `<article><h2><a href="/${locale}/projects/${project.id}">${escapeHtml(project.name)}</a></h2>${paragraphs(project.shortDescription)}</article>`,
    )
    .join('\n');
}

function experienceContent(label: string, experience: WorkExperience[]) {
  if (!experience.length) return '';
  const entries = experience.map(
    (job) => `<article>
    <h3>${escapeHtml(job.companyName)} — ${escapeHtml(job.jobTitle)}</h3>
    ${paragraphs(job.description)}
  </article>`,
  );
  return `<h2>${label}</h2>${entries.join('\n')}`;
}

function educationContent(label: string, education: Education[]) {
  if (!education.length) return '';
  const entries = education.map(
    (degree) => `<article>
    <h3>${escapeHtml(degree.instituteName)}</h3>
    <p>${escapeHtml(degree.degreeName)} · ${escapeHtml(degree.fieldOfStudy)}
      (${degree.startDate}${degree.endDate ? `–${degree.endDate}` : ''})</p>
    ${paragraphs(degree.description)}
  </article>`,
  );
  return `<h2>${label}</h2>${entries.join('\n')}`;
}

export function homeContent(
  locale: Locale,
  profile?: Profile | null,
  projects: ProjectSummary[] = [],
  experience: WorkExperience[] = [],
  education: Education[] = [],
) {
  const copy = seoContent[locale];
  return `<h1>${escapeHtml(profile?.fullName || identity.name)}</h1>
    <p>${escapeHtml(profile?.title || copy.jobTitle)}</p>
    ${paragraphs(profile?.description || copy.description)}
    ${paragraphs(profile?.aboutMe)}
    <h2>${copy.skillsLabel}</h2><p>${identity.topics.map(escapeHtml).join(' · ')}</p>
    <h2><a href="/${locale}/projects">${copy.projectsLabel}</a></h2>
    ${projectLinks(locale, projects)}
    ${experienceContent(copy.experienceLabel, experience)}
    ${educationContent(copy.educationLabel, education)}`;
}

export function resumeContent(
  locale: Locale,
  profile?: Profile | null,
  experience: WorkExperience[] = [],
  education: Education[] = [],
) {
  const copy = seoContent[locale];
  return `<h1>${escapeHtml(profile?.fullName || identity.name)} – ${copy.resumeLabel}</h1>
    <p>${escapeHtml(profile?.title || copy.jobTitle)}</p>
    ${paragraphs(profile?.aboutMe || profile?.description || copy.resumeDescription)}
    ${experienceContent(copy.experienceLabel, experience)}
    ${educationContent(copy.educationLabel, education)}
    <h2>${copy.skillsLabel}</h2><p>${identity.topics.map(escapeHtml).join(' · ')}</p>`;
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
  const navigation = `<nav aria-label="Language"><a href="/en" lang="en">English</a> · <a href="/de" lang="de">Deutsch</a> · <a href="/fa" lang="fa">فارسی</a></nav>
    <nav><a href="/${options.locale}">${copy.homeLabel}</a> · <a href="/${options.locale}/projects">${copy.projectsLabel}</a> · <a href="/${options.locale}/resume">${copy.resumeLabel}</a></nav>`;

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
      () => `<div id="root"><main class="static-content">${navigation}${content}</main></div>`,
    );
}

export function renderSitemap(pages: SeoOptions[], siteUrl: string) {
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
      return `<url><loc>${escapeHtml(metadata.canonical)}</loc>${links}</url>`;
    });
  return `<?xml version="1.0" encoding="UTF-8"?>\n<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9" xmlns:xhtml="http://www.w3.org/1999/xhtml">\n${entries.join('\n')}\n</urlset>\n`;
}
