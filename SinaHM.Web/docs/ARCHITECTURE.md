# Understanding the frontend

The application has a straightforward dependency direction:

```text
Route page → feature component → query hook → typed service → HTTP client → existing .NET API
```

The browser does not access repositories or the database. Those responsibilities remain in the existing Domain, Application, Data, Infrastructure, and Presentation.Api projects.

## Follow one request

To understand a project case study, read these files in order:

1. `src/app/AppRoutes.tsx` maps `/:lang/projects/:id` to a lazy-loaded page.
2. `src/pages/ProjectPage.tsx` reads the route ID and calls `useProject(id)`.
3. `src/hooks/usePortfolio.ts` gets the active content language and invokes the query.
4. `src/services/portfolio.ts` defines the endpoint and the cache key: `['project', id, language]`.
5. `src/services/client.ts` performs the request, forwards cancellation, and distinguishes missing content from failed requests.
6. `src/types/contracts.ts` describes the response, matching `Contracts/Projects/ProjectDetailsDto.cs`.
7. The page renders reusable UI components and only those case-study sections for which data exists.

TanStack Query shares a cached response between components. A project card, detail page, and architecture view therefore use the same project query instead of maintaining separate copies of the response.

## Where things belong

| Directory     | Responsibility                                                        |
| ------------- | --------------------------------------------------------------------- |
| `admin/`      | The separate admin app at `/admin` (see [ADMIN.md](ADMIN.md))         |
| `app/`        | Route composition and shared query configuration                      |
| `pages/`      | One component for each route                                          |
| `layouts/`    | Header, outlet, footer, and route loading composition                 |
| `components/` | Reusable presentation elements and site-wide navigation               |
| `features/`   | Portfolio-specific sections grouped by subject                        |
| `hooks/`      | Query integration, preferences, and viewport observation              |
| `services/`   | API configuration, HTTP behavior, typed endpoints, and query keys     |
| `types/`      | Public response contracts; no React imports                           |
| `i18n/`       | One static dictionary per language and locale selection               |
| `seo/`        | Shared search copy, metadata rules and build-time HTML/XML rendering  |
| `styles/`     | Theme tokens and styles grouped by subject; responsive overrides last |
| `utils/`      | Small, independently testable functions                               |
| `tests/`      | Test-only fixtures, unit tests, and DOM interaction tests             |
| `scripts/`    | Development tooling, including the path compatibility launcher        |

`components/ui.ts` only re-exports shared UI components. Their implementations live in clearly named files. Feature components do not call `fetch` directly. Tests never become fallback data for the real site.

## Applying SOLID practically

- **Single responsibility:** HTTP requests, caching, formatting, metric calculation, and rendering are kept in distinct modules. A visual card does not decide how employment duration is calculated.
- **Open for extension:** new custom sections render through existing contracts and routes. Adding a section in the backend does not require adding a frontend route or changing the homepage's composition.
- **Consistent contracts:** components receive the smallest useful shape. A list card accepts `ProjectSummary`; the case study accepts the full `Project`. Shared components keep predictable props and behavior.
- **Dependency boundaries:** UI code depends on typed queries and props, while the HTTP client owns network details. Tests replace responses at the fetch boundary and exercise the real routing, hooks, and components.
- **Composition:** React components and hooks are composed directly. There is no artificial inheritance hierarchy, service locator, or duplicate frontend repository layer.

SOLID is a tool for understandable changes, not a reason to create a class or interface for every function. Prefer a plainly named function until a real variation needs another abstraction.

## Common changes

**Change colors:** edit the dark and light tokens in `styles/base.css`. Use the tokens in components so both themes continue to work.

**Change a UI label:** change the same key in `i18n/en.ts`, `de.ts`, and `fa.ts`. TypeScript catches missing dictionary keys. These labels are separate from translated content stored in the API.

**Add an API field:** update the backend contract intentionally, then update the matching TypeScript type and the component that displays it. Add a test when behavior changes. Do not silently reinterpret an existing field.

**Add a new route:** put its component in `pages/`, add a lazy import and route in `AppRoutes.tsx`, and use `Seo` plus a meaningful page heading.

**Change search metadata:** edit `seo/content.ts` for editorial titles and descriptions. `seo/metadata.ts` builds the same metadata for the browser and static HTML. Follow [the SEO guide](SEO.md) when adding routes to the sitemap or building from published API content.

**Add a skill category:** author a root node in the existing skill tree and put skills below it. Known category names receive translated labels and a matching icon; unknown root categories keep their published names.

## Decisions that protect correctness

- The selected URL language controls static labels. `/api/supported-languages` controls which content language may be requested. If German UI is selected but German content is disabled, content uses the enabled default language.
- Query keys contain the content language. Switching languages cannot accidentally reuse a different translation.
- Employment duration merges overlapping intervals and ignores gaps. Current roles end at today, never in the future. Unknown statistics are omitted.
- Case-study text is rendered as plain text with line breaks; arbitrary HTML is not executed. Links and image URLs allow only appropriate protocols.
- The hero shows the owner's name as the page heading, never a slogan. `/resume` renders the same published data as a printable document; its PDF link appears only when a résumé file is published. Project graphs display only the project's recorded technology and architecture associations; they do not infer microservices or runtime traffic.
- Optional images have graceful fallbacks. Missing project covers use decorative CSS artwork, not invented screenshots.
- Dark/light preferences and lightweight mode work without requiring local storage to be available. Motion respects the operating system's reduced-motion preference.

## Keeping changes readable

Use descriptive names, explicit imports, and small components. Extract a component when it has a distinct responsibility or repeated behavior, not simply because a file reaches an arbitrary line count. Keep comments focused on the reason for a decision. Run `npm run format`, `npm test`, and `npm run build` before submitting a change.
