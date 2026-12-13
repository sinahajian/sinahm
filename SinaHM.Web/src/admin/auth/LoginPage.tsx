import { useEffect, useState } from 'react';
import { Navigate, useLocation } from 'react-router';
import { useMutation } from '@tanstack/react-query';
import { CircleAlert, Info, LockKeyhole } from 'lucide-react';
import { AdminApiError, login } from '../api/client';
import { normalizeFieldErrors } from '../forms/fieldErrors';
import { TextField } from '../forms/fields';
import { returnPath } from './RequireAuth';
import { signIn } from './session';
import { useAuthState } from './useAuthState';

export default function LoginPage() {
  const auth = useAuthState();
  const location = useLocation();
  const [userName, setUserName] = useState('');
  const [password, setPassword] = useState('');
  const attempt = useMutation({ mutationFn: login, onSuccess: signIn });
  useEffect(() => {
    document.title = 'Sign in · SinaHM admin';
  }, []);

  if (auth.status === 'active') return <Navigate to={returnPath(location.state)} replace />;

  const error = attempt.error;
  const fieldErrors =
    error instanceof AdminApiError && error.isValidation
      ? normalizeFieldErrors(error.fieldErrors)
      : {};
  const notice =
    auth.status === 'expired' || (auth.status === 'signedOut' && auth.reason === 'expired')
      ? 'Your session expired. Sign in again to continue.'
      : auth.status === 'signedOut' && auth.reason === 'signedOut'
        ? 'You have been signed out.'
        : null;

  return (
    <main className="admin-login">
      <div className="admin-login-card">
        <div className="admin-login-icon" aria-hidden="true">
          <LockKeyhole size={22} />
        </div>
        <h1>Sign in</h1>
        <p className="muted">Manage the content of your portfolio.</p>
        {notice && !error && (
          <p className="admin-inline-note" role="status">
            <Info size={16} aria-hidden="true" />
            {notice}
          </p>
        )}
        {error && !(error instanceof AdminApiError && error.isValidation) && (
          <p className="admin-inline-alert" role="alert">
            <CircleAlert size={16} aria-hidden="true" />
            {error.message}
          </p>
        )}
        <form
          noValidate
          onSubmit={(event) => {
            event.preventDefault();
            if (!attempt.isPending) attempt.mutate({ userName, password });
          }}
        >
          <TextField
            label="User name"
            name="userName"
            value={userName}
            onChange={setUserName}
            error={fieldErrors.userName?.join(' ')}
            autoComplete="username"
            required
          />
          <TextField
            label="Password"
            name="password"
            type="password"
            value={password}
            onChange={setPassword}
            error={fieldErrors.password?.join(' ')}
            autoComplete="current-password"
            required
          />
          <button
            type="submit"
            className="button button-primary"
            disabled={attempt.isPending}
            aria-busy={attempt.isPending}
          >
            {attempt.isPending ? 'Signing in…' : 'Sign in'}
          </button>
        </form>
        <a className="text-button" href="/">
          Back to the website
        </a>
      </div>
    </main>
  );
}
