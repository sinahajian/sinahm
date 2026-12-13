import { useState } from 'react';
import { Link } from 'react-router';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { CircleAlert } from 'lucide-react';
import { login } from '../api/client';
import { Modal } from '../components/Dialog';
import { useNotify } from '../components/Notifications';
import { TextField } from '../forms/fields';
import { signIn } from './session';

/**
 * Opens over the current page when the session ends, so unsaved input stays where it is.
 * After signing in again, failed requests are repeated and the user can simply save again.
 */
export function SessionExpiredDialog({ userName }: { userName: string }) {
  const queryClient = useQueryClient();
  const notify = useNotify();
  const [password, setPassword] = useState('');
  const attempt = useMutation({
    mutationFn: () => login({ userName, password }),
    onSuccess: (response) => {
      signIn(response);
      void queryClient.invalidateQueries();
      notify({ kind: 'success', message: 'Signed in again. You can continue where you left off.' });
    },
  });
  return (
    <Modal title="Your session expired">
      <p className="admin-dialog-body">
        For your security, sessions end after a while. Your unsaved changes on this page are kept.
        Enter the password for <strong>{userName}</strong> to continue.
      </p>
      {attempt.error && (
        <p className="admin-inline-alert" role="alert">
          <CircleAlert size={16} aria-hidden="true" />
          {attempt.error.message}
        </p>
      )}
      <form
        noValidate
        onSubmit={(event) => {
          event.preventDefault();
          if (!attempt.isPending) attempt.mutate();
        }}
      >
        <TextField
          label="Password"
          name="reauth-password"
          type="password"
          value={password}
          onChange={setPassword}
          autoComplete="current-password"
        />
        <div className="admin-dialog-actions">
          <Link className="text-button" to="/admin/logout">
            Sign in as someone else
          </Link>
          <button
            type="submit"
            className="button button-primary button-small"
            disabled={attempt.isPending}
            aria-busy={attempt.isPending}
          >
            {attempt.isPending ? 'Signing in…' : 'Sign in'}
          </button>
        </div>
      </form>
    </Modal>
  );
}
