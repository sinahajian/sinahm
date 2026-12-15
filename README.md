# SinaHM – personal portfolio

A multi-language portfolio website.

- **Visitors** can read everything (profile, projects, skills, …) in English, German or Persian.
- **The owner** logs in and edits everything through the admin API.

| Part     | Technology                                             |
| -------- | ------------------------------------------------------ |
| Backend  | .NET 11, ASP.NET Core minimal API, EF Core, PostgreSQL |
| Frontend | React 19, TypeScript, Vite (`SinaHM.Web`)              |
| Hosting  | Docker Compose (PostgreSQL + API + nginx)              |

---

## 1. Run it

### With Docker (everything at once)

```bash
# then fill in the passwords and JWT_KEY
docker compose up -d --build
```

Open http://localhost:8080. The database tables are created automatically.

### Without Docker (for development)

You need a local PostgreSQL. Its connection string is in `Presentation.Api/appsettings.Development.json`.

```bash
# once: secrets for development (stored outside the project, never committed)
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)" --project Presentation.Api
dotnet user-secrets set "AdminSeed:UserName" "admin" --project Presentation.Api
dotnet user-secrets set "AdminSeed:Password" "<your password>" --project Presentation.Api

dotnet ef database update -p Data -s Presentation.Api   # create the tables
dotnet run --project Presentation.Api                    # API on http://localhost:5062

cd SinaHM.Web && npm install && npm run dev             # website on http://127.0.0.1:5173
```

---

## 2. The big picture (Clean Architecture)

The backend is split into layers. **Arrows show "knows about".** Inner layers (right) never know outer layers (left).

```
Presentation.Api ──► Infrastructure ──► Application ──► Domain
   (HTTP, startup)   (BCrypt, JWT)      (use cases)  └─► Contracts
        │
        └──────────► Data ─────────────────────────────► Domain
                     (EF Core, PostgreSQL)
```

| Project              | What lives here                                                                                                                                      | Depends on        |
| -------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------- |
| **Domain**           | Entities (`Project`, `Skill`, …), their translations, enums, and the repository _interfaces_. Pure C#, no database code.                             | nothing           |
| **Contracts**        | DTOs: the exact JSON the API sends (`ProjectDetailsDto`) and receives (`SaveProjectRequest`). The frontend's `src/types/contracts.ts` mirrors these. | nothing           |
| **Application**      | The use cases. Every action is one **query** (read) or one **command** (write) with its handler. Validation and entity → DTO mapping also live here. | Domain, Contracts |
| **Data**             | EF Core + PostgreSQL: the `DbContext`, table configurations, migrations and the repository _implementations_.                                        | Domain            |
| **Infrastructure**   | Things from outside: BCrypt password hashing and JWT creation.                                                                                       | Application       |
| **Presentation.Api** | HTTP endpoints, JWT checking, error responses, startup. It only connects everything; no business logic.                                              | all               |

**Why?** You can understand (and test) the rules of the site without a database or a web server,
and you can swap PostgreSQL or the hashing library without touching the use cases.

---

## 3. What happens on a request

**Example: a visitor opens `GET /api/projects/7?lang=fa`**

1. `Presentation.Api/Endpoints/PublicEndpoints.cs` receives it and creates `GetProjectDetailsQuery(7, "fa")`.
2. `GetProjectDetailsQueryHandler` (Application) asks `IProjectRepository` for project 7.
3. `ProjectRepository` (Data) loads it from PostgreSQL with **only** the Persian and the default-language translations.
4. The handler maps the entity to `ProjectDetailsDto`, picking the Persian text (or the default language if Persian is missing).
5. The endpoint returns it as JSON. Not found or hidden → `404`.

**Example: the owner sends `PUT /api/admin/projects/7`**

1. The endpoint is under `/api/admin`, so a valid JWT is required (otherwise `401`).
2. It creates `UpdateProjectCommand(7, request)`.
3. The handler loads the project, and `ProjectWriter` **validates** the request and copies it onto the entity.
   Any problem → `ValidationException` → `400` with a message per field.
4. `IUnitOfWork.SaveChangesAsync()` saves everything in one go → `204`.

---

## 4. Key ideas (read this once)

### Queries and commands (CQRS)

- **Query** = only reads. `IQuery<TResult>` + `IQueryHandler`. Public, no login – except the admin queries (`GetAdmin…`), see below.
- **Command** = changes data. `ICommand` + `ICommandHandler`. Needs login.
- One file per action: `Features/Projects/Queries/GetProjectDetailsQuery.cs` contains the query _and_ its handler.
- Handlers are found and registered automatically by `services.AddApplication()`.

### Translations

- Texts are not stored on the entity. They live in translation rows: `Project` → `ProjectTranslation`, one row per language.
- `SupportedLanguage` lists the site languages. **Exactly one is the default**: every visitor falls back to it.
- Visitors only get **enabled** languages. To remove a language, disable it (`IsEnabled = false`);
  deleting is blocked while it still has translations.
- One rule decides which translations are loaded: `Data/Repositories/TranslationFilter.cs`.
- `entity.GetTranslation("fa")` picks the right row (Persian → default → any).

### Sorting and hiding

Entities that inherit `SortableEntity` have `DisplayOrder` (lower = first) and `IsVisible` (false = hidden from visitors, kept in the database).

### Writers

Create and Update of an entity share one _writer_ (e.g. `ProjectWriter`). It validates the request **before** changing anything,
then copies the values onto the entity. So both actions always follow the same rules.

### Admin reads

`GET /api/admin/{things}` and `GET /api/admin/{things}/{id}` return what the owner edits: hidden items too,
every translation (also of disabled languages) and the stored values without fallbacks.
Each response is the save request plus `id` (`ProjectAdminDto : SaveProjectRequest`), so a GET body sent
back to `PUT` unchanged changes nothing. That matters: an update replaces translations and skill lists
with exactly what the request contains, so anything a read left out would be deleted by the next save.

### Errors

Handlers throw `NotFoundException`, `ValidationException`, `ConflictException` or `UnauthorizedException`.
`Presentation.Api/Setup/AppExceptionHandler.cs` turns them into `404`, `400`, `409` and `401` JSON responses.

---

## 5. Where is what

```
Domain/
  Common/            BaseEntity, SortableEntity, TranslationEntity, ITranslatable
  Entities/          Project, Skill, Profile, SupportedLanguage, User, …
  Translations/      ProjectTranslation, SkillTranslation, …
  Enums/             ProjectStatus, SkillLevel, …
  Interfaces/        IUnitOfWork + Repositories/ (IProjectRepository, …)

Contracts/<Feature>/ ProjectDetailsDto, SaveProjectRequest, …

Application/
  Abstractions/      Messaging (IQuery, ICommand, …) and Authentication (IPasswordHasher, ITokenGenerator)
  Common/            Exceptions, Validation, Writing (writers, TranslationService)
  Features/<Feature>/Queries/   one file per read action
  Features/<Feature>/Commands/  one file per write action + the feature's Writer
  Mappings/          entity → DTO

Data/
  SinaHMDbContext.cs  the tables
  Configurations/     keys, indexes and delete rules per table
  Repositories/       repository implementations + TranslationFilter
  Seeding/            initial resume content and its atomic startup seed
  Migrations/         generated by EF Core – don't edit by hand

Infrastructure/
  Security/           BCryptPasswordHasher
  Authentication/     JwtTokenGenerator, JwtOptions

Presentation.Api/
  Program.cs          startup, in reading order
  Endpoints/          PublicEndpoints (queries), AdminEndpoints (admin reads + commands), AuthEndpoints (login)
  Setup/              JWT, rate limit, error handling, first admin, Docker helpers

SinaHM.Web/src/
  pages/              one component per route
  features/           page sections (projects, skills, resume, …)
  components/         small shared UI pieces
  services/           API calls (portfolio.ts) – the only place that talks to the backend
  types/contracts.ts  TypeScript copy of the C# DTOs
  i18n/               UI texts in en / de / fa
```

---

## 6. API overview

|       | Route                                                                                                                                                                                                                                                                                                 | Login   |
| ----- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------- |
| Read  | `GET /api/profile`, `/api/projects`, `/api/projects/{id}`, `/api/skills`, `/api/work-experiences`, `/api/educations`, `/api/certifications`, `/api/researches`, `/api/languages`, `/api/contacts`, `/api/custom-sections`, `/api/custom-sections/{slug}`, `/api/supported-languages` – add `?lang=fa` | no      |
| Login | `POST /api/auth/login` → JWT (max 5 tries per minute)                                                                                                                                                                                                                                                 | no      |
| Edit  | `GET /api/admin/{things}`, `GET /api/admin/{things}/{id}` – hidden items and all translations, in the save request's shape                                                                                                                                                                            | **yes** |
| Write | `POST /api/admin/{things}`, `PUT /api/admin/{things}/{id}`, `DELETE /api/admin/{things}/{id}`                                                                                                                                                                                                         | **yes** |

Example requests: `Presentation.Api/Presentation.Api.http`.

---

## 7. How to add a new feature (checklist)

Say you want to add **Awards**:

1. **Domain:** `Entities/Award.cs` (inherit `SortableEntity`, implement `ITranslatable<AwardTranslation>`) and `Translations/AwardTranslation.cs`.
2. **Domain:** `Interfaces/Repositories/IAwardRepository.cs` → `public interface IAwardRepository : ITranslatableRepository<Award>;`
3. **Data:** add `DbSet<Award>` and `DbSet<AwardTranslation>` to `SinaHMDbContext`,
   `Repositories/AwardRepository.cs`, and register it in `Data/DependencyInjection.cs`.
4. **Contracts:** `Awards/AwardDto.cs` and `Awards/SaveAwardRequest.cs` (with `AwardAdminDto : SaveAwardRequest`, which adds `Id`, below the request).
5. **Application:** mappings (`ToAwardDto`, and `ToAdminDto` in `AdminMappings`), `Features/Awards/Queries/GetAwardsQuery.cs`,
   `Features/Awards/Queries/GetAdminAwardsQuery.cs` (admin list + by id),
   and `Features/Awards/Commands/` with `AwardWriter` + Create/Update/Delete commands (copy them from an existing feature).
6. **Api:** one `MapGet` in `PublicEndpoints` and one `MapCrud(...).MapReads(...)` line in `AdminEndpoints`.
7. **Database:** `dotnet ef migrations add AddAwards -p Data -s Presentation.Api`.

The translation rules (unique per language, language delete protection) apply automatically to the new translation table.

---

## 8. Conventions

- Namespace = folder path (`SinaHM.Application.Features.Projects.Queries`).
- File-scoped namespaces and sorted `usings` (see `.editorconfig`). Small types that belong together share a file (e.g. a request and its translation request).
- Repositories never save. Handlers call `IUnitOfWork.SaveChangesAsync()` once at the end.
- Normalising (trim + lowercase) of language codes, slugs and user names happens in one place each:
  `SupportedLanguage.NormalizeCode`, `CustomSection.NormalizeSlug`, `User.NormalizeUserName`.
- Secrets never go into `appsettings*.json`: use user-secrets (development) or `.env` (Docker).

## 9. Resume seed and SEO

The initial portfolio comes from Sina's supplied resume: profile, portrait, four software roles,
one completed project, skills, two degrees, German certification, spoken languages, contacts and
community sections. English, German and Persian translations are included. The Computer Science
degree is recorded as **2023–2026, completed**, following the owner's clarification.

For Docker, `.env.example` enables `RESUME_SEED_ENABLED=true`. For a local API, after applying
migrations and configuring its connection string:

```bash
ResumeSeed__Enabled=true dotnet run --project Presentation.Api --launch-profile http
```

The seed runs **only if all portfolio tables are empty**. It preserves existing content and admin
accounts, uses one transaction, and serializes simultaneous startup attempts. Later restarts skip
the seed; editing seed source does not overwrite a populated database. Use the admin API for later
content changes. No database reset is part of this feature.

Read [the seed guide](docs/RESUME-SEED.md) for source decisions and PostgreSQL regression checks.

SEO uses **https://sinahm.de** (`SITE_URL` in Docker, `VITE_SITE_URL` for the frontend).
Every web build creates localized HTML, canonical and language links, social metadata,
structured data, `robots.txt` and `sitemap.xml`. An optional public API snapshot adds real
project and custom-section pages. See [SEO and keywords](SinaHM.Web/docs/SEO.md) for the build
commands, keyword strategy and deployment details.

## Favorite books and project links

The **Favorite books** navigation tab opens `/en/books` (also `/de/books` and `/fa/books`).
Use authenticated `POST /api/admin/favorite-books`, `PUT /api/admin/favorite-books/{id}`
and `DELETE /api/admin/favorite-books/{id}` to manage books. Each book requires a
`coverImageUrl` and translated `title`; `author` and translated `notes` are optional.
Use `isVisible` and `displayOrder` to hide or sort books. The default-language translation
is required; other languages fall back to it. Read via `GET /api/favorite-books?lang=en`.
See `Presentation.Api/Presentation.Api.http` for a creation example.

Cover photos use an existing public HTTP(S) image URL or a local `/media/...` URL;
this feature does not add a file-upload endpoint. Files under `SinaHM.Web/public/media/`
are included on the next web build.

Project save requests support optional `gitHubUrl`, `websiteUrl`, `demoUrl`,
`androidUrl` (Google Play or another public Android destination) and `iosUrl`
(App Store or another public iOS destination). Supplied links appear on cards and
project detail pages; blank links are omitted. Use HTTP(S) URLs.

Apply the `AddFavoriteBooksAndProjectAppLinks` migration before using these endpoints
(`dotnet ef database update -p Data -s Presentation.Api`, or automatic migration on
Docker API startup). Existing books and project data are not replaced. Book pages are
included in the sitemap and `llms.txt`; build with `SEO_API_BASE_URL` to snapshot book
content along with the other published content. Rebuild and deploy after changes for
static SEO output to match the live API.

## Automatic SEO publishing

Content saves can automatically trigger GitHub Actions to rebuild published HTML, the sitemap
and `llms.txt`, then deploy the web container. A PostgreSQL outbox makes trigger delivery
retryable and groups quick edits into one build. See [setup and recovery](docs/AUTOMATIC-SEO.md)
for the one-time GitHub/SSH configuration. Publishing is disabled by default until configured.

Production deployment on a successful `main` push: see [PRODUCTION-DEPLOY.md](docs/PRODUCTION-DEPLOY.md) for GitHub environment and server setup.
