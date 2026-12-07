import { BriefcaseBusiness, FolderCheck, BookOpen } from 'lucide-react';
import { useLocale } from '../../i18n/LocaleProvider';
import { useExperience, useProjects, useResearch } from '../../hooks/usePortfolio';
import { experienceYears } from '../../utils/metrics';

export function Metrics() {
  const { locale, t } = useLocale();
  const experience = useExperience();
  const projects = useProjects();
  const research = useResearch();
  const years = experience.data ? experienceYears(experience.data) : null;
  const completed = projects.data?.filter((project) => project.status === 'Completed').length;
  const published = research.data?.filter((item) => item.status === 'Published').length;
  const metrics = [
    ...(years !== null && years > 0
      ? [{ value: years, label: t('recordedExperience'), icon: BriefcaseBusiness }]
      : []),
    ...(completed ? [{ value: completed, label: t('completedProjects'), icon: FolderCheck }] : []),
    ...(published ? [{ value: published, label: t('publishedResearch'), icon: BookOpen }] : []),
  ];
  // No invented numbers: without published data the row is simply not shown.
  if (!metrics.length) return null;
  return (
    <div className="metrics">
      {metrics.map((metric) => (
        <div className="metric" key={metric.label}>
          <metric.icon size={22} strokeWidth={1.4} />
          <div>
            <strong>
              {new Intl.NumberFormat(locale, { maximumFractionDigits: 1 }).format(metric.value)}
            </strong>
            <span>{metric.label}</span>
          </div>
        </div>
      ))}
    </div>
  );
}
