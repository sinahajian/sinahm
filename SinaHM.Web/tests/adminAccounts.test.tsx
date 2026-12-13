// @vitest-environment jsdom
import { afterEach, beforeEach, expect, it, vi } from 'vitest';
import { cleanup, render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { createMemoryRouter, RouterProvider } from 'react-router';
import { AdminProviders } from '../src/admin/AdminApp';
import { createAdminQueryClient } from '../src/admin/api/queryClient';
import { getAccessToken, signIn, signOut } from '../src/admin/auth/session';
import { adminRoutes } from '../src/admin/routes';
import type { UserAdmin } from '../src/admin/contracts';

let users: UserAdmin[];
let queryClient: ReturnType<typeof createAdminQueryClient>;
let rejectPassword: boolean;
let calls: { method: string; path: string; body: Record<string, string> | undefined }[];
const json = (body: unknown, status = 200) =>
  new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } });
beforeEach(() => {
  users = [
    { id: 1, userName: 'admin' },
    { id: 2, userName: 'other' },
  ];
  calls = [];
  rejectPassword = false;
  HTMLDialogElement.prototype.showModal = function () {
    this.setAttribute('open', '');
  };
  HTMLDialogElement.prototype.close = function () {
    this.removeAttribute('open');
  };
  HTMLElement.prototype.scrollIntoView = vi.fn();
  signIn({
    accessToken: 'account-token',
    userName: 'admin',
    expiresAt: new Date(Date.now() + 3600000).toISOString(),
  });
  vi.stubGlobal(
    'fetch',
    vi.fn(async (input: URL, init: RequestInit = {}) => {
      expect(new Headers(init.headers).get('Authorization')).toBe('Bearer account-token');
      const path = new URL(input).pathname;
      const method = init.method ?? 'GET';
      const body = init.body ? JSON.parse(String(init.body)) : undefined;
      calls.push({ method, path, body });
      if (path === '/api/admin/users/me/password') {
        if (rejectPassword)
          return json({ errors: { CurrentPassword: ['The current password is wrong.'] } }, 400);
        return new Response(null, { status: 204 });
      }
      if (method === 'GET') return json(users);
      if (method === 'POST') {
        if (users.some((u) => u.userName === body.userName))
          return json({ detail: 'User name is already taken.' }, 409);
        users.push({ id: 3, userName: body.userName });
        return json({ id: 3 }, 201);
      }
      if (users.length === 1) return json({ detail: 'The last user cannot be deleted.' }, 409);
      users = users.filter((u) => u.id !== Number(path.split('/').pop()));
      return new Response(null, { status: 204 });
    }),
  );
});
afterEach(() => {
  cleanup();
  signOut();
  vi.unstubAllGlobals();
});
function open(path: string) {
  queryClient = createAdminQueryClient();
  const router = createMemoryRouter(adminRoutes, { initialEntries: [path] });
  render(
    <AdminProviders queryClient={queryClient}>
      <RouterProvider router={router} />
    </AdminProviders>,
  );
  return router;
}

it('creates an administrator and handles duplicate names without losing input', async () => {
  const user = userEvent.setup();
  const router = open('/admin/users/new');
  await user.type(screen.getByLabelText(/^User name/), 'admin');
  await user.type(screen.getByLabelText(/^Password/), 'New-account-password-123!');
  await user.click(screen.getByRole('button', { name: 'Create user' }));
  expect((await screen.findByRole('alert')).textContent).toContain('already taken');
  await user.clear(screen.getByLabelText(/^User name/));
  await user.type(screen.getByLabelText(/^User name/), 'new-admin');
  await user.click(screen.getByRole('button', { name: 'Create user' }));
  expect(await screen.findByText('new-admin')).toBeTruthy();
  expect(router.state.location.pathname).toBe('/admin/users');
  expect(calls.find((c) => c.method === 'POST' && c.body?.userName === 'new-admin')?.body).toEqual({
    userName: 'new-admin',
    password: 'New-account-password-123!',
  });
});

it('changes the current account password and shows backend field errors', async () => {
  const user = userEvent.setup();
  rejectPassword = true;
  const router = open('/admin/password');
  const current = screen.getByLabelText(/^Current password/);
  await user.type(current, 'wrong-password');
  await user.type(screen.getByLabelText(/^New password/), 'New-password-123!');
  await user.click(screen.getByRole('button', { name: 'Change password' }));
  await waitFor(() => expect(current.getAttribute('aria-invalid')).toBe('true'));
  rejectPassword = false;
  await user.clear(current);
  await user.type(current, 'correct-password');
  await user.click(screen.getByRole('button', { name: 'Change password' }));
  expect(await screen.findByText('Password changed.')).toBeTruthy();
  expect(router.state.location.pathname).toBe('/admin');
  expect(calls.at(-1)).toMatchObject({
    method: 'PUT',
    path: '/api/admin/users/me/password',
    body: { currentPassword: 'correct-password', newPassword: 'New-password-123!' },
  });
});

it('confirms user deletion and shows the last-account restriction', async () => {
  const user = userEvent.setup();
  users = [users[0]!];
  open('/admin/users');
  await user.click(await screen.findByRole('button', { name: 'Delete user “admin”' }));
  const dialog = await screen.findByRole('alertdialog');
  await user.click(within(dialog).getByRole('button', { name: 'Delete' }));
  expect((await within(dialog).findByRole('alert')).textContent).toContain(
    'last user cannot be deleted',
  );
  expect(getAccessToken()).toBe('account-token');
});

it('signs out after deleting the current account', async () => {
  const user = userEvent.setup();
  const router = open('/admin/users');
  await user.click(await screen.findByRole('button', { name: 'Delete user “admin”' }));
  const dialog = await screen.findByRole('alertdialog');
  expect(dialog.textContent).toContain('will sign you out');
  await user.click(within(dialog).getByRole('button', { name: 'Delete' }));
  expect(await screen.findByRole('heading', { name: 'Sign in' })).toBeTruthy();
  expect(router.state.location.pathname).toBe('/admin/login');
  expect(getAccessToken()).toBeNull();
  expect(queryClient.getQueryCache().getAll()).toHaveLength(0);
});
