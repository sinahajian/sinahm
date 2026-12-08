# SEO and keywords

The public origin is **https://sinahm.de**. Set `VITE_SITE_URL` when building the frontend,
or `SITE_URL` in Docker Compose. Both default to this domain. Use the HTTPS origin without
a path, query, credentials or fragment. A domain change requires a rebuild.

## What the build provides

Every `npm run build` generates initial HTML for `/en`, `/de`, `/fa` and each language's
`/projects`, `/resume` and `/books` pages. These contain readable profile or project introductions, localized titles
and descriptions, canonical URLs, reciprocal `hreflang` links, an English `x-default`,
Open Graph and Twitter metadata. Homepages contain `ProfilePage`/`Person` JSON-LD.
The portrait is the default social image. `robots.txt` points to the generated `sitemap.xml`.

React replaces the initial content with the interactive site and updates metadata as visitors
navigate. A single `Seo` component removes the preceding route's metadata, including generated
tags, before adding the current tags. Project filters and anchors share the unfiltered canonical
URL. Missing pages receive `noindex, follow` after the API or router identifies them.

The initial HTML is served identically to visitors and crawlers. It is not a second CMS:
the normal build has a short editorial introduction, while the API snapshot below reads
published content for complete profile summaries and case studies. Do not copy test fixtures
into either path.

## Build snapshots of published content

Start the API with its seeded PostgreSQL database, then from `SinaHM.Web` run:

```sh
SEO_API_BASE_URL=http://localhost:5062/api npm run build
```

This reads only public endpoints. It adds published projects and custom sections in all three
languages to the HTML output and sitemap; homepage snapshots also contain profile, work and
education text. Project pages use `CreativeWork` structured data with their actual technologies.
There are no guessed project IDs or invented case-study URLs. With the résumé seed, this produces
18 localized pages. Without an API URL, the twelve static routes still build independently.

An explicitly configured but unavailable API fails the build. Enable English, German and Persian
content before using snapshots. Rebuild and deploy after changing, hiding or deleting content so
the initial HTML, social previews and sitemap match the API. JavaScript still fetches live content.

Docker forwards the optional root `SEO_API_BASE_URL` to the build. Use an API URL reachable from
the build container, for example an existing public deployment. The Compose `api` service is not
running during the first image build, and `localhost` inside a build container is not the host.
Leave this variable empty for the first deployment; build snapshots once the API is reachable.

## Read the code in this order

1. `src/seo/content.ts`: concise search copy and confirmed professional topics in three languages.
2. `src/seo/metadata.ts`: pure functions for canonical URLs, language links and structured data.
3. `src/components/Seo.tsx`: applies those values to the browser's document head.
4. `src/seo/render.ts`: escapes content and creates static HTML and XML from the same metadata.
5. `scripts/generate-seo.mjs`: public API reads and output files. It does not own metadata rules.

Résumé content in the database remains editable through the admin API. Update editorial search
copy when the professional focus or location changes. Keep descriptions short, specific and
consistent with visible content. The renderer never executes HTML supplied by the API.

## Keyword focus

| Page / language       | Main phrases                                                        | Supporting topics                                        |
| --------------------- | ------------------------------------------------------------------- | -------------------------------------------------------- |
| German profile        | Sina Hajianmanesh, .NET Entwickler Köln, C# Softwareentwickler Köln | ASP.NET Core, Backend-Entwicklung, Web-APIs              |
| English profile       | Sina Hajianmanesh, .NET developer Cologne, C# software engineer     | backend development, ASP.NET Core, software architecture |
| Persian profile       | سینا حاجیان‌منش، توسعه‌دهنده دات‌نت در کلن، برنامه‌نویس C#          | توسعه بک‌اند، ASP.NET Core، طراحی نرم‌افزار              |
| Berger project        | multilingual ASP.NET Core platform, mehrsprachige Lernplattform     | Razor Pages, PostgreSQL, Docker, role-based access       |
| Skills and experience | C#, .NET, SQL Server, PostgreSQL, Docker                            | Microservices, SOLID, Domain-Driven Design, Clean Code   |

These are content targets based on the résumé, not measured search-volume results. Use the
terms naturally in titles, summaries, headings and project descriptions. No hidden keyword lists
or repeated city pages are generated. Google does not use a `meta keywords` tag, so the project
focuses on useful visible text instead. See [Google's supported metadata](https://developers.google.com/search/docs/crawling-indexing/special-tags).

## Hosting and verification

Deploy **all** of `dist/`, including localized directories, `spa.html`, `404.html`, media, crawler
files and hashed assets. Both nginx configurations try `/<route>/index.html` first, then use
`spa.html`, but **only for real app routes** (`/en|de|fa`, `/projects`, `/projects/<number>`,
`/resume`, `/books`, `/sections/<slug>`). Any other URL gets HTTP 404 with the `noindex`
`404.html`, so crawlers never index junk URLs as copies of the home page. `/` answers with a
302 to `/en`, `/de` or `/fa` based on the browser's `Accept-Language` (crawlers get `/en`, the
`x-default`); `dist/index.html` stays as a fallback for hosts without that redirect.

The Docker nginx also sends a Content-Security-Policy that allows no inline scripts. That is why
the theme script lives in `public/theme-init.js` instead of `index.html`; keep it that way.

TLS and DNS for `sinahm.de` must be configured on the deployment host. Redirect any alternate
host, such as `www.sinahm.de`, to the chosen canonical origin at the edge. Once deployed, inspect
the HTML source for `/de`, a real project URL, `/robots.txt` and `/sitemap.xml`. Submit the sitemap
in the site's Google Search Console account and use URL Inspection to check rendered content.
Nothing in this implementation publishes the site or configures those external services.

Routes that were not snapshotted use client-side metadata and require JavaScript for their content.
The static server cannot determine whether a database-backed ID exists; a missing
`/projects/<number>` or `/sections/<slug>` starts with the app shell and gains `noindex` after the
API returns 404. Request-time rendering would be needed for an immediate HTTP 404 on those URLs.

Automated coverage checks canonical URLs, language links, valid sitemap XML, Persian RTL,
safe HTML/JSON-LD encoding, structured data and metadata cleanup during navigation. Build-time
snapshots were also exercised against the real seeded API and PostgreSQL database.

The implementation follows Google's guidance on [JavaScript SEO](https://developers.google.com/search/docs/crawling-indexing/javascript/javascript-seo-basics),
[localized versions](https://developers.google.com/search/docs/specialty/international/localized-versions)
and [profile structured data](https://developers.google.com/search/docs/appearance/structured-data/profile-page).

## AI search (GEO / AEO)

Generative Engine Optimization (GEO) and Answer Engine Optimization (AEO) describe making
public content understandable and discoverable in AI answers. The existing localized HTML,
canonical links, descriptive text and JSON-LD remain the foundation. Standalone project
JSON-LD includes the author's stable identity, profile URL and confirmed social profiles.

With `SEO_API_BASE_URL`, the home and résumé HTML contain the full résumé (experience with
bullets, projects, education, grouped skills, certificates, spoken languages, contact links and
the PDF link when `ResumeUrl` is set), so crawlers that never run JavaScript still read it. Person
JSON-LD states the location (Köln, NRW, DE), spoken languages, current employer, universities
(`alumniOf`), certificates (`hasCredential`) and the Persian spelling of the name
(`alternateName`). Every profile page also names its `WebSite`. Location and languages live in
`identity` in `src/seo/content.ts`; update them there if they change.

Every build also generates `/llms.txt`: an English **Facts** block (name, role, location,
experience, education, skills, certificates, languages, contacts, résumé links) that AI assistants
can quote, followed by a navigation guide derived from the same public routes as the sitemap.
The sitemap's `<lastmod>` is the build date, which is accurate because the publishing workflow
rebuilds after every content change. Published project and
custom-section URLs appear when `SEO_API_BASE_URL` snapshots those pages. Hidden or deleted
content disappears after a fresh snapshot build and deployment. The HTML head and a
robots.txt comment point to the guide. It is an optional proposed convention, not a
ranking guarantee, and does not replace readable HTML or a sitemap.

The wildcard robots.txt policy already allows public-page crawling, including OAI-SearchBot,
while excluding `/api/`. This change does not alter training-crawler permissions.
Check that the deployment's CDN, firewall and bot protection also permit search crawling;
robots.txt cannot override a blocked HTTP request. After deployment, verify `/llms.txt`,
`/robots.txt`, the sitemap and the source of a real project page without JavaScript.
Rebuild snapshots after content changes so AI tools do not receive outdated summaries.

References: [Google's AI search guidance](https://developers.google.com/search/docs/fundamentals/ai-optimization-guide),
[OpenAI crawler controls](https://developers.openai.com/api/docs/bots), and
[the llms.txt proposal](https://llmstxt.org/). No implementation guarantees a citation or ranking.

## Automatic rebuilds after admin edits

The optional content publishing pipeline rebuilds these artifacts from the public API and
replaces the web container after successful checks. See [automatic SEO publishing](../../docs/AUTOMATIC-SEO.md)
for the outbox, GitHub Actions workflow, one-time secrets and deployment setup.
