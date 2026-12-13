import type { LoginResponse } from '../contracts';

/**
 * The admin session: one JWT, kept in sessionStorage so it survives a reload but not the tab.
 * Plain module state (no React) so the API client can read the token and end the session on a 401.
 *
 * - `active`: signed in.
 * - `expired`: the token ran out (timer) or the API rejected it. The page stays as it is and a
 *   dialog asks for the password again, so unsaved form input is not lost.
 * - `signedOut`: no session; protected routes redirect to the sign-in page.
 */
export interface Session {
  accessToken: string;
  userName: string;
  /** Milliseconds since the epoch. */
  expiresAt: number;
}

export type AuthState =
  | { status: 'signedOut'; reason?: 'expired' | 'signedOut' }
  | { status: 'active'; session: Session }
  | { status: 'expired'; userName: string };

const storageKey = 'sinahm-admin-session';
// setTimeout overflows above this and would fire immediately.
const maxTimerDelay = 2 ** 31 - 1;

let state: AuthState = { status: 'signedOut' };
let expiryTimer: ReturnType<typeof setTimeout> | undefined;
const listeners = new Set<() => void>();

export function getAuthState(): AuthState {
  return state;
}

export function subscribe(listener: () => void): () => void {
  listeners.add(listener);
  return () => listeners.delete(listener);
}

export function getAccessToken(): string | null {
  return state.status === 'active' ? state.session.accessToken : null;
}

/** Reads the stored session. A stored session that has already expired is dropped. */
export function initSession() {
  const stored = readStored();
  if (!stored) setState({ status: 'signedOut' });
  else if (stored.expiresAt <= Date.now()) {
    clearStored();
    setState({ status: 'signedOut', reason: 'expired' });
  } else setState({ status: 'active', session: stored });
}

export function signIn(response: LoginResponse) {
  const session: Session = {
    accessToken: response.accessToken,
    userName: response.userName,
    expiresAt: Date.parse(response.expiresAt),
  };
  writeStored(session);
  setState({ status: 'active', session });
}

export function signOut() {
  clearStored();
  setState({ status: 'signedOut', reason: 'signedOut' });
}

/**
 * Ends the active session but keeps the user's page. Pass the token a request was sent with:
 * a late 401 for an old token must not end a session that was renewed in the meantime.
 */
export function expireSession(token?: string) {
  if (state.status !== 'active' || (token && token !== state.session.accessToken)) return;
  clearStored();
  setState({ status: 'expired', userName: state.session.userName });
}

function setState(next: AuthState) {
  state = next;
  clearTimeout(expiryTimer);
  if (next.status === 'active') scheduleExpiry(next.session);
  listeners.forEach((listener) => listener());
}

function scheduleExpiry(session: Session) {
  // Without a known expiry, the API's 401 ends the session instead.
  if (!Number.isFinite(session.expiresAt)) return;
  const delay = Math.min(Math.max(session.expiresAt - Date.now(), 0), maxTimerDelay);
  expiryTimer = setTimeout(() => {
    if (Date.now() >= session.expiresAt) expireSession(session.accessToken);
    else scheduleExpiry(session);
  }, delay);
}

// Timers are delayed while a laptop sleeps; check again when the tab becomes visible.
function checkExpiry() {
  if (state.status === 'active' && state.session.expiresAt <= Date.now()) expireSession();
}

function readStored(): Session | null {
  try {
    const value: unknown = JSON.parse(sessionStorage.getItem(storageKey) ?? 'null');
    if (
      value &&
      typeof value === 'object' &&
      'accessToken' in value &&
      typeof value.accessToken === 'string' &&
      'userName' in value &&
      typeof value.userName === 'string' &&
      'expiresAt' in value &&
      typeof value.expiresAt === 'number'
    )
      return {
        accessToken: value.accessToken,
        userName: value.userName,
        expiresAt: value.expiresAt,
      };
  } catch {
    /* Unavailable storage or damaged value: start signed out. */
  }
  return null;
}

function writeStored(session: Session) {
  try {
    sessionStorage.setItem(storageKey, JSON.stringify(session));
  } catch {
    /* The session still works until the page is reloaded. */
  }
}

function clearStored() {
  try {
    sessionStorage.removeItem(storageKey);
  } catch {
    /* Nothing stored. */
  }
}

initSession();
if (typeof document !== 'undefined') document.addEventListener('visibilitychange', checkExpiry);
