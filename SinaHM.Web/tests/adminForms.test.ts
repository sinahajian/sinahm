import { describe, expect, it } from 'vitest';
import {
  fieldId,
  fieldLabel,
  normalizeFieldErrors,
  withoutField,
} from '../src/admin/forms/fieldErrors';
import { returnPath } from '../src/admin/auth/RequireAuth';

describe('admin validation errors', () => {
  it('maps the API field names onto form field names', () => {
    expect(
      normalizeFieldErrors({
        Value: ['Required.'],
        'Translations[0].LangCode': ['Unknown language.'],
        '$.displayOrder': ['Not a number.'],
        Translations: ['A default-language translation is required.'],
      }),
    ).toEqual({
      value: ['Required.'],
      'translations[0].langCode': ['Unknown language.'],
      displayOrder: ['Not a number.'],
      translations: ['A default-language translation is required.'],
    });
  });

  it('gives fields stable ids and readable names', () => {
    expect(fieldId('translations[0].langCode')).toBe('field-translations-0-langCode');
    expect(fieldLabel('translations[0].langCode')).toBe('Translations 1 › Lang code');
    expect(fieldLabel('displayOrder')).toBe('Display order');
  });

  it('clears the errors of an edited field and of the fields inside it', () => {
    const errors = { translations: ['x'], 'translations[0].name': ['y'], value: ['z'] };
    expect(withoutField(errors, 'translations')).toEqual({ value: ['z'] });
    expect(withoutField(errors, 'other')).toBe(errors);
  });
});

describe('sign-in return path', () => {
  it('returns only to admin pages', () => {
    expect(returnPath({ from: '/admin/contacts/3' })).toBe('/admin/contacts/3');
    expect(returnPath({ from: 'https://evil.example/admin' })).toBe('/admin');
    expect(returnPath({ from: '//evil.example' })).toBe('/admin');
    expect(returnPath({ from: '/admin/login' })).toBe('/admin');
    expect(returnPath({ from: '/administrator' })).toBe('/admin');
    expect(returnPath(null)).toBe('/admin');
  });
});
