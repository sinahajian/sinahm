import { useState, type ReactNode } from 'react';
import { safeUrl } from '../utils/urls';

export function ContentImage({
  src,
  alt,
  className = '',
  eager = false,
  fallback,
}: {
  src?: string | null;
  alt: string;
  className?: string;
  eager?: boolean;
  fallback?: ReactNode;
}) {
  const [failed, setFailed] = useState<string>();
  const url = safeUrl(src);
  if (!url || failed === url) return <>{fallback}</>;
  return (
    <img
      src={url}
      alt={alt}
      loading={eager ? 'eager' : 'lazy'}
      decoding="async"
      className={className}
      onError={() => setFailed(url)}
    />
  );
}
