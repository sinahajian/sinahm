import { BookOpen, FileText } from 'lucide-react';
import { useLocale } from '../../i18n/LocaleProvider';
import { useResearch } from '../../hooks/usePortfolio';
import { Section, QueryPanel, Tags, ExternalLink, Prose } from '../../components/ui';

export function ResearchSection() {
  const { t, date, label } = useLocale();
  const query = useResearch();
  return (
    <Section
      id="research"
      eyebrow={t('exploration')}
      title={t('researchTitle')}
      description={t('researchIntro')}
    >
      <QueryPanel query={query} empty={!query.data?.length} emptyText={t('researchEmpty')}>
        <div className="research-grid">
          {query.data?.map((item) => (
            <article className="card research-card" key={item.id}>
              <div className="flex items-center justify-between gap-4 mb-7">
                <span className="small-icon purple">
                  <BookOpen size={22} />
                </span>
                <span className="tag">{label(item.status)}</span>
              </div>
              <h3>{item.title}</h3>
              <div className="research-meta">
                {item.authors.join(', ')}
                {item.publicationDate && <span> · {date(item.publicationDate)}</span>}
              </div>
              <Prose>{item.abstract}</Prose>
              {(item.publisher || item.conferenceName) && (
                <p className="research-venue">
                  {[item.publisher, item.conferenceName].filter(Boolean).join(' · ')}
                </p>
              )}
              <Tags values={item.keywords} />
              <div className="research-links">
                <ExternalLink
                  className="text-button"
                  href={
                    item.publicationUrl ||
                    (item.doi ? `https://doi.org/${encodeURI(item.doi)}` : null)
                  }
                >
                  <FileText size={16} />
                  {t('readPublication')}
                </ExternalLink>
                <ExternalLink className="text-button" href={item.gitHubUrl}>
                  {t('repository')}
                </ExternalLink>
              </div>
            </article>
          ))}
        </div>
      </QueryPanel>
    </Section>
  );
}
