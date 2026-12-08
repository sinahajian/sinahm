import { Github, Globe, Smartphone } from 'lucide-react';
import type { ProjectSummary } from '../types/contracts';
import { useLocale } from '../i18n/LocaleProvider';
import { ExternalLink } from './ExternalLink';

export function ProjectLinks({ project }: { project: ProjectSummary }) {
  const { t } = useLocale();
  const links = [
    [project.gitHubUrl, 'repository', Github],
    [project.demoUrl, 'liveDemo', Globe],
    [project.websiteUrl, 'website', Globe],
    [project.androidUrl, 'androidApp', Smartphone],
    [project.iosUrl, 'iosApp', Smartphone],
  ] as const;
  return (
    <>
      {links.map(([href, label, Icon]) => (
        <ExternalLink key={label} href={href} className="text-button">
          <Icon size={16} aria-hidden="true" />
          {t(label)}
        </ExternalLink>
      ))}
    </>
  );
}
