import { Link } from 'react-router';
import { Github, Globe, Braces, Layers3 } from 'lucide-react';
import type { ProjectSummary } from '../../types/contracts';
import { useLocale } from '../../i18n/LocaleProvider';
import { ContentImage, ExternalLink, Tags } from '../../components/ui';

export function ProjectCard({ project, index = 0 }: { project: ProjectSummary; index?: number }) {
  const { locale, t, label } = useLocale();
  return (
    <article className={`project-card card project-tone-${index % 3}`}>
      <Link
        to={`/${locale}/projects/${project.id}`}
        className="project-media"
        aria-label={`${t('caseStudy')}: ${project.name}`}
      >
        <ContentImage
          src={project.coverImageUrl}
          alt={project.name}
          fallback={<ProjectArtwork />}
        />
        <span className="project-media-tag">{label(project.type)}</span>
        {project.isFeatured && <span className="project-featured">{t('featured')}</span>}
      </Link>
      <div className="project-body">
        <div className="project-title-row">
          <h3>
            <Link to={`/${locale}/projects/${project.id}`}>{project.name}</Link>
          </h3>
          <span className={`status-tag ${project.status === 'Completed' ? 'status-complete' : ''}`}>
            {label(project.status)}
          </span>
        </div>
        <p className="project-description">{project.shortDescription}</p>
        {!!project.technologySkills.length && (
          <Tags values={project.technologySkills.map((skill) => skill.name)} />
        )}
        {!!project.architectureSkills.length && (
          <p className="project-patterns">
            <Layers3 size={14} />
            {project.architectureSkills.map((skill) => skill.name).join(' · ')}
          </p>
        )}
        <div className="project-links">
          <Link className="text-button" to={`/${locale}/projects/${project.id}`}>
            {t('caseStudy')}
          </Link>
          <div>
            <ExternalLink href={project.gitHubUrl} className="icon-button">
              <Github size={17} />
              <span className="sr-only">
                {t('repository')}: {project.name}
              </span>
            </ExternalLink>
            <ExternalLink href={project.demoUrl} className="icon-button">
              <Globe size={17} />
              <span className="sr-only">
                {t('liveDemo')}: {project.name}
              </span>
            </ExternalLink>
          </div>
        </div>
      </div>
    </article>
  );
}

export function ProjectArtwork() {
  return (
    <div className="project-artwork" aria-hidden="true">
      <div className="artwork-grid" />
      <div className="artwork-wire wire-one" />
      <div className="artwork-wire wire-two" />
      <div className="artwork-block block-one">
        <span />
        <span />
        <span />
      </div>
      <div className="artwork-block block-two">
        <Braces size={38} strokeWidth={1} />
      </div>
      <div className="artwork-block block-three">
        <Layers3 size={21} strokeWidth={1.3} />
      </div>
    </div>
  );
}
