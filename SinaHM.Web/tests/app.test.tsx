// @vitest-environment jsdom
import { beforeEach, afterEach, describe, expect, it, vi } from 'vitest';
import { cleanup, render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { AppRoutes } from '../src/app/AppRoutes';
import { PreferencesProvider } from '../src/hooks/usePreferences';
import {
  profileFixture,
  projectFixture,
  secondProjectFixture,
  languagesFixture,
  sectionFixture,
} from './fixtures';

let requests: URL[];
let responseMode: 'content' | 'empty' | 'error';
let enabledLanguages = languagesFixture;
let resumeUrl: string | null = profileFixture.resumeUrl;

beforeEach(() => {
  requests = [];
  responseMode = 'content';
  enabledLanguages = languagesFixture;
  resumeUrl = profileFixture.resumeUrl;
  localStorage.clear();
  vi.stubGlobal(
    'matchMedia',
    vi.fn(() => ({ matches: true, addEventListener: vi.fn(), removeEventListener: vi.fn() })),
  );
  vi.stubGlobal(
    'IntersectionObserver',
    class {
      constructor(private callback: (entries: { isIntersecting: boolean }[]) => void) {}
      observe() {
        this.callback([{ isIntersecting: true }]);
      }
      disconnect() {}
    },
  );
  window.scrollTo = vi.fn();
  HTMLElement.prototype.scrollIntoView = vi.fn();
  vi.stubGlobal(
    'fetch',
    vi.fn(async (input: URL) => {
      const url = new URL(input);
      requests.push(url);
      if (url.pathname === '/api/supported-languages') return json(enabledLanguages);
      if (responseMode === 'error') return new Response(null, { status: 503 });
      if (responseMode === 'empty')
        return url.pathname === '/api/profile/' ? new Response(null, { status: 404 }) : json([]);
      switch (url.pathname) {
        case '/api/favorite-books':
          return json([
            {
              id: 1,
              title: 'A book I read',
              author: 'Book author',
              notes: 'Why I recommend it.',
              coverImageUrl: '/media/book.jpg',
            },
          ]);
        case '/api/profile/':
          return json({ ...profileFixture, resumeUrl });
        case '/api/projects/':
          return json([
            {
              ...projectFixture,
              androidUrl: 'https://play.google.com/store/apps/details?id=test.app',
            },
            secondProjectFixture,
          ]);
        case '/api/projects/7':
          return json({
            ...projectFixture,
            androidUrl: 'https://play.google.com/store/apps/details?id=test.app',
            iosUrl: 'https://apps.apple.com/app/id123',
            websiteUrl: 'https://project.example.test',
          });
        case '/api/projects/8':
          return json({ ...projectFixture, ...secondProjectFixture });
        case '/api/custom-sections/test-section':
          return json(sectionFixture);
        case '/api/languages':
          return json([{ id: 1, name: 'English', level: 'B2', certificate: null }]);
        case '/api/contacts':
          return json([{ id: 1, type: 'Email', value: 'test@example.test', url: null }]);
        default:
          return json([]);
      }
    }),
  );
});
afterEach(() => {
  cleanup();
  vi.unstubAllGlobals();
});

function json(value: unknown) {
  return new Response(JSON.stringify(value), { headers: { 'Content-Type': 'application/json' } });
}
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

describe('portfolio user flows', () => {
  it('opens favorite books from navigation and displays its cover, author and notes', async () => {
    openPage('/en/projects');
    await screen.findByRole('heading', { name: 'Ideas, engineered.' });
    await userEvent.click(screen.getByRole('link', { name: 'Favorite books' }));
    expect(await screen.findByRole('heading', { name: 'A book I read' })).toBeTruthy();
    expect(screen.getByRole('img', { name: 'A book I read' }).getAttribute('src')).toContain(
      '/media/book.jpg',
    );
    expect(screen.getByText('Book author')).toBeTruthy();
    expect(screen.getByText('Why I recommend it.')).toBeTruthy();
    expect(
      requests.some(
        (url) => url.pathname === '/api/favorite-books' && url.searchParams.get('lang') === 'en',
      ),
    ).toBe(true);
  });
  it('shows an honest empty state for books', async () => {
    responseMode = 'empty';
    openPage('/en/books');
    expect(await screen.findByText('Books will appear here as they are added.')).toBeTruthy();
  });
  it('shows supplied project destinations on cards and details', async () => {
    openPage('/en/projects');
    await screen.findByRole('heading', { name: 'Ideas, engineered.' });
    const android = await screen.findByRole('link', { name: 'Android app' });
    expect(android.getAttribute('href')).toBe(
      'https://play.google.com/store/apps/details?id=test.app',
    );
    await userEvent.click(screen.getAllByRole('link', { name: 'View case study' })[0]!);
    await screen.findByRole('heading', { name: 'Test project', level: 1 });
    expect(screen.getByRole('link', { name: 'iOS app' }).getAttribute('href')).toBe(
      'https://apps.apple.com/app/id123',
    );
    expect(screen.getByRole('link', { name: 'Website' }).getAttribute('href')).toBe(
      'https://project.example.test/',
    );
  });
  it('replaces initial search tags and updates canonical and schema after navigation', async () => {
    document.head.insertAdjacentHTML(
      'beforeend',
      '<link data-seo rel="canonical" href="https://old.example/en" /><meta data-seo name="description" content="Old" />',
    );
    openPage('/en/projects/7');
    await screen.findByRole('heading', { name: 'Test project', level: 1 });
    await waitFor(() => expect(document.title).toContain('Test project'));
    expect(document.head.querySelectorAll('link[rel="canonical"]')).toHaveLength(1);
    expect(document.head.querySelector('link[rel="canonical"]')?.getAttribute('href')).toBe(
      'https://sinahm.de/en/projects/7',
    );
    expect(document.head.querySelectorAll('script[type="application/ld+json"]')).toHaveLength(1);
    await userEvent.click(screen.getByRole('link', { name: 'Back to projects' }));
    await screen.findByRole('heading', { name: 'Ideas, engineered.' });
    await waitFor(() =>
      expect(document.head.querySelector('link[rel="canonical"]')?.getAttribute('href')).toBe(
        'https://sinahm.de/en/projects',
      ),
    );
    expect(document.head.querySelectorAll('meta[name="description"]')).toHaveLength(1);
    expect(document.head.querySelector('script[type="application/ld+json"]')).toBeNull();
  });
  it('uses API profile content and preserves a chosen theme', async () => {
    openPage('/en');
    expect(await screen.findAllByText('Test Engineer')).not.toHaveLength(0);
    expect(await screen.findByText(profileFixture.description)).toBeTruthy();
    expect(screen.getAllByRole('link', { name: /Download CV/ })[0]?.getAttribute('href')).toContain(
      '/test-cv.pdf',
    );
    await userEvent.click(screen.getByRole('button', { name: 'Switch color theme' }));
    expect(document.documentElement.dataset.theme).toBe('light');
    expect(localStorage.getItem('sinahm-theme')).toBe('light');
  });
  it('switches to Persian with RTL and language-specific API requests', async () => {
    openPage('/en/projects');
    await screen.findByRole('heading', { name: 'Ideas, engineered.' });
    await userEvent.selectOptions(screen.getByRole('combobox', { name: 'Language' }), 'fa');
    await screen.findByRole('heading', { name: 'ایده‌هایی که ساخته شدند.' });
    await waitFor(() => expect(document.documentElement.dir).toBe('rtl'));
    expect(
      requests.some(
        (url) => url.pathname === '/api/projects/' && url.searchParams.get('lang') === 'fa',
      ),
    ).toBe(true);
  });
  it('uses the enabled default content language when German content is unavailable', async () => {
    enabledLanguages = languagesFixture.filter((language) => language.code === 'en');
    openPage('/de/projects');
    await screen.findByRole('heading', { name: 'Ideen, umgesetzt.' });
    await screen.findByRole('heading', { name: 'Test project' });
    expect(
      requests.some(
        (url) => url.pathname === '/api/projects/' && url.searchParams.get('lang') === 'en',
      ),
    ).toBe(true);
    expect(requests.some((url) => url.searchParams.get('lang') === 'de')).toBe(false);
  });
  it('filters projects, shows empty search results, and clears the filter', async () => {
    openPage('/en/projects');
    await screen.findByRole('heading', { name: 'Test project' });
    await userEvent.click(screen.getByRole('button', { name: 'Open source' }));
    expect(screen.queryByRole('heading', { name: 'Another test project' })).toBeNull();
    await userEvent.type(screen.getByRole('searchbox'), 'no match');
    expect(screen.getByText('No projects match your search.')).toBeTruthy();
    await userEvent.click(screen.getByRole('button', { name: 'Clear filters' }));
    expect(screen.getByRole('heading', { name: 'Another test project' })).toBeTruthy();
  });
  it('opens a case study and renders only supported sections', async () => {
    openPage('/en/projects/7');
    await screen.findByRole('heading', { name: 'Test project', level: 1 });
    expect(screen.getByText('The project overview.')).toBeTruthy();
    expect(screen.queryByRole('heading', { name: 'Results' })).toBeNull();
    expect(screen.queryByRole('heading', { name: 'A closer look' })).toBeNull();
    await userEvent.click(screen.getByRole('button', { name: 'Lightweight mode' }));
    expect(screen.queryByRole('button', { name: 'Explore architecture' })).toBeNull();
    expect(screen.getAllByText('Layered architecture').length).toBeGreaterThan(0);
  });
  it('renders backend-defined custom sections on their own route', async () => {
    openPage('/en/sections/test-section');
    await screen.findByRole('heading', { name: 'Test section', level: 1 });
    expect(screen.getByRole('heading', { name: 'Test item' })).toBeTruthy();
  });
  it('shows project skills from the list without one request per project', async () => {
    openPage('/en');
    expect((await screen.findAllByText('Test project')).length).toBeGreaterThan(0);
    expect(screen.getAllByText('C#').length).toBeGreaterThan(0);
    expect(requests.some((url) => /^\/api\/projects\/\d+$/.test(url.pathname))).toBe(false);
  });
  it('shows empty states and never invents metrics or a CV', async () => {
    responseMode = 'empty';
    openPage('/en');
    await screen.findAllByText('Projects will appear here as they are published.');
    expect(screen.queryByText('Completed projects')).toBeNull();
    expect(screen.queryByText('Years of recorded experience')).toBeNull();
    expect(screen.queryByRole('link', { name: /Download CV/ })).toBeNull();
  });
  it('shows a retry action when content cannot be loaded', async () => {
    responseMode = 'error';
    openPage('/en/projects');
    expect(await screen.findByText('This content is temporarily unavailable.')).toBeTruthy();
    responseMode = 'content';
    await userEvent.click(screen.getByRole('button', { name: 'Try again' }));
    expect(await screen.findByRole('heading', { name: 'Test project' })).toBeTruthy();
  });
  it('shows the owner name as the main heading, not a slogan', async () => {
    openPage('/en');
    expect(await screen.findByRole('heading', { name: 'Test Engineer', level: 1 })).toBeTruthy();
    expect(screen.getByRole('link', { name: /View résumé/ }).getAttribute('href')).toBe(
      '/en/resume',
    );
  });
  it('offers the two-page print CV, without projects, when no CV file is published', async () => {
    resumeUrl = null;
    const print = vi.fn();
    window.print = print;
    openPage('/en');
    const links = await screen.findAllByRole('link', { name: /Download CV/ });
    expect(links[0]?.getAttribute('href')).toBe('/en/resume?download=1');
    cleanup();
    openPage('/en/resume?download=1');
    await waitFor(() => expect(print).toHaveBeenCalledTimes(1));
    const projects = screen.getByRole('heading', { name: 'Selected projects' }).closest('section');
    expect(projects?.className).toContain('screen-only');
    await userEvent.click(screen.getByRole('button', { name: /Download PDF/ }));
    expect(print).toHaveBeenCalledTimes(2);
    // The header button works again on the résumé page itself.
    await userEvent.click(screen.getAllByRole('link', { name: /Download CV/ })[0]!);
    await waitFor(() => expect(print).toHaveBeenCalledTimes(3));
  });
  it('cancels automatic printing when the CV page is left while fonts are loading', async () => {
    resumeUrl = null;
    const print = vi.fn();
    window.print = print;
    let resolveFonts!: () => void;
    const ready = new Promise<void>((resolve) => {
      resolveFonts = resolve;
    });
    const original = Object.getOwnPropertyDescriptor(document, 'fonts');
    const getFonts = vi.fn(() => ({ ready }));
    Object.defineProperty(document, 'fonts', { configurable: true, get: getFonts });
    try {
      const page = openPage('/en/resume?download=1');
      await waitFor(() => expect(getFonts).toHaveBeenCalled());
      page.unmount();
      resolveFonts();
      await new Promise((resolve) => setTimeout(resolve, 0));
      expect(print).not.toHaveBeenCalled();
    } finally {
      resolveFonts();
      if (original) Object.defineProperty(document, 'fonts', original);
      else Reflect.deleteProperty(document, 'fonts');
    }
  });
  it.each([
    ['de', 'Englisch'],
    ['fa', 'انگلیسی'],
  ] as const)('localizes language names on the %s print CV', async (locale, name) => {
    openPage(`/${locale}/resume`);
    expect(await screen.findByText(name)).toBeTruthy();
    expect(screen.queryByText('English')).toBeNull();
    expect(screen.getByText('B2')).toBeTruthy();
  });

  it('shows a readable résumé that can be printed or downloaded', async () => {
    const print = vi.fn();
    window.print = print;
    openPage('/en/resume');
    expect(await screen.findByRole('heading', { name: 'Test Engineer', level: 1 })).toBeTruthy();
    expect(screen.getByRole('heading', { name: 'Summary' })).toBeTruthy();
    expect(screen.getByRole('link', { name: /Download PDF/ }).getAttribute('href')).toContain(
      '/test-cv.pdf',
    );
    await userEvent.click(screen.getByRole('button', { name: /Print/ }));
    expect(print).toHaveBeenCalled();
    expect(document.title).toContain('Résumé');
  });
  it('handles invalid project URLs without a network request for NaN', async () => {
    openPage('/en/projects/not-a-number');
    await screen.findByRole('heading', { name: 'This page couldn’t be found.' });
    expect(requests.some((url) => url.pathname.includes('NaN'))).toBe(false);
    expect(document.head.querySelector('meta[name="robots"]')?.getAttribute('content')).toBe(
      'noindex, follow',
    );
  });
  it('opens the compact navigation and closes it after selecting a section', async () => {
    openPage('/en');
    await screen.findByRole('heading', { name: 'Test Engineer', level: 1 });
    const menuButton = screen.getByRole('button', { name: 'Open navigation' });
    await userEvent.click(menuButton);
    expect(menuButton.getAttribute('aria-expanded')).toBe('true');
    const menu = document.getElementById('mobile-nav')!;
    await userEvent.click(within(menu).getByRole('link', { name: 'About' }));
    await waitFor(() => expect(document.getElementById('mobile-nav')).toBeNull());
    expect(document.activeElement?.id).toBe('about');
  });
});
