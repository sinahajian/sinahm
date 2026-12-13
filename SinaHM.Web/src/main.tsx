import { StrictMode, Suspense, lazy } from 'react';
import { createRoot } from 'react-dom/client';
import { QueryClientProvider } from '@tanstack/react-query';
import { BrowserRouter } from 'react-router';
import { PreferencesProvider } from './hooks/usePreferences';
import { AppBoundary } from './components/AppBoundary';
import { AppRoutes } from './app/AppRoutes';
import { queryClient } from './app/queryClient';
import './styles/fonts.css';
import './styles/index.css';

// The admin area is a separate app (see src/admin/AdminApp.tsx), downloaded only on /admin URLs.
const AdminApp = lazy(() => import('./admin/AdminApp'));
const { pathname } = window.location;
const isAdmin = pathname === '/admin' || pathname.startsWith('/admin/');

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <AppBoundary>
      <PreferencesProvider>
        {isAdmin ? (
          <Suspense fallback={null}>
            <AdminApp />
          </Suspense>
        ) : (
          <QueryClientProvider client={queryClient}>
            <BrowserRouter>
              <AppRoutes />
            </BrowserRouter>
          </QueryClientProvider>
        )}
      </PreferencesProvider>
    </AppBoundary>
  </StrictMode>,
);
