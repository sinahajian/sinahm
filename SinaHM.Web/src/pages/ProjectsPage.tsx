import { useMemo } from 'react';
import { useSearchParams, Link } from 'react-router';
import { Search } from 'lucide-react';
import { useLocale } from '../i18n/LocaleProvider';
import { useProjects } from '../hooks/usePortfolio';
import { QueryPanel } from '../components/ui';
import { ProjectCard } from '../features/projects/ProjectCard';
import { Seo } from '../components/Seo';

export default function ProjectsPage() {
  const { locale, t, label } = useLocale();
  const projects = useProjects();
  const [params, setParams] = useSearchParams();
  const search = params.get('q') || '';
  const type = params.get('type') || '';
  const types = useMemo(
    () => [...new Set(projects.data?.map((project) => project.type))],
    [projects.data],
  );
  const filtered = projects.data?.filter(
    (project) =>
      (!type || project.type === type) &&
      `${project.name} ${project.shortDescription}`
        .toLocaleLowerCase(locale)
        .includes(search.toLocaleLowerCase(locale)),
  );
  const update = (key: string, value: string) =>
    setParams(
      (previous) => {
        const next = new URLSearchParams(previous);
        if (value) next.set(key, value);
        else next.delete(key);
        return next;
      },
      { replace: true },
    );
  return (
    <>
      <Seo page="projects" />
      <div className="page-header">
        <Link to={`/${locale}`} className="breadcrumb">
          {t('home')} / {t('projects')}
        </Link>
        <p className="eyebrow">
          <span />
          {t('selectedWork')}
        </p>
        <h1>{t('projectsTitle')}</h1>
        <p>{t('projectsIntro')}</p>
      </div>
      <div className="project-filters">
        <div className="filter-tabs" role="group" aria-label={t('projectType')}>
          <button
            className={!type ? 'selected' : ''}
            aria-pressed={!type}
            onClick={() => update('type', '')}
          >
            {t('all')}
          </button>
          {types.map((value) => (
            <button
              key={value}
              aria-pressed={type === value}
              className={type === value ? 'selected' : ''}
              onClick={() => update('type', value)}
            >
              {label(value)}
            </button>
          ))}
        </div>
        <div className="search-input">
          <Search size={17} aria-hidden="true" />
          <input
            type="search"
            value={search}
            onChange={(event) => update('q', event.target.value)}
            aria-label={t('search')}
            placeholder={t('search')}
          />
        </div>
      </div>
      <QueryPanel query={projects} empty={!projects.data?.length} emptyText={t('projectsEmpty')}>
        {filtered?.length ? (
          <div className="projects-grid projects-page-grid">
            {filtered.map((project, index) => (
              <ProjectCard project={project} key={project.id} index={index} />
            ))}
          </div>
        ) : (
          <div className="empty-state" role="status">
            <p>{t('noResults')}</p>
            <button className="text-button" onClick={() => setParams({})}>
              {t('clearFilters')}
            </button>
          </div>
        )}
      </QueryPanel>
    </>
  );
}
