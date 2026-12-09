import { describe, expect, it } from 'vitest';
import { spokenLanguageName } from '../src/i18n/spokenLanguages';
import { resumeContent } from '../src/seo/render';
import { personSchema } from '../src/seo/metadata';
import { identity } from '../src/seo/content';

describe('spoken-language localization', () => {
  it.each([
    ['en', 'Persian', 'German', 'English'],
    ['de', 'Persisch', 'Deutsch', 'Englisch'],
    ['fa', 'فارسی', 'آلمانی', 'انگلیسی'],
  ] as const)('localizes historical seed names in %s', (locale, persian, german, english) => {
    expect(spokenLanguageName('فارسی / Persian', locale)).toBe(persian);
    expect(spokenLanguageName('Deutsch', locale)).toBe(german);
    expect(spokenLanguageName('English', locale)).toBe(english);
    expect(spokenLanguageName('Owner-customized language', locale)).toBe(
      'Owner-customized language',
    );
  });

  it.each(['constructor', '__proto__', 'toString'])('preserves the custom name %s', (name) => {
    expect(spokenLanguageName(name, 'en')).toBe(name);
  });

  it('uses localized names and CEFR levels in pre-rendered HTML', () => {
    const html = resumeContent('de', {
      languages: [{ id: 1, name: 'English', level: 'B2', certificate: null }],
    });
    expect(html).toContain('Englisch');
    expect(html).toContain('B2');
    expect(html).not.toContain('Excellent');
  });

  it('uses published contacts over fallbacks, including an explicitly empty list', () => {
    expect(personSchema('en', identity.website).email).toBe(identity.email);
    const schema = personSchema('en', identity.website, null, {
      contacts: [
        { id: 1, type: 'GitHub', value: 'owner-edit', url: 'https://github.com/owner-edit' },
      ],
    });
    expect(schema.sameAs).toEqual(['https://github.com/owner-edit']);
    expect(schema.email).toBeUndefined();
    const empty = personSchema('en', identity.website, null, { contacts: [] });
    expect(empty.sameAs).toBeUndefined();
    expect(empty.email).toBeUndefined();
  });
});
