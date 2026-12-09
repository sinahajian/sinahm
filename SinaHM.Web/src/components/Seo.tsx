import { useEffect } from 'react';
import { useLocation } from 'react-router';
import { useLocale } from '../i18n/LocaleProvider';
import { createMetadata, serializeStructuredData, type SeoOptions } from '../seo/metadata';

export function Seo(props: Omit<SeoOptions, 'locale' | 'pathname'>) {
  const { locale } = useLocale();
  const { pathname } = useLocation();
  const metadata = createMetadata({ ...props, locale, pathname });
  const serialized = JSON.stringify(metadata);

  useEffect(() => {
    const metadata = JSON.parse(serialized) as ReturnType<typeof createMetadata>;
    // Replace both build-time tags and the preceding route's tags, without duplicates.
    document.head.querySelectorAll('[data-seo]').forEach((element) => element.remove());
    document.title = metadata.title;
    const elements: HTMLElement[] = [];
    const append = (tag: string, attributes: Record<string, string>, text?: string) => {
      const element = document.createElement(tag);
      element.dataset.seo = '';
      Object.entries(attributes).forEach(([name, value]) => element.setAttribute(name, value));
      if (text) element.textContent = text;
      document.head.append(element);
      elements.push(element);
    };
    metadata.meta.forEach(({ name, property, content }) =>
      append('meta', name ? { name, content } : { property: property!, content }),
    );
    append('link', { rel: 'canonical', href: metadata.canonical });
    metadata.alternates.forEach(({ lang, href }) =>
      append('link', { rel: 'alternate', hreflang: lang, href }),
    );
    if (metadata.structuredData) {
      append(
        'script',
        { type: 'application/ld+json' },
        serializeStructuredData(metadata.structuredData),
      );
    }
    return () => elements.forEach((element) => element.remove());
    // The serialized value tracks content, rather than a new object reference on every render.
  }, [serialized]);
  return null;
}
