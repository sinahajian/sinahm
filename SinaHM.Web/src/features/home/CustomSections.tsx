import { Link } from 'react-router';
import { Layers3 } from 'lucide-react';
import { useLocale } from '../../i18n/LocaleProvider';
import { useSections } from '../../hooks/usePortfolio';
import { ContentImage, QueryPanel, Section } from '../../components/ui';

export function CustomSections() {
  const { locale, t } = useLocale();
  const query = useSections();
  if (!query.isPending && !query.isError && !query.data?.length) return null;
  return (
    <Section id="custom-sections" eyebrow={t('more')} title={t('customSections')}>
      <QueryPanel query={query}>
        <div className="custom-grid">
          {query.data?.map((section) => (
            <Link
              className="card custom-card"
              key={section.id}
              to={`/${locale}/sections/${encodeURIComponent(section.slug)}`}
            >
              <ContentImage src={section.coverImageUrl} alt="" className="custom-cover" />
              <div>
                <ContentImage
                  src={section.iconUrl}
                  alt=""
                  className="skill-icon mb-5"
                  fallback={
                    <span className="small-icon mb-5">
                      <Layers3 size={22} />
                    </span>
                  }
                />
                <h3>{section.name}</h3>
                <p>{section.shortDescription}</p>
                <span className="text-button">{t('viewSection')}</span>
              </div>
            </Link>
          ))}
        </div>
      </QueryPanel>
    </Section>
  );
}
