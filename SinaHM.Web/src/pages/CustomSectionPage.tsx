import { Link, useParams } from 'react-router';
import { useCustomSection } from '../hooks/usePortfolio';
import { useLocale } from '../i18n/LocaleProvider';
import { QueryPanel, ContentImage, ExternalLink, Prose } from '../components/ui';
import { Seo } from '../components/Seo';
import NotFoundPage from './NotFoundPage';

export default function CustomSectionPage() {
  const { slug = '' } = useParams();
  const query = useCustomSection(slug);
  const { locale, t } = useLocale();
  if (!query.isPending && !query.isError && !query.data) return <NotFoundPage />;
  const section = query.data;
  return (
    <div className="detail-page">
      <Seo
        title={section?.name || t('more')}
        description={section?.shortDescription}
        image={section?.coverImageUrl}
      />
      <Link className="breadcrumb" to={`/${locale}`}>
        {t('backHome')}
      </Link>
      <QueryPanel query={query}>
        {section && (
          <>
            <header className="detail-header">
              <h1>{section.name}</h1>
              <p>{section.shortDescription}</p>
              <ExternalLink href={section.externalUrl} className="button button-secondary">
                {t('website')}
              </ExternalLink>
            </header>
            <ContentImage
              src={section.coverImageUrl}
              alt={section.name}
              className="detail-cover"
              eager
            />
            <div className="section-prose">
              <Prose>{section.description}</Prose>
            </div>
            <div className="custom-grid">
              {section.items.map((item) => (
                <article className="card custom-card" key={item.id}>
                  <ContentImage src={item.imageUrl} alt={item.title} className="custom-cover" />
                  <div>
                    <h2>{item.title}</h2>
                    <Prose>{item.description}</Prose>
                    <ExternalLink href={item.link} className="text-button">
                      {t('website')}
                    </ExternalLink>
                  </div>
                </article>
              ))}
            </div>
            {!!section.images.length && (
              <div className="screenshots detail-section">
                {section.images.map((src, index) => (
                  <ContentImage
                    key={`${src}-${index}`}
                    src={src}
                    alt={`${section.name} ${index + 1}`}
                  />
                ))}
              </div>
            )}
          </>
        )}
      </QueryPanel>
    </div>
  );
}
