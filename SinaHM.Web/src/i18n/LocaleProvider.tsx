import { createContext, useContext, useEffect, type ReactNode } from 'react';
import { useParams, Navigate } from 'react-router';
import { useQuery } from '@tanstack/react-query';
import { messages, isLocale, type Locale, type MessageKey } from './messages';
import { portfolio } from '../services/portfolio';
import { savePreference } from '../utils/storage';

type LocaleContextValue = {
  locale: Locale;
  contentLanguage: string;
  contentReady: boolean;
  t: (key: MessageKey) => string;
  label: (value: string) => string;
  date: (value: string) => string;
};
const LocaleContext = createContext<LocaleContextValue | null>(null);

export function LocaleProvider({ children }: { children: ReactNode }) {
  const { lang } = useParams();
  const locale = isLocale(lang) ? lang : 'en';
  const supported = useQuery(portfolio.supportedLanguages());
  const available = supported.data;
  const selected = available?.find((item) => item.code.toLowerCase() === locale);
  // Only request enabled content languages. Static UI translations remain independently available.
  const contentLanguage = selected?.code ?? available?.find((item) => item.isDefault)?.code ?? '';
  useEffect(() => {
    document.documentElement.lang = locale;
    document.documentElement.dir = locale === 'fa' ? 'rtl' : 'ltr';
    savePreference('locale', locale);
  }, [locale]);
  if (!isLocale(lang)) return <Navigate to="/en" replace />;
  return (
    <LocaleContext.Provider
      value={{
        locale,
        contentLanguage,
        contentReady: !supported.isPending,
        t: (key) => messages[locale][key],
        label: (value) =>
          value in messages[locale] ? messages[locale][value as MessageKey] : value,
        date: (value) => {
          const date = new Date(`${value.slice(0, 10)}T12:00:00Z`);
          return Number.isNaN(date.getTime())
            ? value
            : new Intl.DateTimeFormat(locale, {
                month: 'short',
                year: 'numeric',
                timeZone: 'UTC',
                calendar: 'gregory',
              }).format(date);
        },
      }}
    >
      {children}
    </LocaleContext.Provider>
  );
}

export function useLocale() {
  const context = useContext(LocaleContext);
  if (!context) throw new Error('LocaleProvider is required');
  return context;
}
