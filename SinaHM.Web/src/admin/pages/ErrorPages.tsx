import { Link, useRouteError } from 'react-router';
import { EmptyState } from '../components/States';
import { AdminPage } from '../layout/AdminPage';

export function AdminNotFoundPage() {
  return (
    <AdminPage title="Page not found">
      <EmptyState
        title="This admin page does not exist."
        action={
          <Link className="button button-secondary button-small" to="/admin">
            Go to the overview
          </Link>
        }
      />
    </AdminPage>
  );
}

/** Shown instead of a blank page when an admin page crashes while rendering. */
export function AdminRouteError() {
  const error = useRouteError();
  console.error(error);
  return (
    <main className="admin-login">
      <div className="admin-login-card">
        <h1>Something went wrong</h1>
        <p className="muted">This page could not be shown. Unsaved changes on it are lost.</p>
        <button
          type="button"
          className="button button-primary"
          onClick={() => window.location.reload()}
        >
          Reload
        </button>
        <a className="text-button" href="/admin">
          Go to the overview
        </a>
      </div>
    </main>
  );
}
