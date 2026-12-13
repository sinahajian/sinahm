# SinaHM.Web

A React portfolio for Sina Manesh, connected to the existing `Presentation.Api` project. The frontend is a static application; the current .NET projects continue to own content, validation, authentication, and persistence.

## Start here

Requirements: Node.js 22.13+ (22.x) or 24+, matching the lint tooling, npm, and the existing API with its PostgreSQL database configured.

From this directory:

```sh
npm ci
cp .env.example .env.local
npm run dev
```

Open **http://127.0.0.1:5173**. Start the API separately from the solution directory:

```sh
dotnet run --project Presentation.Api --launch-profile http
```

The Vite development proxy sends `/api` requests to `http://localhost:5062`, matching `Presentation.Api/Properties/launchSettings.json`. Configure the existing API's connection string and authentication settings through its normal configuration or user-secrets mechanism. The frontend contains no database credentials or tokens.

The content editor lives at **http://127.0.0.1:5173/admin**. Sign in with the API's admin account (`AdminSeed` in the API's user-secrets creates the first one). It is a separate, lazily loaded app: visitors never download it. See [the admin guide](docs/ADMIN.md).

If the API is unavailable, the site shows retry actions. Missing content shows empty states. Production code never substitutes invented projects, work history, statistics, or contact details. Test fixtures live exclusively under `tests/`.

### Validation

```sh
npm run typecheck
npm run lint
npm run format:check
npm test
npm run build
```

### Configuration

| Variable             | Purpose                                                               | Default                 |
| -------------------- | --------------------------------------------------------------------- | ----------------------- |
| `VITE_API_BASE_URL`  | Public API prefix, including `/api`                                   | `/api`                  |
| `VITE_SITE_URL`      | Public canonical origin for search and sharing                        | `https://sinahm.de`     |
| `SEO_API_BASE_URL`   | Optional public API snapshot at build time, including `/api`          | unset                   |
| `API_PROXY_TARGET`   | Development proxy destination                                         | `http://localhost:5062` |
| `API_PROXY_INSECURE` | Accept a local self-signed HTTPS certificate in the development proxy | `false`                 |

For the API's HTTPS launch profile, set `API_PROXY_TARGET=https://localhost:7092`. Prefer a trusted development certificate. `API_PROXY_INSECURE=true` is an explicit local-only option; it has no effect on a production build. Use the HTTPS profile if your API redirects HTTP requests to HTTPS.

`VITE_*` values are public and embedded at build time. They must never contain secrets. A production API on another origin must allow the frontend's origin through its own CORS configuration. Same-origin `/api` hosting avoids this requirement.

The launcher in `scripts/run.mjs` supports this repository's `C#` directory: it runs Vite and Vitest through a temporary symlink when the project path contains `#` or `?`. Your source and `dist/` remain in this directory. The symlink is removed on exit. Use the npm scripts rather than invoking Vite directly in such a path.

## Build and check

```sh
npm run typecheck
npm test
npm run format:check
npm run build
npm run preview
```

`npm run build` produces `dist/`, containing HTML, CSS, JavaScript, and self-hosted fonts. No Node.js server is required in production. `npm run preview` is a local build preview; it does not start the .NET API or provide a production reverse proxy. For API content in a separate preview server, build with an appropriate public API URL and configure CORS, or use one of the same-origin hosting options below.

Routes are `/en`, `/de`, `/fa`, `/:lang/projects`, `/:lang/projects/:id`, and `/:lang/sections/:slug`. Serve the generated `/<route>/index.html` when available and fall back to `spa.html` for dynamic frontend routes. API routes must keep their actual HTTP status and JSON responses.

## What is included

- Responsive graphite-and-blue design: a name-first hero with portrait, project cards, a career timeline, and a printable `/resume` page (view, print or download the PDF).
- Project search and category filters, dedicated case studies, expandable skill details, research, education, certifications, spoken languages, and backend-defined custom sections.
- English, German, and Persian UI dictionaries, with Persian RTL and a local Persian font.
- Dark/light theme and lightweight mode, saved locally when storage is available.
- Language-aware query caching, cancellation, timeouts, loading skeletons, retry actions, and empty states.
- A React Flow explorer loaded only on demand; lightweight mode keeps the equivalent list of project relationships.
- Route code splitting, lazy content images, reduced-motion support, keyboard navigation, focus handling, and per-route metadata.
- Localized static HTML, canonical and language links, social metadata, structured data, robots and sitemap files. Optional API snapshots add published case studies and custom sections.

Start with [the architecture guide](docs/ARCHITECTURE.md) for a junior-friendly walkthrough. [The API map](docs/API.md) lists the exact contracts, data limitations, and content authoring conventions.

[SEO and keywords](docs/SEO.md) explains the `sinahm.de` configuration, multilingual search copy and snapshot workflow. The backend's [résumé seed guide](../docs/RESUME-SEED.md) explains how to populate a new portfolio.

## Static deployment

### Nginx

1. Run `npm ci` and `npm run build` in the build environment.
2. Deploy the contents of `dist/` to your static document root.
3. Adapt [deploy/nginx.conf.example](deploy/nginx.conf.example) to your host and API port.
4. Configure HTTPS and the .NET host's forwarded-header settings for your actual reverse proxy.

The example preserves `/api` routing, caches hashed assets, and handles frontend route refreshes. The API and any media URLs must be reachable independently of the frontend build.

### Existing ASP.NET Core host

Copy the contents of `dist/` into `Presentation.Api/wwwroot` as part of deployment, then enable static file serving in `Program.cs`. A focused integration example is in [deploy/aspnet-hosting.md](deploy/aspnet-hosting.md). It documents the exact changes; the existing backend was not silently changed to host the UI.

## Verification

The automated tests use explicit test-only API responses and cover language requests and fallback, RTL, theme persistence, project filtering, detail routes, custom sections, compact navigation, lightweight mode, failures, empty states, URL safety, cancellation, and overlapping employment dates.

The frontend production build and .NET solution build were verified. Five PostgreSQL checks cover seed relationships, repeat startup, preservation of existing content, rollback and concurrency. The SEO build was exercised against the real seeded API and produced 15 localized pages. Frontend tests also cover search metadata, JSON-LD encoding and sitemap XML. Browser-based visual inspection was unavailable because the browser connection was offline; DOM tests do not establish visual fidelity at individual viewport sizes.

Before publishing, check the rendered layout at 375px, 768px, and 1440px in both themes and Persian, using your real content. Use an API snapshot build for project-specific social previews, and rebuild after content changes. See [the SEO guide](docs/SEO.md) for the limits of static snapshots and dynamic 404 handling.
