import { Link, useNavigate } from 'react-router';
import { changePassword, useCreateUser, useDeleteUser, useUsers } from '../api/accounts';
import { useAuthState } from '../auth/useAuthState';
import { DataTable } from '../components/DataTable';
import { DeleteButton } from '../components/DeleteButton';
import { useNotify } from '../components/Notifications';
import { EmptyState, QueryContent } from '../components/States';
import type { ChangePasswordRequest, CreateUserRequest } from '../contracts';
import { ErrorSummary } from '../forms/ErrorSummary';
import { FormActions } from '../forms/FormActions';
import { TextField } from '../forms/fields';
import { useAdminForm } from '../forms/useAdminForm';
import { AdminPage } from '../layout/AdminPage';

export function UsersPage() {
  const users = useUsers();
  const remove = useDeleteUser();
  const notify = useNotify();
  const navigate = useNavigate();
  const auth = useAuthState();
  const currentUser =
    auth.status === 'active'
      ? auth.session.userName
      : auth.status === 'expired'
        ? auth.userName
        : '';
  return (
    <AdminPage
      title="Users"
      description="All accounts have administrator access. The backend prevents deletion of the last account."
      actions={
        <Link className="button button-primary button-small" to="/admin/users/new">
          New user
        </Link>
      }
    >
      <QueryContent query={users} loadingLabel="Loading users…">
        {(rows) => (
          <DataTable
            caption="Users"
            rows={rows}
            rowKey={(user) => user.id}
            columns={[
              { header: 'User name', cell: (user) => user.userName },
              {
                header: 'Account',
                cell: (user) => (user.userName === currentUser ? 'Your account' : 'Administrator'),
              },
            ]}
            actions={(user) => (
              <DeleteButton
                label={`user “${user.userName}”`}
                message={
                  user.userName === currentUser
                    ? 'Deleting your account will sign you out. This cannot be undone.'
                    : 'This account will permanently lose access. This cannot be undone.'
                }
                onDelete={async () => {
                  await remove.mutateAsync(user.id);
                  if (user.userName === currentUser) {
                    navigate('/admin/logout', { replace: true });
                  } else notify({ kind: 'success', message: 'User deleted.' });
                }}
              />
            )}
            empty={<EmptyState title="No users found." />}
          />
        )}
      </QueryContent>
    </AdminPage>
  );
}

export function NewUserPage() {
  const create = useCreateUser();
  const navigate = useNavigate();
  const notify = useNotify();
  const initial: CreateUserRequest = { userName: '', password: '' };
  const form = useAdminForm(initial, {
    onSubmit: (values) => create.mutateAsync(values),
    onSaved: () => {
      notify({ kind: 'success', message: 'User created.' });
      navigate('/admin/users');
    },
  });
  return (
    <AdminPage
      title="New user"
      description="Create an administrator account."
      back={{ to: '/admin/users', label: 'Users' }}
    >
      <form className="admin-form" noValidate onSubmit={form.handleSubmit}>
        <ErrorSummary {...form.summary} />
        <TextField label="User name" required autoComplete="off" {...form.field('userName')} />
        <TextField
          label="Password"
          type="password"
          required
          autoComplete="new-password"
          {...form.field('password')}
        />
        <FormActions
          submitLabel="Create user"
          submitting={form.submitting}
          dirty={form.dirty}
          cancelTo="/admin/users"
        />
      </form>
      {form.unsavedChangesDialog}
    </AdminPage>
  );
}

export function PasswordPage() {
  const navigate = useNavigate();
  const notify = useNotify();
  const initial: ChangePasswordRequest = { currentPassword: '', newPassword: '' };
  const form = useAdminForm(initial, {
    onSubmit: changePassword,
    onSaved: () => {
      notify({ kind: 'success', message: 'Password changed.' });
      navigate('/admin');
    },
  });
  return (
    <AdminPage title="Change password" back={{ to: '/admin', label: 'Overview' }}>
      <form className="admin-form" noValidate onSubmit={form.handleSubmit}>
        <ErrorSummary {...form.summary} />
        <TextField
          label="Current password"
          type="password"
          required
          autoComplete="current-password"
          {...form.field('currentPassword')}
        />
        <TextField
          label="New password"
          type="password"
          required
          autoComplete="new-password"
          {...form.field('newPassword')}
        />
        <FormActions
          submitLabel="Change password"
          submitting={form.submitting}
          dirty={form.dirty}
          cancelTo="/admin"
        />
      </form>
      {form.unsavedChangesDialog}
    </AdminPage>
  );
}
