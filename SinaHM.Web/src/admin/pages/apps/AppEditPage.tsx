import { useNavigate, useParams } from 'react-router';
import { appsResource, useResourceItem, useSaveResource } from '../../api/resources';
import { useNotify } from '../../components/Notifications';
import { QueryContent } from '../../components/States';
import { appPlatforms, type AppAdmin, type SaveAppRequest } from '../../contracts';
import { ErrorSummary } from '../../forms/ErrorSummary';
import { FormActions } from '../../forms/FormActions';
import { NumberField, SelectField, TextAreaField, TextField } from '../../forms/fields';
import { useAdminForm } from '../../forms/useAdminForm';
import { AdminPage } from '../../layout/AdminPage';
import { AdminNotFoundPage } from '../ErrorPages';

const listPath = '/admin/apps';

/** /admin/apps/new creates, /admin/apps/:id edits. */
export default function AppEditPage() {
  const { id } = useParams();
  if (id === undefined) return <AppEditor />;
  const appId = Number(id);
  if (!Number.isInteger(appId) || appId <= 0) return <AdminNotFoundPage />;
  return <ExistingApp id={appId} />;
}

function ExistingApp({ id }: { id: number }) {
  const app = useResourceItem(appsResource, id);
  return (
    <QueryContent query={app} loadingLabel="Loading app…">
      {(data) => <AppEditor key={data.id} app={data} />}
    </QueryContent>
  );
}

function toForm(app?: AppAdmin): SaveAppRequest {
  return {
    name: app?.name ?? '',
    platform: app?.platform ?? 'Android',
    appIdentifier: app?.appIdentifier ?? '',
    latestVersionCode: app?.latestVersionCode ?? 1,
    minimumSupportedVersionCode: app?.minimumSupportedVersionCode ?? 1,
    updateMessage: app?.updateMessage ?? '',
    storeUrl: app?.storeUrl ?? '',
  };
}

/** The public request the app sends, so it can be copied into the client. */
function checkUpdatePath(app: Pick<SaveAppRequest, 'appIdentifier' | 'platform'>) {
  const query = new URLSearchParams({ appIdentifier: app.appIdentifier, platform: app.platform });
  return `/api/apps/check-update?${query.toString()}`;
}

function AppEditor({ app }: { app?: AppAdmin }) {
  const navigate = useNavigate();
  const notify = useNotify();
  const save = useSaveResource(appsResource, app?.id);
  const form = useAdminForm(toForm(app), {
    onSubmit: (values) => save.mutateAsync(values),
    onSaved: () => {
      notify({ kind: 'success', message: app ? 'App saved.' : 'App created.' });
      navigate(listPath);
    },
  });
  const android = form.values.platform === 'Android';

  return (
    <AdminPage title={app ? `Edit ${app.name}` : 'New app'} back={{ to: listPath, label: 'Apps' }}>
      <form className="admin-form" noValidate onSubmit={form.handleSubmit}>
        <ErrorSummary {...form.summary} />
        <div className="admin-form-grid">
          <TextField label="Name" required {...form.field('name')} />
          <SelectField
            label="Platform"
            required
            options={appPlatforms}
            {...form.field('platform')}
          />
          <TextField
            label={android ? 'Package name' : 'Bundle ID'}
            required
            hint={
              android
                ? 'The applicationId from Android, e.g. com.example.app.'
                : 'The bundle identifier from Xcode, e.g. com.example.app.'
            }
            {...form.field('appIdentifier')}
          />
          <TextField
            label="Store link"
            type="url"
            required
            hint={
              android
                ? 'https://play.google.com/store/apps/details?id=…'
                : 'https://apps.apple.com/app/…'
            }
            {...form.field('storeUrl')}
          />
          <NumberField
            label="Latest version code"
            required
            hint={
              android
                ? 'The versionCode of the newest release. Older apps are offered the update.'
                : 'The build number of the newest release. Older apps are offered the update.'
            }
            {...form.field('latestVersionCode')}
          />
          <NumberField
            label="Minimum supported version code"
            required
            hint="Apps below this must update before they can be used. Raise it only when old versions stop working."
            {...form.field('minimumSupportedVersionCode')}
          />
          <TextAreaField
            label="Update message"
            hint="Shown to users when an update is available. Up to 2000 characters."
            {...form.field('updateMessage')}
          />
        </div>
        <FormActions
          submitLabel={app ? 'Save changes' : 'Create app'}
          submitting={form.submitting}
          dirty={form.dirty}
          cancelTo={listPath}
        />
      </form>
      {app && (
        <p className="admin-hint">
          The app checks for updates with <code>GET {checkUpdatePath(app)}</code>
        </p>
      )}
      {form.unsavedChangesDialog}
    </AdminPage>
  );
}
