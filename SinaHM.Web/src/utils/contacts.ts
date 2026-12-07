import type { Contact } from '../types/contracts';
import { safeUrl } from './urls';

export function contactUrl(contact: Contact): string | undefined {
  if (contact.url) return safeUrl(contact.url, 'contact');
  const value = contact.value.trim();
  if (contact.type === 'Email' && /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value))
    return `mailto:${encodeURIComponent(value).replace('%40', '@')}`;
  if (contact.type === 'Phone' && /^[+\d\s().-]+$/.test(value))
    return `tel:${value.replace(/[^+\d]/g, '')}`;
  if (/^https?:\/\//i.test(value)) return safeUrl(value);
  return undefined;
}
