# Seed and frontend recheck

Date: 2026-12-09. Rechecked the current worktree, including the later inventory and profile
changes recorded in `SEED_AUDIT.md` §14 and the new browser-print CV implementation.
The prior `SEED-CORRECTIONS.md` is a historical snapshot, not the current inventory report.

## Findings fixed

1. The new résumé/print page displayed raw spoken-language names. It now uses the same localization helper as the homepage and generated HTML. Added German and Persian route regression tests; B2 is retained.
2. A custom language name such as `constructor` or `__proto__` could resolve an inherited object property and cause `Intl.DisplayNames` to throw. Lookup now requires an own property; custom names are preserved. Added regression tests.
3. Automatic printing could still open after leaving the CV page while fonts/images were loading. The effect now cancels the pending callback on cleanup. A delayed-font/unmount regression test verifies that printing does not occur.
4. The standalone public PDF still had the older title and profile summary. Its generator now matches the current seed's title and English description. The PDF was regenerated, text-checked, rendered and visually inspected. It is still a concise one-page public CV, separate from the dynamic browser-print CV.
5. The updated seed checks had reintroduced an exact project count/list restriction. They now verify the required inventory and featured entries while permitting additional projects. No seed records were removed or changed in this recheck.

## Final validation

| Check                             | Result                                                                                                                                                                                                                                                                          |
| --------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Backend solution build            | Passed, 0 errors; 1 cached NU1900 warning about unavailable NuGet vulnerability data.                                                                                                                                                                                           |
| Database-free backend unit checks | 10 passed.                                                                                                                                                                                                                                                                      |
| Frontend type checking            | Passed.                                                                                                                                                                                                                                                                         |
| ESLint                            | Passed with no warnings.                                                                                                                                                                                                                                                        |
| Prettier                          | Passed.                                                                                                                                                                                                                                                                         |
| Frontend tests                    | 53 passed across 5 files.                                                                                                                                                                                                                                                       |
| Frontend production build         | Passed; 12 localized pages plus sitemap and robots. Production API snapshot deliberately disabled.                                                                                                                                                                              |
| Deployment unit tests             | 7 passed.                                                                                                                                                                                                                                                                       |
| Docker Compose configuration      | Passed using an empty env file, synthetic credentials and seeding disabled.                                                                                                                                                                                                     |
| EF model consistency              | No pending model changes. Local dotnet-ef 11.0.0 matches EF Core 11.0.0.                                                                                                                                                                                                        |
| Migration history                 | All 5 migrations retained, including the empty UpdateResumeSeed and existing AddProfileDisplayName. Migration files and snapshot hash-match the original technical-correction baseline.                                                                                         |
| Seed safety                       | Reviewed transaction, advisory lock, content-existence guard and commit path. They are unchanged; only the previously approved inventory wiring differs from the original seed.                                                                                                 |
| Project assets                    | All 8 referenced cover files exist.                                                                                                                                                                                                                                             |
| Privacy                           | No sensitive candidates extracted from the private source CV matched the checked public seed/source/PDF text. All 11 public PNG assets checked for sensitive EXIF fields; none found. This is a scoped local review, not a scan of external repositories or production records. |
| Public PDF                        | One page, visually inspected, correct public contacts/title, English B2, no home address, student ID, birth date, private phone or referee details.                                                                                                                             |
| Whitespace errors                 | `git diff --check` passed.                                                                                                                                                                                                                                                      |

## Remaining limits and issues

- PostgreSQL seed and publishing integration suites remain **unrun**. The sandbox cannot access Docker directly; an outside-sandbox availability check returned Docker server HTTP 500 for the info endpoint. No isolated PostgreSQL server or test connection was available. No database was contacted or modified.
- Refreshed `npm audit`: **2 critical and 1 moderate** advisories remain in the existing development/test toolchain (`vitest`, `tinypool`, `@vitest/mocker`). The suggested remedy requires a major Vitest upgrade, which was not performed in this review.
- The generated browser-print CV's actual page count with real published content was not visually verified. Its route, localization, download/print triggers, project exclusion and cancellation are covered by tests. The standalone safe PDF was visually inspected separately.
- No production API snapshot was used, so deployment availability, production data and production SEO snapshots were not verified.
- Existing database content and manual edits remain untouched. No new migration is needed. The pre-existing AddProfileDisplayName migration was not applied or removed.
- No `.env` changes, production seeding, commits, pushes, deployment, external repository edits or claim/date changes were made.

## Files changed during this recheck

- `SinaHM.Web/src/pages/ResumePage.tsx`
- `SinaHM.Web/src/i18n/spokenLanguages.ts`
- `SinaHM.Web/tests/app.test.tsx`
- `SinaHM.Web/tests/spokenLanguages.test.ts`
- `tests/ResumeSeedChecks/ResumeSeedScenarios.cs`
- `tests/ResumeSeedChecks/ResumeSeedUnitChecks.cs`
- `scripts/build-public-cv.py`
- `output/pdf/sina-manesh-public-cv.pdf` (replaced on 2026-12-09 by `sina-manesh-cv-en/de/fa.pdf`, see `docs/SEED-CORRECTIONS.md`)
- `docs/SEED-CORRECTIONS.md` (historical-report notice)
- `docs/SEED-RECHECK.md`
