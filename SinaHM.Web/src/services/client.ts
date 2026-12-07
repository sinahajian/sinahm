import { apiBase } from './config';

export class ApiError extends Error {
  constructor(
    public readonly status: number,
    message = 'Request failed',
  ) {
    super(message);
    this.name = 'ApiError';
  }
}

export async function get<T>(path: string, signal?: AbortSignal, lang?: string): Promise<T> {
  const url = new URL(`${apiBase}${path}`, window.location.origin);
  if (lang) url.searchParams.set('lang', lang);
  const response = await fetch(url, {
    headers: { Accept: 'application/json' },
    signal: signal
      ? AbortSignal.any([signal, AbortSignal.timeout(12000)])
      : AbortSignal.timeout(12000),
    credentials: 'omit',
  });
  if (!response.ok) throw new ApiError(response.status);
  // Detect accidental SPA fallback HTML instead of silently treating it as portfolio data.
  if (!response.headers.get('content-type')?.includes('application/json'))
    throw new ApiError(502, 'Expected JSON');
  return response.json() as Promise<T>;
}

export async function getOptional<T>(
  path: string,
  signal?: AbortSignal,
  lang?: string,
): Promise<T | null> {
  try {
    return await get<T>(path, signal, lang);
  } catch (error) {
    if (error instanceof ApiError && error.status === 404) return null;
    throw error;
  }
}
