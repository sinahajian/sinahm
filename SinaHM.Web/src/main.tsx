import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { QueryClientProvider } from '@tanstack/react-query';
import { BrowserRouter } from 'react-router';
import { PreferencesProvider } from './hooks/usePreferences';
import { AppBoundary } from './components/AppBoundary';
import { AppRoutes } from './app/AppRoutes';
import { queryClient } from './app/queryClient';
import './styles/fonts.css';
import './styles/index.css';

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <AppBoundary>
      <QueryClientProvider client={queryClient}>
        <PreferencesProvider>
          <BrowserRouter>
            <AppRoutes />
          </BrowserRouter>
        </PreferencesProvider>
      </QueryClientProvider>
    </AppBoundary>
  </StrictMode>,
);
