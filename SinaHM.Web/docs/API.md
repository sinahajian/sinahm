# Existing API integration

The source of truth is `Presentation.Api/Endpoints/PublicEndpoints.cs` and the response records under `Contracts/`. ASP.NET Core's default camelCase JSON names are represented in `src/types/contracts.ts`. `DateOnly` values remain ISO date strings; the browser formats them without shifting dates across time zones.

| Public endpoint                          | Frontend use                                                   |
| ---------------------------------------- | -------------------------------------------------------------- |
| `GET /api/profile/?lang=…`               | Hero, biography, location, availability, photo, CV             |
| `GET /api/projects/?lang=…`              | Selected projects, project directory, verified completed count |
| `GET /api/projects/{id}?lang=…`          | Case studies, technology tags, repository/demo links, graph    |
| `GET /api/skills?lang=…`                 | Categorized expandable skill tree                              |
| `GET /api/work-experiences?lang=…`       | Career timeline and recorded employment duration               |
| `GET /api/researches?lang=…`             | Research cards, publication links, published research count    |
| `GET /api/educations?lang=…`             | Academic history                                               |
| `GET /api/certifications?lang=…`         | Certificates, expiry state, credential links                   |
| `GET /api/languages`                     | Spoken languages and proficiency                               |
| `GET /api/contacts`                      | Available email, phone, and social links                       |
| `GET /api/custom-sections/?lang=…`       | Additional homepage sections and `showInDock` footer links     |
| `GET /api/custom-sections/{slug}?lang=…` | Custom section pages and items                                 |
| `GET /api/supported-languages`           | Enabled content languages and default fallback                 |

The shorter profile endpoints are not needed because the full profile supplies their fields. Admin and authentication endpoints are outside this public portfolio's scope.

## Loading and caching

Queries stay fresh for five minutes and are retained for thirty minutes. Failed network/server requests retry once; client errors do not. Requests time out after twelve seconds and are cancelled when their query is cancelled. Errors show a retry action rather than fake content. Missing profile, project, and custom-section detail responses (`404`) are represented explicitly as `null`.

The list DTO has no technologies or external links. Visible project cards therefore request the existing detail endpoint, and TanStack Query caches those results for the detail page and architecture view. The frontend does not issue detail requests for every project before first paint. A future enriched list DTO or batch endpoint could reduce this request count for large portfolios.

## Content authoring

- Populate the main profile, its translations, and the supported-language records through the existing backend. User-supplied identity and the requested headline are the only static identity fallbacks.
- Create skill-tree roots for Backend Development, Frontend Development, Databases, Software Architecture, DevOps, Testing, and Artificial Intelligence as appropriate. Only published data appears; additional categories are supported without a frontend redesign.
- Mark featured projects with `IsFeatured`. If none are featured, the homepage displays the first four visible projects in the API's order.
- Store real project images, CV URLs, and contact URLs. Use absolute HTTP(S) URLs or paths relative to the API origin. Host those files at the referenced location; this application does not implement uploads.
- Use `TechnologySkillIds` and `ArchitectureSkillIds` in existing save requests to populate the graph. Connections indicate association with a project, not an asserted runtime architecture.
- Add custom sections and items in the backend; the frontend discovers them from the public endpoints. `ShowInDock` adds a footer navigation link.

## Missing or intentionally undisplayed data

| Requested feature                      | Existing contract limit                             | Current behavior                                                                   |
| -------------------------------------- | --------------------------------------------------- | ---------------------------------------------------------------------------------- |
| Scale of previous systems              | No users, traffic, throughput, or capacity fields   | Omitted                                                                            |
| Performance metrics                    | No benchmark values, units, dates, or evidence      | Omitted                                                                            |
| Problem, solution, challenges, results | No dedicated project fields                         | Display `Overview`, `Description`, and `MyResponsibilities` under their own labels |
| Runtime architecture topology          | Only technology and architecture skill associations | Graph those recorded associations; do not invent services or edges                 |
| Project list technologies/links        | Available only in project details                   | Fetch details as cards enter the viewport                                          |
| Content file uploads                   | No upload endpoint in public API                    | Display supplied image/CV URLs only                                                |

No backend entity, endpoint, or database change was made for these limitations. If those fields are added later, extend the existing contracts and TypeScript types together. The public UI contains no mock server; fixtures are isolated to automated tests.
