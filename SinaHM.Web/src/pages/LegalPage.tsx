import { useLocale } from '../i18n/LocaleProvider';
import { Seo } from '../components/Seo';
import { legalDocument, type LegalPageKind } from '../legal/legal';

/** Impressum or Datenschutzerklärung. The same text is in the build-time HTML (seo/render.ts). */
export default function LegalPage({ kind }: { kind: LegalPageKind }) {
  const { locale } = useLocale();
  const document = legalDocument(kind, locale);
  return (
    <article className="legal-page">
      {/* noindex: keeps the postal address out of search results. */}
      <Seo title={document.title} noindex />
      <header className="page-header">
        <h1>{document.title}</h1>
        {document.note && <p>{document.note}</p>}
      </header>
      {document.sections.map((section) => (
        <section key={section.heading}>
          <h2>{section.heading}</h2>
          {section.lines && (
            <address lang={locale === 'fa' ? 'en' : undefined}>
              {section.lines.map((line, index) => (
                <span key={index}>{line}</span>
              ))}
            </address>
          )}
          {section.paragraphs?.map((text) => (
            <p key={text}>{text}</p>
          ))}
          {section.items && (
            <ul>
              {section.items.map((item) => (
                <li key={item}>{item}</li>
              ))}
            </ul>
          )}
        </section>
      ))}
      <p className="legal-updated">{document.updated}</p>
    </article>
  );
}
