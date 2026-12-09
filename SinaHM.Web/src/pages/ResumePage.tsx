import { useEffect, useRef, type ReactNode } from 'react';
import { Link, useSearchParams } from 'react-router';
import { useIsFetching } from '@tanstack/react-query';
import { Download, MapPin, Printer } from 'lucide-react';
import { spokenLanguageName } from '../i18n/spokenLanguages';
import { useLocale } from '../i18n/LocaleProvider';
import {
  useCertifications,
  useContacts,
  useEducation,
  useExperience,
  usePersonFacts,
  useProfile,
  useProjects,
  useResearch,
  useSkills,
  useSpokenLanguages,
} from '../hooks/usePortfolio';
import { ContactIcon } from '../components/ContactIcon';
import { ContentImage, ErrorState, ExternalLink, LoadingCards, Prose } from '../components/ui';
import { Seo } from '../components/Seo';
import { contactUrl } from '../utils/contacts';
import { personName } from '../seo/content';
import type { Skill } from '../types/contracts';

/**
 * The résumé as a readable web page, built from the same API data as the rest of the site.
 * "Download PDF" opens the browser's print dialog ("Save as PDF"): the print styles turn the page
 * into a two-page A4 CV without the projects. If the owner publishes a PDF file, that file is offered too.
 * "?download=1" (used by the "Download CV" buttons) opens the dialog once all content has loaded.
 */
export default function ResumePage() {
  const { locale, t } = useLocale();
  const profile = useProfile();
  const data = profile.data;
  const facts = usePersonFacts();
  const name = personName(locale, data);
  const loading = useIsFetching() > 0;
  const [params, setParams] = useSearchParams();
  const downloadRequested = params.get('download') === '1';
  const printed = useRef(false);

  // The browser suggests the document title as the PDF file name, e.g. "Sina Manesh – Lebenslauf".
  useEffect(() => {
    let pageTitle = '';
    const before = () => {
      pageTitle = document.title;
      document.title = `${name} – ${t('resume')}`;
    };
    const after = () => {
      if (pageTitle) document.title = pageTitle;
    };
    window.addEventListener('beforeprint', before);
    window.addEventListener('afterprint', after);
    return () => {
      window.removeEventListener('beforeprint', before);
      window.removeEventListener('afterprint', after);
    };
  }, [name, t]);

  useEffect(() => {
    // Reset once the parameter is gone, so "Download CV" also works a second time on this page.
    if (!downloadRequested) {
      printed.current = false;
      return;
    }
    if (printed.current || !data || loading) return;
    printed.current = true;
    let cancelled = false;
    void assetsReady().then(() => {
      if (cancelled) return;
      window.print();
      setParams(
        (current) => {
          const next = new URLSearchParams(current);
          next.delete('download');
          return next;
        },
        { replace: true },
      );
    });
    return () => {
      cancelled = true;
      printed.current = false;
    };
  }, [downloadRequested, data, loading, setParams]);

  return (
    <div className="resume-page">
      <Seo page="resume" profile={data} facts={facts} />

      <div className="resume-toolbar">
        <Link to={`/${locale}`} className="breadcrumb">
          {t('backHome')}
        </Link>
        <div className="resume-toolbar-actions">
          {data?.resumeUrl ? (
            <>
              <button
                type="button"
                className="button button-secondary"
                onClick={() => window.print()}
              >
                <Printer size={16} aria-hidden="true" />
                {t('printResume')}
              </button>
              <ExternalLink href={data.resumeUrl} className="button button-primary" download>
                <Download size={16} aria-hidden="true" />
                {t('downloadPdf')}
              </ExternalLink>
            </>
          ) : (
            <button
              type="button"
              className="button button-primary"
              onClick={() => window.print()}
              title={t('savePdfHint')}
            >
              <Download size={16} aria-hidden="true" />
              {t('downloadPdf')}
            </button>
          )}
        </div>
      </div>

      {profile.isPending ? (
        <LoadingCards />
      ) : profile.isError ? (
        <ErrorState text={t('profileError')} retry={() => void profile.refetch()} />
      ) : (
        <article className="resume-sheet">
          <ResumeHeader />
          <ResumeSection title={t('summary')} show={Boolean(data?.aboutMe || data?.description)}>
            <Paragraphs text={data?.aboutMe || data?.description} />
          </ResumeSection>
          <ExperienceBlock />
          <ProjectsBlock />
          <EducationBlock />
          <SkillsBlock />
          <CertificationsBlock />
          <LanguagesBlock />
          <ResearchBlock />
        </article>
      )}
    </div>
  );
}

/** One <p> per paragraph: tighter than blank lines, which matters for the two-page print. */
function Paragraphs({ text }: { text?: string | null }) {
  const paragraphs = (text ?? '').split(/\n\s*\n/).filter((part) => part.trim());
  if (!paragraphs.length) return null;
  return (
    <div className="resume-paragraphs">
      {paragraphs.map((paragraph, index) => (
        <p key={index} className="prose-text">
          {paragraph.trim()}
        </p>
      ))}
    </div>
  );
}

/**
 * Fonts and images must be ready, or the PDF would show fallback fonts or an empty photo.
 * Never waits longer than three seconds (a lazy image might not load at all).
 */
async function assetsReady() {
  const images = Array.from(document.images, (image) =>
    image.complete || typeof image.decode !== 'function'
      ? Promise.resolve()
      : image.decode().catch(() => undefined),
  );
  const ready = Promise.all([document.fonts?.ready ?? Promise.resolve(), ...images]);
  await Promise.race([ready, new Promise((resolve) => setTimeout(resolve, 3000))]);
}

function ResumeHeader() {
  const { locale, t } = useLocale();
  const profile = useProfile().data;
  const contacts = useContacts().data ?? [];
  const name = personName(locale, profile);
  return (
    <header className="resume-header">
      <ContentImage src={profile?.photoUrl} alt={name} className="resume-photo" eager />
      <div>
        <h1>{name}</h1>
        {profile?.title && <p className="resume-role">{profile.title}</p>}
        <ul className="resume-contacts" aria-label={t('contact')}>
          {profile?.location && (
            <li>
              <MapPin size={14} aria-hidden="true" />
              {profile.location}
            </li>
          )}
          {contacts.map((contact) => {
            const href = contactUrl(contact);
            const content = (
              <>
                <ContactIcon type={contact.type} size={14} aria-hidden="true" />
                {contact.value}
              </>
            );
            return (
              <li key={contact.id}>
                {href ? <ExternalLink href={href}>{content}</ExternalLink> : content}
              </li>
            );
          })}
        </ul>
      </div>
    </header>
  );
}

/** One titled block of the résumé. Renders nothing when there is no content to show. */
function ResumeSection({
  title,
  show,
  className = '',
  children,
}: {
  title: string;
  show: boolean;
  className?: string;
  children: ReactNode;
}) {
  if (!show) return null;
  return (
    <section className={`resume-section ${className}`.trim()}>
      <h2>{title}</h2>
      <div className="resume-section-body">{children}</div>
    </section>
  );
}

/** A dated entry: period on the start side, details on the end side. */
function ResumeEntry({
  period,
  title,
  subtitle,
  children,
}: {
  period?: string;
  title: ReactNode;
  subtitle?: ReactNode;
  children?: ReactNode;
}) {
  return (
    <div className="resume-entry">
      <p className="resume-period">{period}</p>
      <div>
        <h3>{title}</h3>
        {subtitle && <p className="resume-subtitle">{subtitle}</p>}
        {children}
      </div>
    </div>
  );
}

function ExperienceBlock() {
  const { t, date } = useLocale();
  const jobs = useExperience().data ?? [];
  return (
    <ResumeSection title={t('experience')} show={jobs.length > 0}>
      {jobs.map((job) => (
        <ResumeEntry
          key={job.id}
          period={`${date(job.startDate)} – ${job.endDate ? date(job.endDate) : t('present')}`}
          title={job.jobTitle}
          subtitle={[job.companyName, job.location].filter(Boolean).join(' · ')}
        >
          <Prose>{job.description}</Prose>
          {!!(job.responsibilities.length + job.achievements.length) && (
            <ul className="resume-bullets">
              {[...job.responsibilities, ...job.achievements].map((text, i) => (
                <li key={i}>{text}</li>
              ))}
            </ul>
          )}
          {!!job.skills.length && (
            <p className="resume-tech">{job.skills.map((skill) => skill.name).join(' · ')}</p>
          )}
        </ResumeEntry>
      ))}
    </ResumeSection>
  );
}

function ProjectsBlock() {
  const { locale, t } = useLocale();
  const projects = useProjects().data ?? [];
  const featured = projects.filter((project) => project.isFeatured);
  const shown = featured.length ? featured : projects;
  // Projects stay on the web page but are left out of the printed/downloaded two-page CV.
  return (
    <ResumeSection title={t('selectedProjects')} show={shown.length > 0} className="screen-only">
      {shown.map((project) => (
        <ResumeEntry
          key={project.id}
          title={<Link to={`/${locale}/projects/${project.id}`}>{project.name}</Link>}
        >
          {project.shortDescription && <p>{project.shortDescription}</p>}
          {!!project.technologySkills.length && (
            <p className="resume-tech">
              {project.technologySkills.map((skill) => skill.name).join(' · ')}
            </p>
          )}
        </ResumeEntry>
      ))}
    </ResumeSection>
  );
}

function EducationBlock() {
  const { t } = useLocale();
  const items = useEducation().data ?? [];
  return (
    <ResumeSection title={t('education')} show={items.length > 0}>
      {items.map((item) => (
        <ResumeEntry
          key={item.id}
          period={`${item.startDate} – ${item.endDate ?? t('present')}`}
          title={[item.degreeName, item.fieldOfStudy].filter(Boolean).join(', ')}
          subtitle={[item.instituteName, item.grade].filter(Boolean).join(' · ')}
        >
          <Prose>{item.description}</Prose>
        </ResumeEntry>
      ))}
    </ResumeSection>
  );
}

function SkillsBlock() {
  const { t } = useLocale();
  const groups = useSkills().data ?? [];
  return (
    <ResumeSection title={t('skills')} show={groups.length > 0}>
      <dl className="resume-skills">
        {groups.map((group) => (
          <div key={group.id}>
            <dt>{group.name}</dt>
            <dd>{flattenSkills(group.children.length ? group.children : [group]).join(' · ')}</dd>
          </div>
        ))}
      </dl>
    </ResumeSection>
  );
}

function flattenSkills(skills: Skill[]): string[] {
  return skills.flatMap((skill) => [skill.name, ...flattenSkills(skill.children)]);
}

function CertificationsBlock() {
  const { t, date } = useLocale();
  const items = useCertifications().data ?? [];
  return (
    <ResumeSection title={t('certifications')} show={items.length > 0}>
      {items.map((item) => (
        <ResumeEntry
          key={item.id}
          period={item.issueDate ? date(item.issueDate) : undefined}
          title={
            item.credentialUrl ? (
              <ExternalLink href={item.credentialUrl}>{item.name}</ExternalLink>
            ) : (
              item.name
            )
          }
          subtitle={item.institute}
        />
      ))}
    </ResumeSection>
  );
}

function LanguagesBlock() {
  const { t, label, locale } = useLocale();
  const items = useSpokenLanguages().data ?? [];
  return (
    <ResumeSection title={t('languages')} show={items.length > 0}>
      <ul className="resume-inline-list">
        {items.map((item) => (
          <li key={item.id}>
            <strong>{spokenLanguageName(item.name, locale)}</strong> {label(item.level)}
            {item.certificate && ` (${item.certificate})`}
          </li>
        ))}
      </ul>
    </ResumeSection>
  );
}

function ResearchBlock() {
  const { t, date, label } = useLocale();
  const items = useResearch().data ?? [];
  return (
    <ResumeSection title={t('research')} show={items.length > 0}>
      {items.map((item) => (
        <ResumeEntry
          key={item.id}
          period={item.publicationDate ? date(item.publicationDate) : label(item.status)}
          title={
            item.publicationUrl ? (
              <ExternalLink href={item.publicationUrl}>{item.title}</ExternalLink>
            ) : (
              item.title
            )
          }
          subtitle={[item.authors.join(', '), item.conferenceName || item.publisher]
            .filter(Boolean)
            .join(' · ')}
        />
      ))}
    </ResumeSection>
  );
}
