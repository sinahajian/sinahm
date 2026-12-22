import { lazy } from 'react';
import { Navigate, Route, Routes } from 'react-router';
import { LocaleProvider } from '../i18n/LocaleProvider';
import { isLocale } from '../i18n/messages';
import { readPreference } from '../utils/storage';
import SiteLayout from '../layouts/SiteLayout';
import { legalPaths } from '../legal/legal';

const Home = lazy(() => import('../pages/HomePage'));
const Projects = lazy(() => import('../pages/ProjectsPage'));
const Project = lazy(() => import('../pages/ProjectPage'));
const Books = lazy(() => import('../pages/FavoriteBooksPage'));
const Resume = lazy(() => import('../pages/ResumePage'));
const CustomSection = lazy(() => import('../pages/CustomSectionPage'));
const NotFound = lazy(() => import('../pages/NotFoundPage'));
const Legal = lazy(() => import('../pages/LegalPage'));
function DefaultLocale() {
  const saved = readPreference('locale');
  return <Navigate to={`/${isLocale(saved ?? undefined) ? saved : 'en'}`} replace />;
}

export function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<DefaultLocale />} />
      <Route
        path="/:lang"
        element={
          <LocaleProvider>
            <SiteLayout />
          </LocaleProvider>
        }
      >
        <Route index element={<Home />} />
        <Route path="books" element={<Books />} />
        <Route path="resume" element={<Resume />} />
        <Route path="projects" element={<Projects />} />
        <Route path="projects/:id" element={<Project />} />
        <Route path="sections/:slug" element={<CustomSection />} />
        <Route path={legalPaths.impressum} element={<Legal kind="impressum" />} />
        <Route path={legalPaths.privacy} element={<Legal kind="privacy" />} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}
