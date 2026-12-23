import { UsersPage, NewUserPage, PasswordPage } from './pages/AccountPages';
import { ContentListPage, ContentEditPage } from './pages/ContentPages';
import { contentSections } from './pages/contentSchema';
import type { RouteObject } from 'react-router';
import LoginPage from './auth/LoginPage';
import LogoutPage from './auth/LogoutPage';
import { RequireAuth } from './auth/RequireAuth';
import AdminLayout from './layout/AdminLayout';
import AppEditPage from './pages/apps/AppEditPage';
import AppsPage from './pages/apps/AppsPage';
import ContactEditPage from './pages/contacts/ContactEditPage';
import ContactsPage from './pages/contacts/ContactsPage';
import { AdminNotFoundPage, AdminRouteError } from './pages/ErrorPages';
import OverviewPage from './pages/OverviewPage';

/** Every admin URL. Pages below /admin need a session (RequireAuth) and share the sidebar layout. */
export const adminRoutes: RouteObject[] = [
  { path: '/admin/login', element: <LoginPage />, errorElement: <AdminRouteError /> },
  { path: '/admin/logout', element: <LogoutPage /> },
  {
    path: '/admin',
    element: <RequireAuth />,
    errorElement: <AdminRouteError />,
    children: [
      {
        element: <AdminLayout />,
        children: [
          { index: true, element: <OverviewPage /> },
          ...contentSections.flatMap((section) => [
            { path: section.path, element: <ContentListPage section={section} /> },
            { path: `${section.path}/new`, element: <ContentEditPage section={section} /> },
            { path: `${section.path}/:id`, element: <ContentEditPage section={section} /> },
          ]),
          { path: 'contacts', element: <ContactsPage /> },
          { path: 'contacts/new', element: <ContactEditPage /> },
          { path: 'contacts/:id', element: <ContactEditPage /> },
          { path: 'apps', element: <AppsPage /> },
          { path: 'apps/new', element: <AppEditPage /> },
          { path: 'apps/:id', element: <AppEditPage /> },
          { path: 'users', element: <UsersPage /> },
          { path: 'users/new', element: <NewUserPage /> },
          { path: 'password', element: <PasswordPage /> },
          { path: '*', element: <AdminNotFoundPage /> },
        ],
      },
    ],
  },
];
