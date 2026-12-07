# SEO and keywords

The public origin is **https://sinahm.de**. Set `VITE_SITE_URL` when building the frontend,
or `SITE_URL` in Docker Compose. Both default to this domain. Use the HTTPS origin without
a path, query, credentials or fragment. A domain change requires a rebuild.

## What the build provides

Every `npm run build` generates initial HTML for `/en`, `/de`, `/fa` and each language's
`/projects` page. These contain readable profile or project introductions, localized titles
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
15 localized pages. Without an API URL, the six static routes still build independently.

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

Deploy **all** of `dist/`, including localized directories, `spa.html`, media, crawler files and
hashed assets. Both nginx configurations try `/<route>/index.html` first, then use `spa.html`
for routes that React resolves at runtime. Serving the generic root HTML for every URL would
discard the static SEO work. The root page canonicalizes to `/en`; the interactive root redirect
can still honor a visitor's saved language.

TLS and DNS for `sinahm.de` must be configured on the deployment host. Redirect any alternate
host, such as `www.sinahm.de`, to the chosen canonical origin at the edge. Once deployed, inspect
the HTML source for `/de`, a real project URL, `/robots.txt` and `/sitemap.xml`. Submit the sitemap
in the site's Google Search Console account and use URL Inspection to check rendered content.
Nothing in this implementation publishes the site or configures those external services.

Routes that were not snapshotted use client-side metadata and require JavaScript for their content.
The static server cannot determine whether a database-backed ID exists; missing dynamic routes
start with the app shell and gain `noindex` after the API returns 404. Request-time rendering would
be needed for immediate HTTP 404 responses and always-current social previews on those URLs.

Automated coverage checks canonical URLs, language links, valid sitemap XML, Persian RTL,
safe HTML/JSON-LD encoding, structured data and metadata cleanup during navigation. Build-time
snapshots were also exercised against the real seeded API and PostgreSQL database.

The implementation follows Google's guidance on [JavaScript SEO](https://developers.google.com/search/docs/crawling-indexing/javascript/javascript-seo-basics),
[localized versions](https://developers.google.com/search/docs/specialty/international/localized-versions)
and [profile structured data](https://developers.google.com/search/docs/appearance/structured-data/profile-page).
