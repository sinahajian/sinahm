import { Link, useParams } from 'react-router';
import { Github, Globe, CalendarDays, Layers3 } from 'lucide-react';
import { useProject } from '../hooks/usePortfolio';
import { useLocale } from '../i18n/LocaleProvider';
import { ContentImage, ExternalLink, Prose, QueryPanel, Tags } from '../components/ui';
import { Seo } from '../components/Seo';
import { ArchitectureView } from '../features/architecture/ArchitectureView';
import NotFoundPage from './NotFoundPage';

export default function ProjectPage() {
  const { id } = useParams();
  const valid = /^\d+$/.test(id || '') && Number(id) > 0 && Number.isSafeInteger(Number(id));
  const query = useProject(Number(id), valid);
  const { locale, t, label, date } = useLocale();
  if (!valid || (!query.isPending && !query.isError && !query.data)) return <NotFoundPage />;
  const project = query.data;
  return (
    <div className="detail-page">
      <Seo
        title={project?.name || t('projects')}
        description={project?.shortDescription}
        project={project}
      />
      <Link to={`/${locale}/projects`} className="breadcrumb">
        {t('backProjects')}
      </Link>
      <QueryPanel query={query}>
        {project && (
          <>
            <header className="detail-header">
              <div className="tags">
                <span className="tag">{label(project.type)}</span>
                <span className="tag">{label(project.status)}</span>
              </div>
              <h1>{project.name}</h1>
              <p>{project.shortDescription}</p>
              <div className="detail-actions">
                <ExternalLink href={project.gitHubUrl} className="button button-primary">
                  <Github size={17} />
                  {t('repository')}
                </ExternalLink>
                <ExternalLink href={project.demoUrl} className="button button-secondary">
                  <Globe size={17} />
                  {t('liveDemo')}
                </ExternalLink>
                <ExternalLink href={project.websiteUrl} className="button button-secondary">
                  {t('website')}
                </ExternalLink>
              </div>
            </header>
            <ContentImage
              src={project.coverImageUrl}
              alt={project.name}
              className="detail-cover"
              eager
            />
            <div className="detail-layout">
              <div className="detail-copy">
                {project.overview && (
                  <section>
                    <h2>{t('overview')}</h2>
                    <Prose>{project.overview}</Prose>
                  </section>
                )}
                {project.description && (
                  <section>
                    <h2>{t('details')}</h2>
                    <Prose>{project.description}</Prose>
                  </section>
                )}
                {project.myResponsibilities && (
                  <section>
                    <h2>{t('contribution')}</h2>
                    <Prose>{project.myResponsibilities}</Prose>
                  </section>
                )}
              </div>
              <aside className="card project-facts">
                {project.startDate && (
                  <div>
                    <h3>
                      <CalendarDays size={16} />
                      {t('timeline')}
                    </h3>
                    <p>
                      {date(project.startDate)}
                      {project.endDate ? ` — ${date(project.endDate)}` : ''}
                    </p>
                  </div>
                )}
                {!!project.technologySkills.length && (
                  <div>
                    <h3>{t('technologies')}</h3>
                    <Tags values={project.technologySkills.map((skill) => skill.name)} />
                  </div>
                )}
                {!!project.architectureSkills.length && (
                  <div>
                    <h3>
                      <Layers3 size={16} />
                      {t('architecture')}
                    </h3>
                    <Tags values={project.architectureSkills.map((skill) => skill.name)} />
                  </div>
                )}
                <div>
                  <h3>{t('status')}</h3>
                  <p>{label(project.status)}</p>
                </div>
              </aside>
            </div>
            {!!(project.technologySkills.length + project.architectureSkills.length) && (
              <section className="detail-section">
                <h2>{t('architecture')}</h2>
                <div className="card architecture-card">
                  <ArchitectureView project={project} />
                </div>
              </section>
            )}
            {!!project.images.length && (
              <section className="detail-section">
                <h2>{t('screenshots')}</h2>
                <div className="screenshots">
                  {project.images.map((image, index) => (
                    <ContentImage
                      key={`${image}-${index}`}
                      src={image}
                      alt={`${project.name} — ${t('screenshots')} ${index + 1}`}
                    />
                  ))}
                </div>
              </section>
            )}
          </>
        )}
      </QueryPanel>
    </div>
  );
}
