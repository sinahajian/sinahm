import { personName } from '../seo/content';
import { Link } from 'react-router';
import { Leaf } from 'lucide-react';
import { useLocale } from '../i18n/LocaleProvider';
import { usePreferences } from '../hooks/usePreferences';
import { useSections } from '../hooks/usePortfolio';
import { legalPaths } from '../legal/legal';

export function SiteFooter() {
  const { locale, t } = useLocale();
  const { lightweight, toggleLightweight } = usePreferences();
  const sections = useSections();
  return (
    <footer className="site-footer container">
      <div className="footer-top">
        <Link to={`/${locale}`} className="brand" dir="ltr">
          SINA<span className="text-accent">.</span>HM
        </Link>
        <p>{t('footer')}</p>
        <button
          className={`mode-toggle ${lightweight ? 'enabled' : ''}`}
          onClick={toggleLightweight}
          aria-pressed={lightweight}
          title={t('lightweightHint')}
        >
          <Leaf size={16} />
          {t('lightweight')}
          <span className="switch-track" aria-hidden="true">
            <span />
          </span>
        </button>
      </div>
      <div className="footer-bottom">
        <span>
          © {new Date().getFullYear()} {personName(locale)}
        </span>
        <div className="footer-links">
          {sections.data
            ?.filter((section) => section.showInDock)
            .map((section) => (
              <Link key={section.id} to={`/${locale}/sections/${encodeURIComponent(section.slug)}`}>
                {section.name}
              </Link>
            ))}
          <Link to={`/${locale}#contact`}>{t('contact')}</Link>
          <Link to={`/${locale}/${legalPaths.impressum}`}>{t('legalNotice')}</Link>
          <Link to={`/${locale}/${legalPaths.privacy}`}>{t('privacy')}</Link>
          <a href="#main">{t('top')}</a>
        </div>
      </div>
    </footer>
  );
}
