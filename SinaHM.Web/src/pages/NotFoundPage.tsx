import { Link } from 'react-router';
import { useLocale } from '../i18n/LocaleProvider';
import { Seo } from '../components/Seo';

export default function NotFoundPage() {
  const { locale, t } = useLocale();
  return (
    <div className="not-found">
      <Seo title={t('notFound')} noindex />
      <span className="not-found-code">404</span>
      <h1>{t('notFound')}</h1>
      <p>{t('notFoundText')}</p>
      <Link className="button button-primary" to={`/${locale}`}>
        {t('backHome')}
      </Link>
    </div>
  );
}
