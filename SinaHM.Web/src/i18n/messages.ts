import { en } from './en';
import { de } from './de';
import { fa } from './fa';
import type { Locale } from './types';
export type { MessageKey, Locale } from './types';

export const messages = { en, de, fa };
export const localeNames: Record<Locale, string> = { en: 'English', de: 'Deutsch', fa: 'فارسی' };
export const isLocale = (value: string | undefined): value is Locale =>
  value === 'en' || value === 'de' || value === 'fa';
