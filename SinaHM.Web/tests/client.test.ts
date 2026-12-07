import { beforeEach, afterEach, describe, expect, it, vi } from 'vitest';
import { ApiError, get, getOptional } from '../src/services/client';
import { portfolio } from '../src/services/portfolio';
import { safeUrl } from '../src/utils/urls';
import { contactUrl } from '../src/utils/contacts';

beforeEach(() => vi.stubGlobal('window', { location: { origin: 'https://portfolio.example' } }));
afterEach(() => vi.unstubAllGlobals());

describe('public API client', () => {
  it('sends the content language and cancellation signal without credentials', async () => {
    const fetch = vi
      .fn()
      .mockResolvedValue(
        new Response(JSON.stringify([]), { headers: { 'Content-Type': 'application/json' } }),
      );
    vi.stubGlobal('fetch', fetch);
    const controller = new AbortController();
    await get('/projects/', controller.signal, 'fa');
    expect(fetch.mock.calls[0]?.[0].href).toBe('https://portfolio.example/api/projects/?lang=fa');
    expect(fetch.mock.calls[0]?.[1].credentials).toBe('omit');
    controller.abort();
    expect(fetch.mock.calls[0]?.[1].signal.aborted).toBe(true);
  });
  it('distinguishes missing content from an unavailable server', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, { status: 404 })));
    await expect(getOptional('/profile/')).resolves.toBeNull();
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, { status: 500 })));
    await expect(getOptional('/profile/')).rejects.toBeInstanceOf(ApiError);
  });
  it('rejects HTML returned by a misconfigured SPA fallback', async () => {
    vi.stubGlobal(
      'fetch',
      vi
        .fn()
        .mockResolvedValue(
          new Response('<html></html>', { headers: { 'Content-Type': 'text/html' } }),
        ),
    );
    await expect(get('/projects/')).rejects.toMatchObject({ status: 502 });
  });
  it('keeps content-language caches and project IDs separate', () => {
    expect(portfolio.project(1, 'en').queryKey).not.toEqual(portfolio.project(1, 'fa').queryKey);
    expect(portfolio.project(1, 'en').queryKey).not.toEqual(portfolio.project(2, 'en').queryKey);
  });
});

describe('links from portfolio content', () => {
  it('rejects executable URLs and resolves relative assets', () => {
    expect(safeUrl('javascript:alert(1)')).toBeUndefined();
    expect(safeUrl('data:text/html,test')).toBeUndefined();
    expect(safeUrl('/images/profile.webp')).toBe('https://portfolio.example/images/profile.webp');
    expect(safeUrl('mailto:hello@example.com')).toBeUndefined();
  });
  it('creates email and phone links without inventing social URLs', () => {
    expect(contactUrl({ id: 1, type: 'Email', value: 'hello@example.com', url: null })).toBe(
      'mailto:hello@example.com',
    );
    expect(contactUrl({ id: 1, type: 'Phone', value: '+49 (123) 456', url: null })).toBe(
      'tel:+49123456',
    );
    expect(
      contactUrl({ id: 1, type: 'GitHub', value: 'unknown-username', url: null }),
    ).toBeUndefined();
  });
});
