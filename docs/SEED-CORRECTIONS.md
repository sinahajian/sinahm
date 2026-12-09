# Approved seed technical corrections

> Historical validation snapshot. The audit and seed inventory changed afterward; see
> [the latest recheck](SEED-RECHECK.md) for the current results and follow-up fixes.

> **Update 2026-12-09:** the project inventory and texts have changed since this note. The seed now has eight projects and ContinualETC as research, and the portfolio project was removed. See `SEED_AUDIT.md` §14 for the current state.

Date: 2026-12-09. Scope: the technical corrections requested after `SEED_AUDIT.md`.
The worktree already contained profile/contact/display-name changes, the empty `UpdateResumeSeed`
migration, and `AddProfileDisplayName` before this task began. Those changes were preserved.

## Result

- Fresh seed profiles are available for opportunities. Display name remains Sina Manesh; full name remains Sina Hajianmanesh.
- English remains **B2**. The `LanguageLevel` CEFR enum is unchanged; no custom levels or proficiency labels were added. No `Excellent` proficiency wording was present in the seed or frontend public content.
- Internal source phrases were removed from the English, German and Persian community, additional-experience and beginner-skill text.
- The current DeutschRoom, portfolio and Berger projects and ContinualETC research remain. No additional existing records were removed. The checks locate the current inventory by identity and compare IDs before/after restart instead of expecting a single project. Additional projects and research can coexist.
- Spoken-language names use localized English, German and Persian display names in the React learning section, generated résumé HTML and English `llms.txt`. Historical seed spellings are recognized; arbitrary owner-edited names are retained. No language records are rewritten.
- ORCID has a dedicated iD icon. LinkedIn uses one canonical spelling. Metadata and `llms.txt` distinguish display and full names and share the approved public email and social fallbacks. Published contact lists, including intentionally empty lists, override fallbacks.
- Existing seed transaction, advisory lock, content-existence checks, rollback and duplicate-prevention behavior are byte-for-byte unchanged. No database or environment file was updated.
- The existing professional title was retained and SEO fallback job titles aligned with it. Disputed education, project and professional claims were not rewritten or finalized.

## Validation

| Check                                       | Result                                                                                                                                                                                                                                                |
| ------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Backend solution build                      | Passed with 0 errors; one cached NU1900 warning because NuGet vulnerability data was unreachable during an earlier restore.                                                                                                                           |
| Backend unit checks                         | `dotnet run --project tests/ResumeSeedChecks --no-build -- --unit`: 7 database-free checks passed, including identity, CEFR compatibility, contacts, inventory and runtime model consistency.                                                         |
| Frontend type checking                      | `npm run typecheck`: passed.                                                                                                                                                                                                                          |
| Frontend lint                               | `npm run lint`: passed, no warnings. Added project-local ESLint configuration and fixed the reported issues.                                                                                                                                          |
| Prettier                                    | `npm run format:check`: passed, including `SinaHM.Web/docs/SEO.md`.                                                                                                                                                                                   |
| Frontend tests                              | `npm test`: 46 passed across 5 files.                                                                                                                                                                                                                 |
| Frontend production build                   | Passed; 12 localized pages, sitemap and robots generated. `SEO_API_BASE_URL` was explicitly empty, so this check did not contact a production API.                                                                                                    |
| Deployment script unit checks               | `python3 -m unittest discover -s tests/deployment -v`: 7 passed.                                                                                                                                                                                      |
| Docker Compose configuration                | Passed using `--env-file /dev/null`, synthetic credentials, `RESUME_SEED_ENABLED=false`, and `config --quiet`; the private `.env` was not read.                                                                                                       |
| EF tool compatibility                       | Global tool was 10.0.1. Repository-local tool is pinned and restored at 11.0.0, matching EF Core and Npgsql EF packages at 11.0.0. Global installation unchanged.                                                                                     |
| EF model and migrations                     | `has-pending-model-changes`: no pending model changes. `migrations list --no-connect`: all 5 migrations retained. Idempotent migration SQL generated offline for inspection; never applied.                                                           |
| Database seed/publishing integration suites | **Not run**: no Docker daemon, installed PostgreSQL server, or explicitly configured isolated test connection. These suites must only run against an isolated test server.                                                                            |
| Privacy review                              | Checked deployable source/seed text against sensitive candidates from the private source CV, scanned public assets, and checked photo EXIF: no matching private-source details or sensitive EXIF fields found. Original private PDF remains unlinked. |
| Public CV                                   | One-page PDF generated from an explicit safe-content allowlist, extracted and visually inspected. No home address, birth date, student ID, private phone or referee details.                                                                          |

## Migration history and data preservation

No migration was created, removed, renamed, edited or applied in this task. All migration files,
the model snapshot, and `ResumeSeeder.cs` were hash-compared with the start-of-task versions.
`20261209100935_UpdateResumeSeed` remains empty.
The pre-existing `20261209120224_AddProfileDisplayName` and its nullable column remain intact.
No additional migration is required by these corrections. Whether that existing migration is
applied to any database was deliberately not queried.

Seed corrections affect only a fresh, empty portfolio. Existing records and manual edits,
including availability and contact values, are left untouched. Production seeding was not enabled.
If existing content needs editorial updates later, review and submit specific admin edits separately.

Repository-local EF commands:

```sh
dotnet tool restore
dotnet ef migrations has-pending-model-changes --project Data --startup-project Presentation.Api
```

Database checks, once an explicitly isolated PostgreSQL server is available:

```sh
SEED_TEST_CONNECTION='<isolated test server connection>' dotnet run --project tests/ResumeSeedChecks
PUBLISH_TEST_CONNECTION='<isolated test server connection>' dotnet run --project tests/ContentPublishingChecks
```

Both suites create and remove randomized test databases. Do not supply a production connection.

## Public CV and unresolved content decisions

The public CVs are `output/pdf/sina-manesh-cv-en.pdf`, `-de.pdf` and `-fa.pdf` (2 A4 pages each).
`scripts/build-public-cv.py` creates them from the website's own résumé page (`/<lang>/resume`)
with headless Chrome and the site's print layout, so they always match the published content
(no projects, no private address or phone number). It needs only Python and Chrome:
`python3 scripts/build-public-cv.py` (from https://sinahm.de) or
`python3 scripts/build-public-cv.py --site http://127.0.0.1:4173` (from a local preview).
The files are not linked from `ResumeUrl`; the private original remains unlinked too.
The earlier ReportLab version and `sina-manesh-public-cv.pdf` were removed on 2026-12-09.

Approval is still needed for the education dates and degree names, the alternate professional
title, project details/roles/framework corrections, proposed additional projects, and any changed
professional claims listed in the audit. No external repositories or account profiles were changed.

The npm dependency audit reports **2 critical and 1 moderate** advisories in the existing
Vitest test-tool dependency chain (`vitest`, `tinypool`, `@vitest/mocker`). The suggested fix is a
major Vitest upgrade, which was left outside these seed corrections. These are development/test
dependencies; the static production build does not ship the test runner. ESLint requires Node
22.13+ within 22.x, or Node 24+; the package engines and frontend README now state that requirement.

## Files touched by this task

- `.config/dotnet-tools.json`
- `Data/Data.csproj`
- `Data/Seeding/ResumeCommunity.cs`
- `Data/Seeding/ResumeProfile.cs`
- `Data/Seeding/ResumeSkills.cs`
- `SinaHM.Web/README.md`
- `SinaHM.Web/docs/SEO.md`
- `SinaHM.Web/eslint.config.js`
- `SinaHM.Web/package.json`
- `SinaHM.Web/package-lock.json`
- `SinaHM.Web/public/theme-init.js`
- `SinaHM.Web/src/components/ContactIcon.tsx`
- `SinaHM.Web/src/components/RouteEffects.tsx`
- `SinaHM.Web/src/components/Seo.tsx`
- `SinaHM.Web/src/components/SiteFooter.tsx`
- `SinaHM.Web/src/components/SiteHeader.tsx`
- `SinaHM.Web/src/features/home/About.tsx`
- `SinaHM.Web/src/features/resume/LearningSection.tsx`
- `SinaHM.Web/src/i18n/spokenLanguages.ts`
- `SinaHM.Web/src/seo/content.ts`
- `SinaHM.Web/src/seo/metadata.ts`
- `SinaHM.Web/src/seo/render.ts`
- `SinaHM.Web/tests/seo.test.ts`
- `SinaHM.Web/tests/spokenLanguages.test.ts`
- `tests/ResumeSeedChecks/Program.cs`
- `tests/ResumeSeedChecks/ResumeSeedScenarios.cs`
- `tests/ResumeSeedChecks/ResumeSeedUnitChecks.cs`
- `scripts/build-public-cv.py`
- `output/pdf/sina-manesh-public-cv.pdf`
- `docs/SEED-CORRECTIONS.md`

Other worktree changes visible in Git, including the profile API/contracts, enum and pre-existing
migration/snapshot changes, predate this task. They were not reset or committed.
