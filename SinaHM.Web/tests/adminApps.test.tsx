// @vitest-environment jsdom
import { afterEach, beforeEach, expect, it, vi } from 'vitest';
import { cleanup, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { createMemoryRouter, RouterProvider } from 'react-router';
import { AdminProviders } from '../src/admin/AdminApp';
import { createAdminQueryClient } from '../src/admin/api/queryClient';
import { signIn, signOut } from '../src/admin/auth/session';
import type { AppAdmin } from '../src/admin/contracts';
import { adminRoutes } from '../src/admin/routes';

const existing: AppAdmin = {
  id: 1,
  name: 'DeutschRoom',
  platform: 'Android',
  appIdentifier: 'com.example.deutschroom',
  latestVersionCode: 12,
  minimumSupportedVersionCode: 8,
  updateMessage: 'A new version is available.',
  storeUrl: 'https://play.google.com/store/apps/details?id=com.example.deutschroom',
};
let apps: AppAdmin[];
let requests: { method: string; path: string; body?: unknown }[];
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
  apps = [structuredClone(existing)];
  requests = [];
  signIn({
    accessToken: 'test-token',
    userName: 'admin',
    expiresAt: new Date(Date.now() + 3600000).toISOString(),
  });
  vi.stubGlobal(
    'fetch',
    vi.fn(async (input: URL, init: RequestInit = {}) => {
      const method = init.method ?? 'GET';
      const path = new URL(input).pathname.replace('/api/admin/', '');
      const body = init.body ? JSON.parse(String(init.body)) : undefined;
      requests.push({ method, path, body });
      const id = Number(path.split('/')[1]);
      if (method === 'POST') {
        if (body.latestVersionCode < body.minimumSupportedVersionCode)
          return json(
            {
              detail: 'Validation failed.',
              errors: { LatestVersionCode: ['Latest must be at least minimum supported.'] },
            },
            400,
          );
        const created = { ...body, id: 2 };
        apps.push(created);
        return json(created, 201);
      }
      if (method === 'PUT') {
        apps = apps.map((app) => (app.id === id ? { ...body, id } : app));
        return json({ ...body, id });
      }
      if (method === 'DELETE') {
        apps = apps.filter((app) => app.id !== id);
        return new Response(null, { status: 204 });
      }
      return json(id ? apps.find((app) => app.id === id) : apps);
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

it('lists apps with their version codes', async () => {
  open('/admin/apps');
  expect(await screen.findByRole('link', { name: 'DeutschRoom' })).toBeTruthy();
  expect(screen.getByText('com.example.deutschroom')).toBeTruthy();
  expect(screen.getByText('12')).toBeTruthy();
});

it('edits an app and sends every field', async () => {
  const user = userEvent.setup();
  const router = open('/admin/apps/1');
  const latest = await screen.findByLabelText(/^Latest version code/);
  expect(
    screen.getByText(/check-update\?appIdentifier=com\.example\.deutschroom&platform=Android/),
  ).toBeTruthy();
  await user.clear(latest);
  await user.type(latest, '13');
  await user.click(screen.getByRole('button', { name: 'Save changes' }));
  await waitFor(() => expect(router.state.location.pathname).toBe('/admin/apps'));
  const { id, ...expected } = existing;
  expect(id).toBe(1);
  expect(requests.find((r) => r.method === 'PUT')).toEqual({
    method: 'PUT',
    path: 'apps/1',
    body: { ...expected, latestVersionCode: 13 },
  });
});

it('creates an iOS app and shows API validation errors next to the field', async () => {
  const user = userEvent.setup();
  const router = open('/admin/apps/new');
  await user.type(await screen.findByLabelText(/^Name/), 'DeutschRoom');
  await user.selectOptions(screen.getByLabelText(/^Platform/), 'iOS');
  await user.type(screen.getByLabelText(/^Bundle ID/), 'com.example.deutschroom');
  await user.type(screen.getByLabelText(/^Store link/), 'https://apps.apple.com/app/id1');
  const minimum = screen.getByLabelText(/^Minimum supported version code/);
  await user.clear(minimum);
  await user.type(minimum, '5');
  await user.click(screen.getByRole('button', { name: 'Create app' }));
  expect(
    (await screen.findAllByText('Latest must be at least minimum supported.')).length,
  ).toBeGreaterThan(0);

  const latest = screen.getByLabelText(/^Latest version code/);
  await user.clear(latest);
  await user.type(latest, '5');
  await user.click(screen.getByRole('button', { name: 'Create app' }));
  await waitFor(() => expect(router.state.location.pathname).toBe('/admin/apps'));
  expect(requests.filter((r) => r.method === 'POST').at(-1)?.body).toEqual({
    name: 'DeutschRoom',
    platform: 'iOS',
    appIdentifier: 'com.example.deutschroom',
    latestVersionCode: 5,
    minimumSupportedVersionCode: 5,
    updateMessage: '',
    storeUrl: 'https://apps.apple.com/app/id1',
  });
});

it('deletes an app after confirmation', async () => {
  const user = userEvent.setup();
  open('/admin/apps');
  await user.click(await screen.findByRole('button', { name: 'Delete Android app “DeutschRoom”' }));
  await user.click(screen.getByRole('button', { name: 'Delete' }));
  await waitFor(() =>
    expect(requests).toContainEqual({ method: 'DELETE', path: 'apps/1', body: undefined }),
  );
  expect(await screen.findByText('No apps yet.')).toBeTruthy();
});
