import { lazy, Suspense, useState } from 'react';
import { Network, List, Box } from 'lucide-react';
import { useLocale } from '../../i18n/LocaleProvider';
import { usePreferences } from '../../hooks/usePreferences';
import { Tags, EmptyState } from '../../components/ui';
import type { ProjectSummary } from '../../types/contracts';

const ArchitectureGraph = lazy(() => import('./ArchitectureGraph'));

export function ArchitectureView({ project }: { project: ProjectSummary }) {
  const { t } = useLocale();
  const { lightweight, reducedMotion } = usePreferences();
  const [interactive, setInteractive] = useState(false);
  const hasLinks = project.technologySkills.length + project.architectureSkills.length > 0;
  if (!hasLinks) return <EmptyState text={t('noConnections')} />;
  const showGraph = interactive && !lightweight;
  return (
    <>
      {showGraph ? (
        <Suspense fallback={<ConnectionList project={project} />}>
          <ArchitectureGraph project={project} reducedMotion={reducedMotion} />
        </Suspense>
      ) : (
        <ConnectionList project={project} />
      )}
      <div className="architecture-footer">
        <span>{showGraph ? t('graphHint') : t('relationships')}</span>
        {!lightweight && (
          <button className="text-button" onClick={() => setInteractive(!interactive)}>
            {showGraph ? <List size={16} /> : <Network size={16} />}
            {showGraph ? t('simpleView') : t('openGraph')}
          </button>
        )}
      </div>
    </>
  );
}

function ConnectionList({ project }: { project: ProjectSummary }) {
  const { t } = useLocale();
  return (
    <div className="connection-list">
      <div className="connection-group">
        <h3>{t('technologies')}</h3>
        <Tags values={project.technologySkills.map((skill) => skill.name)} />
      </div>
      <div className="connection-center">
        <span className="small-icon">
          <Box size={25} />
        </span>
        <strong>{project.name}</strong>
      </div>
      <div className="connection-group">
        <h3>{t('architecture')}</h3>
        <Tags values={project.architectureSkills.map((skill) => skill.name)} />
      </div>
    </div>
  );
}
