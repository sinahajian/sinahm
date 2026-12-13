import { ApiError } from '../../services/client';
import { apiBase } from '../../services/config';
import { expireSession, getAccessToken } from '../auth/session';
import type { LoginRequest, LoginResponse, ProblemDetails } from '../contracts';

/** A failed admin request. `fieldErrors` holds the API's validation messages (field → messages). */
export class AdminApiError extends ApiError {
  constructor(
    status: number,
    message: string,
    public readonly fieldErrors: Record<string, string[]> = {},
  ) {
    super(status, message);
    this.name = 'AdminApiError';
  }

  get isValidation() {
    return this.status === 400 && Object.keys(this.fieldErrors).length > 0;
  }
}

/** Status 0: the request never got an answer. */
const offline = 'Could not reach the server. Check your connection and try again.';
const timeoutMs = 20_000;

/** A sentence for any error, for error states, dialogs and notifications. */
export function errorMessage(error: unknown): string {
  return error instanceof ApiError ? error.message : 'Something went wrong. Try again.';
}

/**
 * An authenticated request to /api/admin. A 401 means the API no longer accepts the token:
 * the session ends (the page asks for the password again) and the request fails.
 */
export async function adminRequest<T>(
  method: 'GET' | 'POST' | 'PUT' | 'DELETE',
  path: string,
  options: { body?: unknown; signal?: AbortSignal } = {},
): Promise<T> {
  const token = getAccessToken();
  if (!token) throw new AdminApiError(401, 'Your session has expired. Sign in again.');
  const response = await send(method, `/admin${path}`, { ...options, token });
  if (response.status === 401) expireSession(token);
  if (!response.ok) throw await toError(response);
  return readBody<T>(response);
}

/** Exchanges user name and password for a token. Here a 401 means wrong credentials. */
export async function login(request: LoginRequest): Promise<LoginResponse> {
  const response = await send('POST', '/auth/login', { body: request });
  if (!response.ok) throw await toError(response);
  return readBody<LoginResponse>(response);
}

async function send(
  method: string,
  path: string,
  { body, signal, token }: { body?: unknown; signal?: AbortSignal; token?: string },
): Promise<Response> {
  const headers: Record<string, string> = { Accept: 'application/json' };
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  if (token) headers.Authorization = `Bearer ${token}`;
  const timeout = AbortSignal.timeout(timeoutMs);
  try {
    return await fetch(new URL(`${apiBase}${path}`, window.location.origin), {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
      signal: signal ? AbortSignal.any([signal, timeout]) : timeout,
      credentials: 'omit',
      cache: 'no-store',
    });
  } catch (error) {
    // Cancelled by the caller (e.g. the page was left): keep the AbortError.
    if (signal?.aborted) throw error;
    throw new AdminApiError(
      0,
      timeout.aborted ? 'The server took too long to answer. Try again.' : offline,
    );
  }
}

async function toError(response: Response): Promise<AdminApiError> {
  const problem: ProblemDetails = response.headers.get('content-type')?.includes('json')
    ? await response.json().catch(() => ({}))
    : {};
  const errors = problem.errors ?? {};
  if (response.status === 400 && Object.keys(errors).length > 0)
    return new AdminApiError(400, 'Some fields need your attention.', errors);
  return new AdminApiError(response.status, problem.detail || defaultMessage(response.status));
}

function defaultMessage(status: number): string {
  if (status === 401) return 'Your session has expired. Sign in again.';
  if (status === 403) return 'You are not allowed to do this.';
  if (status === 404) return 'This item no longer exists.';
  if (status === 429) return 'Too many attempts. Wait a minute and try again.';
  if (status >= 500) return 'The server had a problem. Try again in a moment.';
  return 'The request was not accepted.';
}

async function readBody<T>(response: Response): Promise<T> {
  if (response.status === 204) return undefined as T;
  // Detect an SPA fallback page instead of treating HTML as data.
  if (!response.headers.get('content-type')?.includes('json'))
    throw new AdminApiError(502, 'The server sent an unexpected response.');
  return (await response.json()) as T;
}
