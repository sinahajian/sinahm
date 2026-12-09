import { GraduationCap, Award, Languages } from 'lucide-react';
import { spokenLanguageName } from '../../i18n/spokenLanguages';
import { useLocale } from '../../i18n/LocaleProvider';
import { useEducation, useCertifications, useSpokenLanguages } from '../../hooks/usePortfolio';
import { Section, QueryPanel, ExternalLink, Prose, ContentImage } from '../../components/ui';

export function LearningSection() {
  const { t, date, label, locale } = useLocale();
  const education = useEducation();
  const certifications = useCertifications();
  const languages = useSpokenLanguages();
  return (
    <Section id="learning" eyebrow={t('learningEyebrow')} title={t('learning')}>
      <div className="learning-grid">
        <article className="card learning-card">
          <h3 className="card-label">
            <GraduationCap size={21} />
            {t('education')}
          </h3>
          <QueryPanel
            query={education}
            empty={!education.data?.length}
            emptyText={t('educationEmpty')}
          >
            {education.data?.map((item) => (
              <div className="learning-item" key={item.id}>
                <ContentImage src={item.instituteLogoUrl} alt="" className="company-logo mb-3" />
                <p className="label">
                  {item.startDate} — {item.endDate || t('present')}
                </p>
                <h4>{item.degreeName}</h4>
                <p>{item.instituteName}</p>
                {item.fieldOfStudy && <p className="muted">{item.fieldOfStudy}</p>}
                <Prose>{item.description}</Prose>
                {item.grade && <span className="tag">{item.grade}</span>}
              </div>
            ))}
          </QueryPanel>
        </article>
        <article className="card learning-card">
          <h3 className="card-label">
            <Award size={21} />
            {t('certifications')}
          </h3>
          <QueryPanel
            query={certifications}
            empty={!certifications.data?.length}
            emptyText={t('certificationsEmpty')}
          >
            {certifications.data?.map((item) => (
              <div className="learning-item" key={item.id}>
                <h4>{item.name}</h4>
                <p>{item.institute}</p>
                {item.issueDate && (
                  <p className="label">
                    {date(item.issueDate)}
                    {item.expirationDate ? ` — ${date(item.expirationDate)}` : ''}
                  </p>
                )}
                {item.isExpired && <span className="tag">{t('expired')}</span>}
                <Prose>{item.description}</Prose>
                <ExternalLink href={item.credentialUrl} className="text-button">
                  {t('credential')}
                </ExternalLink>
              </div>
            ))}
          </QueryPanel>
        </article>
        <article className="card learning-card language-card">
          <h3 className="card-label">
            <Languages size={21} />
            {t('languages')}
          </h3>
          <QueryPanel
            query={languages}
            empty={!languages.data?.length}
            emptyText={t('languagesEmpty')}
          >
            {languages.data?.map((item) => (
              <div className="language-row" key={item.id}>
                <div>
                  <h4>{spokenLanguageName(item.name, locale)}</h4>
                  {item.certificate && <p className="muted text-sm">{item.certificate}</p>}
                </div>
                <span className="tag">{label(item.level)}</span>
              </div>
            ))}
          </QueryPanel>
        </article>
      </div>
    </Section>
  );
}
