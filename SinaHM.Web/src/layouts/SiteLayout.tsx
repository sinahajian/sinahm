import { Suspense } from 'react';
import { Outlet } from 'react-router';
import { useLocale } from '../i18n/LocaleProvider';
import { LoadingCards } from '../components/QueryState';
import { SiteHeader } from '../components/SiteHeader';
import { SiteFooter } from '../components/SiteFooter';
import { RouteEffects } from '../components/RouteEffects';
import { PrivacyNotice } from '../components/PrivacyNotice';

export default function SiteLayout() {
  const { t } = useLocale();
  return (
    <>
      <a className="skip-link" href="#main">
        {t('skip')}
      </a>
      <SiteHeader />
      <main id="main" className="container" tabIndex={-1}>
        <Suspense
          fallback={
            <div className="route-loading">
              <LoadingCards />
            </div>
          }
        >
          <Outlet />
        </Suspense>
      </main>
      <SiteFooter />
      <RouteEffects />
      <PrivacyNotice />
    </>
  );
}
