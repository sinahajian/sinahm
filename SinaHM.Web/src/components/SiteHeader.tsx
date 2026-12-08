import { useEffect, useRef, useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router';
import { Download, Moon, Sun, Menu, X, ChevronDown } from 'lucide-react';
import brandMark from '../assets/brand-mark.svg';
import { useLocale } from '../i18n/LocaleProvider';
import { localeNames, type Locale } from '../i18n/messages';
import { usePreferences } from '../hooks/usePreferences';
import { useProfile } from '../hooks/usePortfolio';
import { ExternalLink } from './ExternalLink';

const navigation = [
  'home',
  'about',
  'projects',
  'resume',
  'books',
  'skills',
  'experience',
  'research',
  'contact',
] as const;

type NavigationSection = (typeof navigation)[number];

function navigationUrl(section: NavigationSection, locale: Locale): string {
  if (section === 'home') return `/${locale}`;
  if (section === 'projects' || section === 'resume' || section === 'books')
    return `/${locale}/${section}`;
  return `/${locale}#${section}`;
}

export function SiteHeader() {
  const { locale, t } = useLocale();
  const { theme, toggleTheme } = usePreferences();
  const profile = useProfile();
  const [menuOpen, setMenuOpen] = useState(false);
  const location = useLocation();
  const navigate = useNavigate();
  const menuButton = useRef<HTMLButtonElement>(null);
  useEffect(() => {
    setMenuOpen(false);
  }, [location]);
  useEffect(() => {
    function escape(event: KeyboardEvent) {
      if (event.key === 'Escape' && menuOpen) {
        setMenuOpen(false);
        menuButton.current?.focus();
      }
    }
    document.addEventListener('keydown', escape);
    return () => document.removeEventListener('keydown', escape);
  }, [menuOpen]);
  function isActive(section: NavigationSection): boolean {
    if (section === 'home') return location.pathname === `/${locale}` && !location.hash;
    if (section === 'projects' || section === 'resume' || section === 'books')
      return location.pathname.startsWith(`/${locale}/${section}`);
    return location.pathname === `/${locale}` && location.hash === `#${section}`;
  }

  return (
    <header className="site-header">
      <div className="header-inner">
        <Link to={`/${locale}`} className="brand" aria-label={`Sina Hajianmanesh — ${t('home')}`}>
          <span className="brand-symbol" aria-hidden="true">
            <img src={brandMark} alt="" width={30} height={30} />
          </span>
          <span dir="ltr">
            SINA<span className="text-accent">.</span>HM
          </span>
        </Link>
        <nav className="desktop-nav" aria-label={t('menu')}>
          {navigation.map((key) => (
            <Link
              key={key}
              className={isActive(key) ? 'active' : ''}
              aria-current={isActive(key) ? 'page' : undefined}
              to={navigationUrl(key, locale)}
            >
              {t(key)}
            </Link>
          ))}
        </nav>
        <div className="header-actions">
          <div className="language-select">
            <select
              aria-label={t('language')}
              value={locale}
              onChange={(event) =>
                navigate(
                  `${location.pathname.replace(`/${locale}`, `/${event.target.value}`)}${location.search}${location.hash}`,
                )
              }
            >
              {(Object.keys(localeNames) as Locale[]).map((lang) => (
                <option value={lang} key={lang}>
                  {lang === 'fa' ? 'فا' : lang.toUpperCase()}
                </option>
              ))}
            </select>
            <ChevronDown size={12} aria-hidden="true" />
          </div>
          <button
            className="icon-button"
            onClick={toggleTheme}
            title={theme === 'dark' ? t('lightMode') : t('darkMode')}
            aria-label={t('theme')}
          >
            {theme === 'dark' ? <Sun size={18} /> : <Moon size={18} />}
          </button>
          <ExternalLink
            href={profile.data?.resumeUrl}
            className="button button-small header-cv"
            download
          >
            <Download size={15} aria-hidden="true" />
            {t('downloadCv')}
          </ExternalLink>
          <button
            ref={menuButton}
            className="icon-button menu-button"
            aria-label={menuOpen ? t('close') : t('menu')}
            aria-expanded={menuOpen}
            aria-controls="mobile-nav"
            onClick={() => setMenuOpen(!menuOpen)}
          >
            {menuOpen ? <X size={21} /> : <Menu size={21} />}
          </button>
        </div>
      </div>
      {menuOpen && (
        <nav id="mobile-nav" className="mobile-nav" aria-label={t('menu')}>
          {navigation.map((key) => (
            <Link key={key} to={navigationUrl(key, locale)}>
              {t(key)}
            </Link>
          ))}
          <ExternalLink href={profile.data?.resumeUrl} download>
            <Download size={16} aria-hidden="true" />
            {t('downloadCv')}
          </ExternalLink>
        </nav>
      )}
    </header>
  );
}
