import type { ReactNode } from 'react';
import { Link } from 'react-router';
import { useLocale } from '../i18n/LocaleProvider';
import { useProfile } from '../hooks/usePortfolio';
import { ExternalLink } from './ExternalLink';

/**
 * "Download CV": the owner's PDF file when one is published; otherwise the résumé page, which
 * opens the browser's "Save as PDF" dialog with the two-page print layout.
 * Renders nothing without a profile, so an empty site never offers a CV.
 */
export function DownloadCvLink({
  className,
  children,
}: {
  className?: string;
  children: ReactNode;
}) {
  const { locale } = useLocale();
  const profile = useProfile().data;
  if (!profile) return null;
  if (profile.resumeUrl) {
    return (
      <ExternalLink href={profile.resumeUrl} className={className} download>
        {children}
      </ExternalLink>
    );
  }
  return (
    <Link to={`/${locale}/resume?download=1`} className={className}>
      {children}
    </Link>
  );
}
