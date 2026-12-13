// @vitest-environment jsdom
import { afterEach, beforeAll, beforeEach, describe, expect, it, vi } from 'vitest';
import { act, cleanup, render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { createMemoryRouter, RouterProvider } from 'react-router';
import { AdminProviders } from '../src/admin/AdminApp';
import { createAdminQueryClient } from '../src/admin/api/queryClient';
import { initSession, signIn } from '../src/admin/auth/session';
import type { ContactAdmin } from '../src/admin/contracts';
import { adminRoutes } from '../src/admin/routes';

const sessionKey = 'sinahm-admin-session';
const hourFromNow = () => new Date(Date.now() + 3_600_000).toISOString();

// ---- a small fake of the admin API, at the fetch boundary -------------------------------------
let contacts: ContactAdmin[];
let validTokens: Set<string>;
let issuedTokens: number;
let listFailures: number;
let conflictOnDelete: number | null;
let calls: { method: string; path: string; auth: string | null }[];

const json = (body: unknown, status = 200) =>
  new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } });
const problem = (status: number, detail: string, errors?: Record<string, string[]>) =>
  new Response(JSON.stringify({ status, detail, errors }), {
    status,
    headers: { 'Content-Type': 'application/problem+json' },
  });

async function fakeApi(input: URL, init: RequestInit = {}): Promise<Response> {
  const url = new URL(input);
  const method = init.method ?? 'GET';
  const auth = new Headers(init.headers).get('Authorization');
  const body = init.body ? JSON.parse(String(init.body)) : undefined;
  calls.push({ method, path: url.pathname, auth });

  if (url.pathname === '/api/auth/login') {
    if (body.userName !== 'admin' || body.password !== 'correct-password')
      return problem(401, 'Wrong user name or password.');
    const token = `token-${++issuedTokens}`;
    validTokens.add(token);
    return json({ accessToken: token, expiresAt: hourFromNow(), userName: 'admin' });
  }
  if (!auth || !validTokens.has(auth.replace('Bearer ', '')))
    return new Response(null, { status: 401 });

  const [, idText] = url.pathname.match(/^\/api\/admin\/contacts(?:\/(\d+))?$/) ?? [];
  const id = idText === undefined ? undefined : Number(idText);
  const existing = contacts.find((contact) => contact.id === id);
  if (method === 'GET' && id === undefined) {
    if (listFailures > 0) {
      listFailures--;
      return new Response(null, { status: 503 });
    }
    return json(contacts);
  }
  if (id !== undefined && !existing) return problem(404, `Contact '${id}' was not found.`);
  if (method === 'GET') return json(existing);
  if (method === 'DELETE') {
    if (id === conflictOnDelete) return problem(409, 'This contact is still in use.');
    contacts = contacts.filter((contact) => contact.id !== id);
    return new Response(null, { status: 204 });
  }
  if (!body.value?.trim())
    return problem(400, 'One or more validation errors occurred.', {
      Value: ['This field is required.'],
    });
  if (method === 'POST') {
    const created = { ...body, id: Math.max(0, ...contacts.map((c) => c.id)) + 1 };
    contacts = [...contacts, created];
    return json({ id: created.id }, 201);
  }
  contacts = contacts.map((contact) => (contact.id === id ? { ...body, id } : contact));
  return new Response(null, { status: 204 });
}

// ---- helpers -----------------------------------------------------------------------------------
function renderAdmin(path: string) {
  const router = createMemoryRouter(adminRoutes, { initialEntries: [path] });
  render(
    <AdminProviders queryClient={createAdminQueryClient()}>
      <RouterProvider router={router} />
    </AdminProviders>,
  );
  return router;
}

function startSession(expiresAt = hourFromNow()) {
  validTokens.add('token-0');
  signIn({ accessToken: 'token-0', expiresAt, userName: 'admin' });
}

beforeAll(() => {
  // jsdom has no modal dialogs yet.
  HTMLDialogElement.prototype.showModal = function () {
    this.setAttribute('open', '');
  };
  HTMLDialogElement.prototype.close = function () {
    this.removeAttribute('open');
  };
  HTMLElement.prototype.scrollIntoView = vi.fn();
});

beforeEach(() => {
  contacts = [
    {
      id: 1,
      type: 'Email',
      value: 'hello@example.com',
      url: null,
      displayOrder: 0,
      isVisible: true,
    },
    {
      id: 2,
      type: 'GitHub',
      value: 'example',
      url: 'https://github.com/example',
      displayOrder: 1,
      isVisible: false,
    },
  ];
  validTokens = new Set();
  issuedTokens = 0;
  listFailures = 0;
  conflictOnDelete = null;
  calls = [];
  sessionStorage.clear();
  initSession();
  vi.stubGlobal('fetch', vi.fn(fakeApi));
});

afterEach(() => {
  cleanup();
  vi.useRealTimers();
  vi.unstubAllGlobals();
});

// ---- tests -------------------------------------------------------------------------------------
describe('admin sign-in and session', () => {
  it('sends visitors to sign-in and back to the page they wanted', async () => {
    const user = userEvent.setup();
    const router = renderAdmin('/admin/contacts');
    expect(await screen.findByRole('heading', { name: 'Sign in' })).toBeTruthy();

    await user.type(screen.getByLabelText(/^User name/), 'admin');
    await user.type(screen.getByLabelText(/^Password/), 'wrong-password');
    await user.click(screen.getByRole('button', { name: 'Sign in' }));
    expect((await screen.findByRole('alert')).textContent).toContain(
      'Wrong user name or password.',
    );

    await user.clear(screen.getByLabelText(/^Password/));
    await user.type(screen.getByLabelText(/^Password/), 'correct-password');
    await user.click(screen.getByRole('button', { name: 'Sign in' }));

    const table = await screen.findByRole('table', { name: 'Contacts' });
    expect(router.state.location.pathname).toBe('/admin/contacts');
    expect(within(table).getByText('hello@example.com')).toBeTruthy();
    expect(within(table).getByText('Hidden')).toBeTruthy(); // hidden items are listed for editing
    expect(calls.find((call) => call.path === '/api/admin/contacts')?.auth).toBe('Bearer token-1');
    expect(sessionStorage.getItem(sessionKey)).toContain('token-1');
  });

  it('restores a stored session after a reload and drops an expired one', async () => {
    sessionStorage.setItem(
      sessionKey,
      JSON.stringify({ accessToken: 'token-0', userName: 'admin', expiresAt: Date.now() + 60_000 }),
    );
    initSession();
    renderAdmin('/admin');
    expect(await screen.findByRole('heading', { name: 'Overview' })).toBeTruthy();
    cleanup();

    sessionStorage.setItem(
      sessionKey,
      JSON.stringify({ accessToken: 'old', userName: 'admin', expiresAt: Date.now() - 1000 }),
    );
    initSession();
    renderAdmin('/admin');
    expect(
      await screen.findByText('Your session expired. Sign in again to continue.'),
    ).toBeTruthy();
    expect(sessionStorage.getItem(sessionKey)).toBeNull();
  });

  it('signs out from the sidebar', async () => {
    const user = userEvent.setup();
    startSession();
    const router = renderAdmin('/admin');
    await user.click(await screen.findByRole('link', { name: 'Sign out' }));
    expect(await screen.findByText('You have been signed out.')).toBeTruthy();
    expect(router.state.location.pathname).toBe('/admin/login');
    expect(sessionStorage.getItem(sessionKey)).toBeNull();
  });

  it('asks for the password when the session runs out, without leaving the page', async () => {
    vi.useFakeTimers({ shouldAdvanceTime: true });
    startSession(new Date(Date.now() + 60_000).toISOString());
    const router = renderAdmin('/admin/contacts');
    await screen.findByRole('table', { name: 'Contacts' });

    act(() => vi.advanceTimersByTime(61_000));
    expect(await screen.findByRole('dialog', { name: 'Your session expired' })).toBeTruthy();
    expect(router.state.location.pathname).toBe('/admin/contacts');
    expect(sessionStorage.getItem(sessionKey)).toBeNull();
  });

  it('keeps unsaved input when the API rejects the session, and saves after signing in again', async () => {
    const user = userEvent.setup();
    startSession();
    renderAdmin('/admin/contacts/1');
    const value = (await screen.findByLabelText(/^Value/)) as HTMLInputElement;
    await user.clear(value);
    await user.type(value, 'new@example.com');

    validTokens.clear(); // e.g. the signing key was changed on the server
    await user.click(screen.getByRole('button', { name: 'Save changes' }));
    const dialog = await screen.findByRole('dialog', { name: 'Your session expired' });
    expect(value.value).toBe('new@example.com');
    expect(screen.getByText(/Nothing was saved because your session expired/)).toBeTruthy();

    await user.type(within(dialog).getByLabelText('Password'), 'correct-password');
    await user.click(within(dialog).getByRole('button', { name: 'Sign in' }));
    await waitFor(() => expect(screen.queryByRole('dialog')).toBeNull());
    expect(value.value).toBe('new@example.com');

    await user.click(screen.getByRole('button', { name: 'Save changes' }));
    expect(await screen.findByText('Contact saved.')).toBeTruthy();
    expect(contacts.find((contact) => contact.id === 1)?.value).toBe('new@example.com');
  });
});

describe('admin forms', () => {
  it('shows API validation errors next to the field and in a summary', async () => {
    const user = userEvent.setup();
    startSession();
    const router = renderAdmin('/admin/contacts/new');
    await screen.findByRole('heading', { name: 'New contact' });

    await user.click(screen.getByRole('button', { name: 'Create contact' }));
    const value = screen.getByLabelText(/^Value/);
    await waitFor(() => expect(value.getAttribute('aria-invalid')).toBe('true'));
    const errorId = value
      .getAttribute('aria-describedby')
      ?.split(' ')
      .find((id) => id.endsWith('-error'));
    expect(document.getElementById(errorId ?? '')?.textContent).toBe('This field is required.');
    const summary = screen.getByRole('alert');
    expect(summary.textContent).toContain('Value: This field is required.');
    expect(document.activeElement).toBe(summary);

    await user.click(within(summary).getByRole('button', { name: /^Value:/ }));
    expect(document.activeElement).toBe(value);
    await user.type(value, 'me@example.com');
    expect(value.getAttribute('aria-invalid')).toBeNull(); // the message goes away once edited

    await user.click(screen.getByRole('button', { name: 'Create contact' }));
    expect(await screen.findByText('Contact created.')).toBeTruthy();
    expect(router.state.location.pathname).toBe('/admin/contacts');
    expect(await screen.findByText('me@example.com')).toBeTruthy();
  });

  it('warns before leaving a form with unsaved changes', async () => {
    const user = userEvent.setup();
    startSession();
    const router = renderAdmin('/admin/contacts/1');
    const value = (await screen.findByLabelText(/^Value/)) as HTMLInputElement;

    const cleanUnload = new Event('beforeunload', { cancelable: true });
    window.dispatchEvent(cleanUnload);
    expect(cleanUnload.defaultPrevented).toBe(false);

    await user.type(value, '-changed');
    const dirtyUnload = new Event('beforeunload', { cancelable: true });
    window.dispatchEvent(dirtyUnload);
    expect(dirtyUnload.defaultPrevented).toBe(true); // closing or reloading the tab warns

    await user.click(screen.getByRole('link', { name: 'Overview' }));
    let dialog = await screen.findByRole('alertdialog', { name: 'Discard unsaved changes?' });
    await user.click(within(dialog).getByRole('button', { name: 'Keep editing' }));
    expect(router.state.location.pathname).toBe('/admin/contacts/1');
    expect(value.value).toBe('hello@example.com-changed');

    await user.click(screen.getByRole('link', { name: 'Overview' }));
    dialog = await screen.findByRole('alertdialog', { name: 'Discard unsaved changes?' });
    await user.click(within(dialog).getByRole('button', { name: 'Discard changes' }));
    expect(await screen.findByRole('heading', { name: 'Overview' })).toBeTruthy();
  });
});

describe('admin lists', () => {
  it('confirms before deleting and explains a refused delete', async () => {
    const user = userEvent.setup();
    startSession();
    conflictOnDelete = 2;
    renderAdmin('/admin/contacts');
    const table = await screen.findByRole('table', { name: 'Contacts' });
    const deleteEmail = 'Delete Email contact “hello@example.com”';

    await user.click(within(table).getByRole('button', { name: deleteEmail }));
    let dialog = await screen.findByRole('alertdialog', { name: `${deleteEmail}?` });
    await user.click(within(dialog).getByRole('button', { name: 'Cancel' }));
    expect(screen.queryByRole('alertdialog')).toBeNull();
    expect(calls.some((call) => call.method === 'DELETE')).toBe(false);

    await user.click(within(table).getByRole('button', { name: deleteEmail }));
    dialog = await screen.findByRole('alertdialog', { name: `${deleteEmail}?` });
    await user.click(within(dialog).getByRole('button', { name: 'Delete' }));
    expect(await screen.findByText('Contact deleted.')).toBeTruthy();
    await waitFor(() => expect(within(table).queryByText('hello@example.com')).toBeNull());

    await user.click(
      within(table).getByRole('button', { name: 'Delete GitHub contact “example”' }),
    );
    dialog = await screen.findByRole('alertdialog');
    await user.click(within(dialog).getByRole('button', { name: 'Delete' }));
    expect((await within(dialog).findByRole('alert')).textContent).toContain(
      'This contact is still in use.',
    );
    expect(within(table).getByText('example')).toBeTruthy();
  });

  it('shows an error with a retry when a list cannot be loaded', async () => {
    const user = userEvent.setup();
    startSession();
    listFailures = 2; // the first attempt and its automatic retry
    renderAdmin('/admin/contacts');
    const error = await screen.findByRole('alert', {}, { timeout: 4000 });
    expect(error.textContent).toContain('The server had a problem.');

    await user.click(within(error).getByRole('button', { name: 'Try again' }));
    expect(await screen.findByRole('table', { name: 'Contacts' })).toBeTruthy();
  });
});
