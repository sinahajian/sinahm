import { QueryClient } from '@tanstack/react-query';
import { ApiError } from '../../services/client';

/**
 * The admin's own cache: always refetch on mount (the owner edits this data) and retry only
 * failures that may pass a second time (no answer, server errors).
 */
export function createAdminQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: {
        staleTime: 0,
        refetchOnWindowFocus: false,
        retry: (count, error) =>
          count < 1 &&
          error.name !== 'AbortError' &&
          !(error instanceof ApiError && error.status >= 400 && error.status < 500),
      },
      mutations: { retry: false },
    },
  });
}
