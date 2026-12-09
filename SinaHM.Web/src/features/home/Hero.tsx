import { Link } from 'react-router';
import { ArrowRight, Download, MapPin } from 'lucide-react';
import { useLocale } from '../../i18n/LocaleProvider';
import { useContacts, useProfile } from '../../hooks/usePortfolio';
import { ContactIcon } from '../../components/ContactIcon';
import { ContentImage, ErrorState, ExternalLink, Skeleton } from '../../components/ui';
import { DownloadCvLink } from '../../components/DownloadCvLink';
import { contactUrl } from '../../utils/contacts';
import { personName } from '../../seo/content';
import { Metrics } from './Metrics';

/** First screen: who I am, what I do, and the two things a visitor wants – the résumé and a way to reach me. */
export function Hero() {
  const { locale, t, label } = useLocale();
  const query = useProfile();
  const contacts = useContacts();
  const profile = query.data;
  const name = personName(locale, profile);
  const links = (contacts.data ?? [])
    .map((contact) => ({ contact, href: contactUrl(contact) }))
    .filter((item) => item.href);

  return (
    <>
      <section className="hero" aria-labelledby="hero-title">
        <div className="hero-copy">
          {profile?.isAvailable && (
            <p className="availability">
              <span aria-hidden="true" />
              {t('available')}
            </p>
          )}
          <h1 id="hero-title">{name}</h1>
          {query.isPending ? (
            <Skeleton className="h-6 w-3/5 mt-4" />
          ) : (
            profile?.title && <p className="hero-role">{profile.title}</p>
          )}
          {profile?.location && (
            <p className="hero-location">
              <MapPin size={15} aria-hidden="true" />
              {profile.location}
            </p>
          )}
          {profile?.description && <p className="hero-intro">{profile.description}</p>}

          <div className="hero-actions">
            <Link to={`/${locale}/resume`} className="button button-primary">
              {t('viewResume')}
              <ArrowRight size={17} className="flip-rtl" aria-hidden="true" />
            </Link>
            <DownloadCvLink className="button button-secondary">
              <Download size={17} aria-hidden="true" />
              {t('downloadCv')}
            </DownloadCvLink>
          </div>

          {!!links.length && (
            <ul className="hero-links" aria-label={t('contact')}>
              {links.map(({ contact, href }) => (
                <li key={contact.id}>
                  <ExternalLink href={href} className="icon-button">
                    <ContactIcon type={contact.type} size={18} aria-hidden="true" />
                    <span className="sr-only">{label(contact.type)}</span>
                  </ExternalLink>
                </li>
              ))}
            </ul>
          )}

          {query.isError && (
            <ErrorState text={t('profileError')} retry={() => void query.refetch()} />
          )}
        </div>

        <ContentImage
          src={profile?.photoUrl}
          alt={name}
          eager
          className="hero-portrait"
          fallback={
            <div className="hero-portrait hero-monogram" aria-hidden="true">
              {initials(name)}
            </div>
          }
        />
      </section>
      <Metrics />
    </>
  );
}

function initials(name: string) {
  return name
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]!.toUpperCase())
    .join('');
}
