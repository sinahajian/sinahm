// @vitest-environment jsdom
import { afterEach, beforeEach, expect, it, vi } from 'vitest';
import { cleanup, render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { createMemoryRouter, RouterProvider } from 'react-router';
import { AdminProviders } from '../src/admin/AdminApp';
import { createAdminQueryClient } from '../src/admin/api/queryClient';
import { signIn, signOut } from '../src/admin/auth/session';
import { adminRoutes } from '../src/admin/routes';
import {
  contentSections,
  emptyTranslation,
  type ContentRow,
} from '../src/admin/pages/contentSchema';

let rows: Record<string, ContentRow[]>;
let saves: { path: string; body: ContentRow }[];
let rejectTranslation: boolean;
const json = (body: unknown, status = 200) =>
  new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } });
beforeEach(() => {
  HTMLDialogElement.prototype.showModal = function () {
    this.setAttribute('open', '');
  };
  HTMLDialogElement.prototype.close = function () {
    this.removeAttribute('open');
  };
  HTMLElement.prototype.scrollIntoView = vi.fn();
  rows = Object.fromEntries(
    contentSections.map((section) => [
      section.path,
      [
        {
          ...section.defaults,
          id: 1,
          isVisible: false,
          translations: (section.translated.length ? ['en', 'de', 'fa', 'fr'] : []).map((code) => ({
            ...emptyTranslation(section, code),
            [section.translated[0]!.name]: `${code} original`,
          })),
        },
      ],
    ]),
  );
  saves = [];
  rejectTranslation = false;
  signIn({
    accessToken: 'test-token',
    userName: 'admin',
    expiresAt: new Date(Date.now() + 3600000).toISOString(),
  });
  vi.stubGlobal(
    'fetch',
    vi.fn(async (input: URL, init: RequestInit = {}) => {
      expect(new Headers(init.headers).get('Authorization')).toBe('Bearer test-token');
      const path = new URL(input).pathname.replace('/api/admin/', '');
      if (path === 'supported-languages' && init.method === 'GET')
        return json(['en', 'de', 'fa'].map((code, id) => ({ id, code, name: code })));
      const [resource = '', id] = path.split('/');
      if (init.method === 'PUT' || init.method === 'POST') {
        if (rejectTranslation)
          return json(
            {
              detail: 'Validation failed.',
              errors: { 'Translations[1].Name': ['Name is required.'] },
            },
            400,
          );
        const body = JSON.parse(String(init.body));
        saves.push({ path, body });
        rows[resource] = [{ ...body, id: 1 }];
        return init.method === 'POST' ? json({ id: 1 }, 201) : new Response(null, { status: 204 });
      }
      if (init.method === 'DELETE') {
        rows[resource] = [];
        return new Response(null, { status: 204 });
      }
      return json(id ? rows[resource]!.find((row) => row.id === Number(id)) : rows[resource]);
    }),
  );
});
afterEach(() => {
  cleanup();
  signOut();
  vi.unstubAllGlobals();
});
function open(path: string) {
  const router = createMemoryRouter(adminRoutes, { initialEntries: [path] });
  render(
    <AdminProviders queryClient={createAdminQueryClient()}>
      <RouterProvider router={router} />
    </AdminProviders>,
  );
  return router;
}

it.each(contentSections.filter((section) => section.translated.length > 0))(
  'edits $path without losing other languages or fields',
  async (section) => {
    const user = userEvent.setup();
    const original = structuredClone(rows[section.path]![0]!);
    const router = open(`/admin/${section.path}/1`);
    const input = await screen.findByLabelText(new RegExp(`^${section.translated[0]!.label}`));
    await user.clear(input);
    await user.type(input, 'Updated English');
    await user.click(screen.getByRole('tab', { name: /Persian/ }));
    expect(
      (screen.getByLabelText(new RegExp(`^${section.translated[0]!.label}`)) as HTMLInputElement)
        .value,
    ).toBe('fa original');
    await user.click(screen.getByRole('button', { name: 'Save changes' }));
    await waitFor(() => expect(router.state.location.pathname).toBe(`/admin/${section.path}`));
    const { id, ...expected } = original;
    expect(id).toBe(1);
    expected.translations[0]![section.translated[0]!.name] = 'Updated English';
    expect(saves[0]!.body).toEqual(expected);
    expect(await screen.findByText('Hidden')).toBeTruthy();
  },
);

it('creates a project with translations, dates and both skill relationships', async () => {
  const user = userEvent.setup();
  rows.projects = [];
  open('/admin/projects/new');
  await user.click(await screen.findByRole('button', { name: 'Add en translation' }));
  await user.type(screen.getByLabelText(/^Name/), 'New project');
  await user.type(screen.getByLabelText('Start date'), '2025-01-02');
  await user.click(
    within(screen.getByRole('group', { name: 'Technology skills' })).getByLabelText('en original'),
  );
  await user.click(
    within(screen.getByRole('group', { name: 'Architecture skills' })).getByLabelText(
      'en original',
    ),
  );
  await user.click(screen.getByRole('tab', { name: /German/ }));
  await user.click(screen.getByRole('button', { name: 'Add de translation' }));
  await user.type(screen.getByLabelText(/^Name/), 'Neues Projekt');
  await user.click(screen.getByRole('button', { name: 'Create project' }));
  await waitFor(() => expect(saves).toHaveLength(1));
  expect(saves[0]!.body).toMatchObject({
    startDate: '2025-01-02',
    endDate: null,
    technologySkillIds: [1],
    architectureSkillIds: [1],
    translations: [
      { langCode: 'en', name: 'New project' },
      { langCode: 'de', name: 'Neues Projekt' },
    ],
  });
});

it('opens the translation containing a validation error from the summary', async () => {
  const user = userEvent.setup();
  rejectTranslation = true;
  open('/admin/projects/1');
  await screen.findByLabelText(/^Name/);
  await user.click(screen.getByRole('button', { name: 'Save changes' }));
  const alert = await screen.findByRole('alert');
  await user.click(within(alert).getByRole('button', { name: /Name is required/ }));
  await waitFor(() =>
    expect(screen.getByRole('tab', { name: /German/ }).getAttribute('aria-selected')).toBe('true'),
  );
  expect(screen.getByLabelText(/^Name/).getAttribute('aria-invalid')).toBe('true');
});

it('confirms deletion of a hidden project', async () => {
  const user = userEvent.setup();
  open('/admin/projects');
  await user.click(await screen.findByRole('button', { name: 'Delete en original' }));
  const dialog = await screen.findByRole('alertdialog');
  await user.click(within(dialog).getByRole('button', { name: 'Delete' }));
  expect(await screen.findByText('No projects yet.')).toBeTruthy();
  expect(rows.projects).toEqual([]);
});

it('edits spoken language proficiency without sending translation fields', async () => {
  const user = userEvent.setup();
  rows.languages = [
    {
      ...contentSections.find((s) => s.path === 'languages')!.defaults,
      id: 1,
      name: 'German',
      level: 'B1',
      certificate: 'Goethe',
      translations: [],
    },
  ];
  open('/admin/languages/1');
  await user.selectOptions(await screen.findByLabelText('Proficiency'), 'C1');
  expect(screen.queryByRole('tablist')).toBeNull();
  await user.click(screen.getByRole('button', { name: 'Save changes' }));
  await waitFor(() => expect(saves).toHaveLength(1));
  expect(saves[0]!.body).toMatchObject({ name: 'German', level: 'C1', certificate: 'Goethe' });
  expect(saves[0]!.body).not.toHaveProperty('translations');
});

it('saves site language flags without adding content translations', async () => {
  const user = userEvent.setup();
  rows['supported-languages'] = [
    {
      ...contentSections.find((s) => s.path === 'supported-languages')!.defaults,
      id: 1,
      code: 'de',
      name: 'German',
      nativeName: 'Deutsch',
      translations: [],
    },
  ];
  open('/admin/supported-languages/1');
  await user.click(await screen.findByLabelText('Default language'));
  await user.click(screen.getByLabelText('Right-to-left content language'));
  await user.click(screen.getByRole('button', { name: 'Save changes' }));
  await waitFor(() => expect(saves).toHaveLength(1));
  expect(saves[0]!.body).toMatchObject({
    code: 'de',
    nativeName: 'Deutsch',
    isDefault: true,
    isEnabled: true,
    isRtl: true,
  });
  expect(saves[0]!.body).not.toHaveProperty('translations');
});

it('filters custom items by section and carries that section into a new item', async () => {
  const user = userEvent.setup();
  rows['custom-sections'] = [1, 2].map((id) => ({
    ...contentSections.find((s) => s.path === 'custom-sections')!.defaults,
    id,
    translations: [{ langCode: 'en', name: `Section ${id}` }],
  }));
  rows['custom-section-items'] = [1, 2].map((id) => ({
    ...contentSections.find((s) => s.path === 'custom-section-items')!.defaults,
    id,
    customSectionId: id,
    translations: [{ langCode: 'en', title: `Item ${id}` }],
  }));
  const router = open('/admin/custom-section-items?sectionId=2');
  expect(await screen.findByText('Item 2')).toBeTruthy();
  expect(screen.queryByText('Item 1')).toBeNull();
  await user.click(screen.getByRole('link', { name: 'New custom section item' }));
  await waitFor(() =>
    expect((screen.getByLabelText(/^Custom section/) as HTMLSelectElement).value).toBe('2'),
  );
  await user.click(await screen.findByRole('button', { name: 'Add en translation' }));
  await user.type(screen.getByLabelText(/^Title/), 'New item');
  await user.click(screen.getByRole('button', { name: 'Create custom section item' }));
  await waitFor(() => expect(saves).toHaveLength(1));
  expect(saves[0]!.body).toMatchObject({
    customSectionId: 2,
    translations: [{ langCode: 'en', title: 'New item' }],
  });
  expect(router.state.location.search).toBe('?sectionId=2');
});

it('explains that deleting a custom section also deletes its items', async () => {
  const user = userEvent.setup();
  open('/admin/custom-sections');
  await user.click(await screen.findByRole('button', { name: 'Delete en original' }));
  expect((await screen.findByRole('alertdialog')).textContent).toContain(
    'This section and all its items',
  );
});
