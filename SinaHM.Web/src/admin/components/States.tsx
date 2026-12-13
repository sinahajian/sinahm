import type { ReactNode } from 'react';
import { CircleAlert, Inbox, LoaderCircle, RefreshCw } from 'lucide-react';
import { errorMessage } from '../api/client';

export function LoadingState({ label = 'Loading…' }: { label?: string }) {
  return (
    <div className="admin-state" role="status">
      <LoaderCircle className="admin-spin" size={20} aria-hidden="true" />
      <span>{label}</span>
    </div>
  );
}

export function ErrorState({ error, onRetry }: { error: unknown; onRetry?: () => void }) {
  return (
    <div className="admin-state admin-state-error" role="alert">
      <CircleAlert size={20} aria-hidden="true" />
      <div>
        <p className="admin-state-title">This could not be loaded.</p>
        <p>{errorMessage(error)}</p>
      </div>
      {onRetry && (
        <button type="button" className="button button-secondary button-small" onClick={onRetry}>
          <RefreshCw size={14} aria-hidden="true" />
          Try again
        </button>
      )}
    </div>
  );
}

export function EmptyState({ title, action }: { title: string; action?: ReactNode }) {
  return (
    <div className="admin-empty">
      <Inbox size={24} strokeWidth={1.4} aria-hidden="true" />
      <p>{title}</p>
      {action}
    </div>
  );
}

/** Loading, error (with retry) or the loaded data of one query. */
export function QueryContent<T>({
  query,
  loadingLabel,
  children,
}: {
  query: {
    isPending: boolean;
    isError: boolean;
    error: unknown;
    data: T | undefined;
    refetch: () => unknown;
  };
  loadingLabel?: string;
  children: (data: T) => ReactNode;
}) {
  if (query.isPending) return <LoadingState label={loadingLabel} />;
  if (query.isError || query.data === undefined)
    return <ErrorState error={query.error} onRetry={() => void query.refetch()} />;
  return <>{children(query.data)}</>;
}

export function VisibilityBadge({ visible }: { visible: boolean }) {
  return (
    <span className={`admin-badge ${visible ? 'admin-badge-positive' : 'admin-badge-muted'}`}>
      {visible ? 'Visible' : 'Hidden'}
    </span>
  );
}
