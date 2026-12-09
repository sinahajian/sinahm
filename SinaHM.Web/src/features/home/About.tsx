import { personName } from '../../seo/content';
import { Download, Code2 } from 'lucide-react';
import { useLocale } from '../../i18n/LocaleProvider';
import { useProfile } from '../../hooks/usePortfolio';
import { ContentImage, ExternalLink, Skeleton, Section, Prose, Tags } from '../../components/ui';

export function About() {
  const { t, locale } = useLocale();
  const profile = useProfile();
  return (
    <Section id="about" eyebrow={t('aboutEyebrow')} title={t('aboutTitle')}>
      <div className="about-grid">
        <article className="card about-card">
          <div className="about-identity">
            <span className="small-icon">
              <Code2 size={22} />
            </span>
            <h3>{personName(locale, profile.data)}</h3>
          </div>
          {profile.isPending ? (
            <Skeleton className="h-24" />
          ) : (
            <Prose>{profile.data?.aboutMe || t('aboutEmpty')}</Prose>
          )}
          {!!profile.data?.hobbies.length && (
            <div className="hobbies">
              <p className="label">{t('hobbies')}</p>
              <Tags values={profile.data.hobbies} />
            </div>
          )}
          <ExternalLink href={profile.data?.resumeUrl} className="text-button cv-link" download>
            <Download size={16} />
            {t('downloadCv')}
          </ExternalLink>
        </article>
        <article className="card focus-card">
          <ContentImage
            src={profile.data?.photoUrl}
            alt={personName(locale, profile.data)}
            className="profile-portrait"
            fallback={
              <div className="focus-mark" dir="ltr" aria-hidden="true">
                .NET<span>+</span>
              </div>
            }
          />
          <div>
            <h3>{t('focus')}</h3>
            <p>{t('focusText')}</p>
          </div>
        </article>
      </div>
    </Section>
  );
}
