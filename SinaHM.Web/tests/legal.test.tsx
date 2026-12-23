// @vitest-environment jsdom
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { cleanup, render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { AppRoutes } from '../src/app/AppRoutes';
import { PreferencesProvider } from '../src/hooks/usePreferences';
import { legalContent, renderPage } from '../src/seo/render';
import { legalDetails, legalDocument } from '../src/legal/legal';

beforeEach(() => {
  localStorage.clear();
  vi.stubGlobal(
    'matchMedia',
    vi.fn(() => ({ matches: true, addEventListener: vi.fn(), removeEventListener: vi.fn() })),
  );
  window.scrollTo = vi.fn();
  // The legal pages need no API content; every request just finds nothing.
  vi.stubGlobal(
    'fetch',
    vi.fn(async () => new Response(null, { status: 404 })),
  );
});
afterEach(() => {
  cleanup();
  vi.unstubAllGlobals();
});

function openPage(path: string) {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });
  return render(
    <QueryClientProvider client={queryClient}>
      <PreferencesProvider>
        <MemoryRouter initialEntries={[path]}>
          <AppRoutes />
        </MemoryRouter>
      </PreferencesProvider>
    </QueryClientProvider>,
  );
}

describe('Impressum, Datenschutzerklärung and privacy notice', () => {
  it('shows the German Impressum with name, e-mail and the required headings', async () => {
    openPage('/de/impressum');
    expect(await screen.findByRole('heading', { name: 'Impressum', level: 1 })).toBeTruthy();
    expect(screen.getByRole('heading', { name: 'Angaben gemäß § 5 DDG' })).toBeTruthy();
    expect(screen.getAllByText(legalDetails.name).length).toBeGreaterThan(0);
    expect(screen.getByText(`E-Mail: ${legalDetails.email}`)).toBeTruthy();
  });

  it('shows the privacy policy in English, marked as a translation, and links both from the footer', async () => {
    openPage('/en/datenschutz');
    expect(await screen.findByRole('heading', { name: 'Privacy policy', level: 1 })).toBeTruthy();
    expect(screen.getByText(/German version is legally binding/)).toBeTruthy();
    const footer = screen.getByRole('contentinfo');
    expect(within(footer).getByRole('link', { name: 'Legal notice' }).getAttribute('href')).toBe(
      '/en/impressum',
    );
    expect(within(footer).getByRole('link', { name: 'Privacy policy' }).getAttribute('href')).toBe(
      '/en/datenschutz',
    );
  });

  it('shows the Persian privacy policy in the page and build-time HTML', async () => {
    openPage('/fa/datenschutz');
    expect(
      await screen.findByRole('heading', { name: 'سیاست حفظ حریم خصوصی', level: 1 }),
    ).toBeTruthy();
    expect(screen.getByText(/این متن ترجمهٔ فارسی است/)).toBeTruthy();
    const html = legalContent('privacy', 'fa');
    for (const section of legalDocument('privacy', 'fa').sections) {
      expect(screen.getByRole('heading', { name: section.heading })).toBeTruthy();
      expect(html).toContain(`<h2>${section.heading}</h2>`);
    }
  });

  it('shows the privacy notice until it is closed, then remembers that', async () => {
    const page = openPage('/de/impressum');
    const notice = await screen.findByRole('complementary', { name: 'Datenschutz' });
    expect(within(notice).getByText(/keine Cookies/)).toBeTruthy();
    await userEvent.click(within(notice).getByRole('button', { name: 'Verstanden' }));
    expect(screen.queryByRole('complementary', { name: 'Datenschutz' })).toBeNull();
    expect(localStorage.getItem('sinahm-privacy-notice')).toBe('seen');
    page.unmount();
    openPage('/de/impressum');
    await screen.findByRole('heading', { name: 'Impressum', level: 1 });
    expect(screen.queryByRole('complementary', { name: 'Datenschutz' })).toBeNull();
  });

  it('puts the same text into the build-time HTML, and links it from every page', () => {
    const html = legalContent('privacy', 'de');
    for (const section of legalDocument('privacy', 'de').sections)
      expect(html).toContain(`<h2>${section.heading}</h2>`);
    const template =
      '<html><head><!-- seo:start --><!-- seo:end --></head><body><div id="root"></div></body></html>';
    const page = renderPage(template, { locale: 'fa', pathname: '/fa' }, '', 'https://sinahm.de');
    expect(page).toContain('href="/fa/impressum"');
    expect(page).toContain('href="/fa/datenschutz"');
  });

  it('serves both pages through nginx in every language', () => {
    const nginx = readFileSync(join(process.cwd(), 'nginx.conf'), 'utf8');
    const route = new RegExp(nginx.match(/location ~ (\^\/\(en\|de\|fa\)[^ ]+) \{/)![1]!);
    for (const path of ['/de/impressum', '/en/datenschutz', '/fa/impressum'])
      expect(route.test(path)).toBe(true);
  });
});
