import { useEffect, useState, type ReactNode } from 'react';
import { QueryClientProvider, type QueryClient } from '@tanstack/react-query';
import { createBrowserRouter, RouterProvider } from 'react-router';
import { createAdminQueryClient } from './api/queryClient';
import { NotificationsProvider } from './components/Notifications';
import { adminRoutes } from './routes';
import '../styles/admin.css';

/**
 * The admin area (/admin), loaded only when an admin URL is opened, so visitors never download it.
 * It has its own data router, which "warn before leaving unsaved changes" needs (useBlocker),
 * and its own query cache, separate from the public site's.
 */
export default function AdminApp() {
  const [router] = useState(() => createBrowserRouter(adminRoutes));
  const [queryClient] = useState(createAdminQueryClient);
  useEffect(() => {
    // Admin pages are never meant for search results (nginx also sends X-Robots-Tag).
    let robots = document.querySelector<HTMLMetaElement>('meta[name="robots"]');
    if (!robots) {
      robots = document.createElement('meta');
      robots.name = 'robots';
      document.head.append(robots);
    }
    robots.content = 'noindex, nofollow';
  }, []);
  return (
    <AdminProviders queryClient={queryClient}>
      <RouterProvider router={router} />
    </AdminProviders>
  );
}

export function AdminProviders({
  queryClient,
  children,
}: {
  queryClient: QueryClient;
  children: ReactNode;
}) {
  return (
    <QueryClientProvider client={queryClient}>
      <NotificationsProvider>{children}</NotificationsProvider>
    </QueryClientProvider>
  );
}
