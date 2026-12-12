import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import { createMemoryRouter, RouterProvider } from 'react-router';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { LoginPage } from './LoginPage';

/** Signed out: /api/me answers 401; /api/links answers with `links` when given. */
function renderAt(url: string, links?: { zlapiUrl: string | null }) {
  vi.stubGlobal(
    'fetch',
    vi.fn((input: RequestInfo | URL) =>
      Promise.resolve(
        links && String(input).endsWith('/api/links') ? Response.json(links) : new Response(null, { status: 401 }),
      ),
    ),
  );
  const router = createMemoryRouter([{ path: '/login', element: <LoginPage /> }], { initialEntries: [url] });
  render(
    <QueryClientProvider client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}>
      <RouterProvider router={router} />
    </QueryClientProvider>,
  );
}

afterEach(() => vi.unstubAllGlobals());

describe('LoginPage', () => {
  it('starts the Suunto sign-in in a popup window', () => {
    const open = vi.spyOn(window, 'open').mockImplementation(() => ({ closed: false } as Window));

    renderAt('/login');
    screen.getByRole('button', { name: /sign in with suunto/i }).click();

    expect(open).toHaveBeenCalledWith('/auth/login', 'suunto-login', 'width=520,height=720');
  });

  it('starts the Google sign-in in a popup window', () => {
    const open = vi.spyOn(window, 'open').mockImplementation(() => ({ closed: false } as Window));

    renderAt('/login');
    screen.getByRole('button', { name: /sign in with google/i }).click();

    expect(open).toHaveBeenCalledWith('/auth/google', 'google-login', 'width=520,height=720');
  });

  it('links to zlAPI in a new tab', async () => {
    renderAt('/login', { zlapiUrl: 'https://zlapi.onrender.com/' });

    const link = await screen.findByRole('link', { name: /zlAPI/ });
    expect(link).toHaveAttribute('href', 'https://zlapi.onrender.com/');
    expect(link).toHaveAttribute('target', '_blank');
    expect(link).toHaveAttribute('rel', 'noopener noreferrer');
  });

  it('hides the zlAPI link when it is not configured', async () => {
    renderAt('/login', { zlapiUrl: null });
    await screen.findByRole('button', { name: /sign in with suunto/i });
    expect(screen.queryByRole('link', { name: /zlAPI/ })).toBeNull();
  });

  it('explains a denied consent', () => {
    renderAt('/login?error=access_denied');
    expect(screen.getByRole('alert')).toHaveTextContent(/access was not approved/i);
  });
});
