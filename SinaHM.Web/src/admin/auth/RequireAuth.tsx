import { Navigate, Outlet, useLocation } from 'react-router';
import { useAuthState } from './useAuthState';

/**
 * Admin pages need a session. Without one, the sign-in page opens and afterwards returns here.
 * An expired session is not redirected: the layout asks for the password over the page instead.
 */
export function RequireAuth() {
  const auth = useAuthState();
  const location = useLocation();
  if (auth.status === 'signedOut')
    return (
      <Navigate
        to="/admin/login"
        replace
        state={{ from: `${location.pathname}${location.search}` }}
      />
    );
  return <Outlet />;
}

/** Only admin pages are valid return targets, never another site or the sign-in page itself. */
export function returnPath(state: unknown): string {
  const from = state && typeof state === 'object' && 'from' in state ? state.from : undefined;
  return typeof from === 'string' &&
    /^\/admin(\/|$)/.test(from) &&
    !/^\/admin\/(login|logout)/.test(from)
    ? from
    : '/admin';
}
