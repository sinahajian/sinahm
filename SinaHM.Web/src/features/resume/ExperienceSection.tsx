import { BriefcaseBusiness } from 'lucide-react';
import { useLocale } from '../../i18n/LocaleProvider';
import { useExperience } from '../../hooks/usePortfolio';
import { Section, QueryPanel, Tags, ExternalLink, Prose, ContentImage } from '../../components/ui';

export function ExperienceSection() {
  const { t, date } = useLocale();
  const query = useExperience();
  return (
    <Section id="experience" eyebrow={t('journey')} title={t('experienceTitle')}>
      <QueryPanel query={query} empty={!query.data?.length} emptyText={t('experienceEmpty')}>
        <div className="timeline">
          {query.data?.map((job) => (
            <article className="timeline-item" key={job.id}>
              <div className="timeline-date">
                <span>
                  {date(job.startDate)} — {job.endDate ? date(job.endDate) : t('present')}
                </span>
                {job.location && <small>{job.location}</small>}
              </div>
              <div className="timeline-marker">
                <BriefcaseBusiness size={17} />
              </div>
              <div className="timeline-content">
                <div className="timeline-heading">
                  <ContentImage src={job.companyLogoUrl} alt="" className="company-logo" />
                  <div>
                    <h3>{job.jobTitle}</h3>
                    {job.companyWebsite ? (
                      <ExternalLink href={job.companyWebsite} className="company-name">
                        {job.companyName}
                      </ExternalLink>
                    ) : (
                      <p className="company-name">{job.companyName}</p>
                    )}
                  </div>
                </div>
                <Prose>{job.description}</Prose>
                {!!job.responsibilities.length && (
                  <ul className="responsibilities" aria-label={t('responsibilities')}>
                    {job.responsibilities.map((text, i) => (
                      <li key={i}>{text}</li>
                    ))}
                  </ul>
                )}
                {!!job.achievements.length && (
                  <div className="achievements">
                    <h4>{t('achievements')}</h4>
                    <ul>
                      {job.achievements.map((text, i) => (
                        <li key={i}>{text}</li>
                      ))}
                    </ul>
                  </div>
                )}
                <Tags values={job.skills.map((skill) => skill.name)} />
              </div>
            </article>
          ))}
        </div>
      </QueryPanel>
    </Section>
  );
}
