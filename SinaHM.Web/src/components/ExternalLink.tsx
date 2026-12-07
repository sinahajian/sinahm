import type { ReactNode } from 'react';
import { safeUrl } from '../utils/urls';

export function ExternalLink({
  href,
  children,
  className = '',
  download = false,
}: {
  href?: string | null;
  children: ReactNode;
  className?: string;
  download?: boolean;
}) {
  const url = safeUrl(href, 'contact');
  if (!url) return null;
  return (
    <a
      className={className}
      href={url}
      target="_blank"
      rel="noopener noreferrer"
      download={download || undefined}
    >
      {children}
    </a>
  );
}
