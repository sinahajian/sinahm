import { Link } from 'react-router';
import { Pencil, Plus } from 'lucide-react';
import { appsResource, useDeleteResource, useResourceList } from '../../api/resources';
import { DataTable } from '../../components/DataTable';
import { DeleteButton } from '../../components/DeleteButton';
import { useNotify } from '../../components/Notifications';
import { EmptyState, QueryContent } from '../../components/States';
import type { AppAdmin } from '../../contracts';
import { AdminPage } from '../../layout/AdminPage';

export default function AppsPage() {
  const apps = useResourceList(appsResource);
  const remove = useDeleteResource(appsResource);
  const notify = useNotify();
  const name = (app: AppAdmin) => `${app.platform} app “${app.name}”`;

  return (
    <AdminPage
      title="Apps"
      description="Your published apps ask this list whether an update is available."
      actions={
        <Link className="button button-primary button-small" to="/admin/apps/new">
          <Plus size={16} aria-hidden="true" />
          New app
        </Link>
      }
    >
      <QueryContent query={apps} loadingLabel="Loading apps…">
        {(rows) => (
          <DataTable
            caption="Apps"
            rows={rows}
            rowKey={(app) => app.id}
            columns={[
              {
                header: 'Name',
                cell: (app) => <Link to={`/admin/apps/${app.id}`}>{app.name}</Link>,
              },
              { header: 'Platform', cell: (app) => app.platform },
              {
                header: 'Identifier',
                cell: (app) => (
                  <span className="admin-truncate" title={app.appIdentifier}>
                    {app.appIdentifier}
                  </span>
                ),
              },
              { header: 'Latest', cell: (app) => app.latestVersionCode, numeric: true },
              { header: 'Minimum', cell: (app) => app.minimumSupportedVersionCode, numeric: true },
            ]}
            actions={(app) => (
              <>
                <Link
                  className="admin-icon-button"
                  to={`/admin/apps/${app.id}`}
                  aria-label={`Edit ${name(app)}`}
                  title="Edit"
                >
                  <Pencil size={16} aria-hidden="true" />
                </Link>
                <DeleteButton
                  label={name(app)}
                  message="Installed copies of this app will no longer find update information."
                  onDelete={async () => {
                    await remove.mutateAsync(app.id);
                    notify({ kind: 'success', message: 'App deleted.' });
                  }}
                />
              </>
            )}
            empty={
              <EmptyState
                title="No apps yet."
                action={
                  <Link className="button button-secondary button-small" to="/admin/apps/new">
                    Add the first app
                  </Link>
                }
              />
            }
          />
        )}
      </QueryContent>
    </AdminPage>
  );
}
