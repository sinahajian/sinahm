import type { Locale } from './types';

// Recognize the historical seed spellings without rewriting stored or owner-edited names.
const languageCodes: Record<string, string> = {
  'فارسی / persian': 'fa',
  persian: 'fa',
  farsi: 'fa',
  فارسی: 'fa',
  persisch: 'fa',
  deutsch: 'de',
  german: 'de',
  آلمانی: 'de',
  english: 'en',
  englisch: 'en',
  انگلیسی: 'en',
};

export function spokenLanguageName(name: string, locale: Locale): string {
  const key = name.trim().toLowerCase();
  const code = Object.hasOwn(languageCodes, key) ? languageCodes[key] : undefined;
  return code ? new Intl.DisplayNames([locale], { type: 'language' }).of(code) || name : name;
}
