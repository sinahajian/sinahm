import type { ReactNode } from 'react';
import { CircleAlert, RefreshCw, Layers3 } from 'lucide-react';
import { useLocale } from '../i18n/LocaleProvider';

export function Skeleton({ className = '' }: { className?: string }) {
  return <div className={`skeleton ${className}`} aria-hidden="true" />;
}
export function LoadingCards() {
  const { t } = useLocale();
  return (
    <div className="grid gap-5 md:grid-cols-2" role="status" aria-label={t('loading')}>
      <span className="sr-only">{t('loading')}</span>
      {[0, 1].map((n) => (
        <div className="card skeleton-card" key={n}>
          <Skeleton className="h-28 mb-6" />
          <Skeleton className="h-5 w-2/3 mb-4" />
          <Skeleton className="h-4 w-4/5" />
        </div>
      ))}
    </div>
  );
}
export function EmptyState({ text }: { text?: string }) {
  const { t } = useLocale();
  return (
    <div className="empty-state">
      <Layers3 size={24} strokeWidth={1.3} aria-hidden="true" />
      <p>{text || t('empty')}</p>
    </div>
  );
}
export function ErrorState({ retry, text }: { retry: () => void; text?: string }) {
  const { t } = useLocale();
  return (
    <div className="error-state" role="status">
      <CircleAlert size={20} aria-hidden="true" />
      <p>{text || t('error')}</p>
      <button className="text-button" onClick={retry}>
        <RefreshCw size={14} />
        {t('retry')}
      </button>
    </div>
  );
}
export function QueryPanel({
  query,
  empty,
  emptyText,
  children,
}: {
  query: { isPending: boolean; isError: boolean; refetch: () => unknown };
  empty?: boolean;
  emptyText?: string;
  children: ReactNode;
}) {
  if (query.isPending) return <LoadingCards />;
  if (query.isError) return <ErrorState retry={() => void query.refetch()} />;
  if (empty) return <EmptyState text={emptyText} />;
  return <>{children}</>;
}
