# Initial résumé content

`Data/Seeding/ResumeSeeder.cs` owns the database operation. The other files in that folder
contain the content, grouped by subject. `ResumeTranslations` attaches each translation to
the actual language entity, so there is no assumption that language IDs start at 1.

`Presentation.Api/Setup/PortfolioSeeder.cs` reads the startup flag. The API calls it after
migrations and admin creation. The Data layer registers the seeder; Domain and Application
do not depend on startup or résumé data.

## Enable it

For Docker, set `RESUME_SEED_ENABLED=true` in the root `.env` and run `docker compose up -d --build`.
The supplied `.env.example` includes this setting. Set your database, JWT and admin secrets first.

For local development, configure PostgreSQL and apply migrations, then run:

```sh
ResumeSeed__Enabled=true dotnet run --project Presentation.Api --launch-profile http
```

Configuration defaults to disabled when the flag is absent. Existing admin users do not block
the content seed. Any existing portfolio content, including a supported language, does block it.
The log reports whether content was created or skipped. There is deliberately no destructive
reset or automatic merge into existing content; use the admin API to change an existing portfolio.

All inserts share one transaction. A PostgreSQL transaction advisory lock serializes simultaneous
seed attempts. A failure rolls back every inserted row and releases the lock, allowing a later
startup to retry. Once content exists, editing these source files will not change stored content.

## Source decisions

The source is the owner's `Sina_Hajianmanesh_De.pdf`, with the owner's later clarification that
the Computer Science degree finished in 2026. Text is translated into English and Persian;
German wording is edited for the website without adding qualifications or performance claims.

| Source content | Seed destination |
| --- | --- |
| Name, Cologne location, professional summary, portrait | Profile; photo asset in `SinaHM.Web/public/media/` |
| Email, LinkedIn, GitHub | Contacts |
| Four software jobs, 2017–2026 | Work experience |
| Completed Sprachschule Berger platform | Featured project, with only the stated technologies |
| Technical skills | Seven categories and 35 skills; only explicitly basic knowledge is marked Beginner |
| Computer Science, Shiraz University | Education, 2023–2026, completed |
| Aerospace Engineering, Islamic Azad University | Education, 2010–2014 |
| telc Beruf Deutsch C1 | Certification, with no invented issue date |
| Persian, German, English | Spoken languages: Native, C1, B2 |
| Charity and teaching work | Community custom section |
| Starbucks | Additional experience custom section; does not increase the engineering-experience metric |

Month-only employment dates use the first and last day of the stated months. The website displays
month and year. Education uses the year fields supported by the existing model.

Street address, birth date, telephone number and referee contact details are not seeded. The
original PDF is not copied into public files because it includes those details; `ResumeUrl` stays
empty until a public version is authored. The portrait is extracted as supplied, without editing.
No public project links, research publications, numeric performance results or current availability
are inferred. Starbucks' ongoing status reflects the supplied résumé and should be updated if it changes.

## PostgreSQL checks

`tests/ResumeSeedChecks` is a small executable regression suite. It uses the real migrations and
PostgreSQL provider, with no additional test-framework dependency. The database account needs
permission to create and drop databases. Each scenario creates and removes only its own randomly
named `sinahm_seed_checks_<id>` database; it never resets the database named in the connection string.

For example, against a disposable local PostgreSQL container:

```sh
docker run --rm -d --name sinahm-seed-tests \
  -e POSTGRES_PASSWORD=seed-tests-only -p 127.0.0.1:55432:5432 postgres:17-alpine

SEED_TEST_CONNECTION='Host=127.0.0.1;Port=55432;Username=postgres;Password=seed-tests-only;Database=postgres' \
  dotnet run --project tests/ResumeSeedChecks

docker stop sinahm-seed-tests
```

Wait for PostgreSQL to accept connections before running the checks. The five scenarios cover
generated language IDs and relationships, preservation of admin accounts and later edits,
partially populated portfolios, rollback after a save, and concurrent startup attempts.
