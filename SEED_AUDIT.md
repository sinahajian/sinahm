# Portfolio Seed Data Audit

Audit date: 2026-12-09 · Scope: whole SinaHM solution (seeders, migrations, SEO, localization, frontend fallbacks).
This was an audit only. No source code, seeder, migration, database or environment setting was changed or run.

Update 2026-12-09: the project section was rebuilt for your list of ten projects; see **§13**. §5.7 and the project texts in §5.8 now point there.

Status labels: **PROVIDED BY OWNER** (your own description, no source code available to check) · **VERIFIED** · **OUTDATED** · **MISSING** · **CONFLICTING** · **UNVERIFIED** · **NEEDS APPROVAL**

---

## 1. Executive summary

- **The seed matches your CV.** It reads well in English, German and Persian. The work history, dates, technical skills, certificate and volunteering all match the latest CV (`Sina_Hajianmanesh_De.pdf`, 25 Nov 2026).
- **Personal reference data is mostly correct already.** Display name, full name, location, email, website, GitHub and ORCID match your reference values. The LinkedIn URL is the one linked in your CV, but LinkedIn blocks automated access, so its content could not be checked.
- **Four values need your decision because sources disagree:**
  - **Professional title:** the reference says "Software Engineer / .NET Developer"; the seed and SEO say "C# / .NET Software Engineer …".
  - **English level:** the CV says B2; GitHub and your reference say "Excellent". The data model has no "Excellent" level.
  - **Shiraz degree:** the CV says *B.Eng., Computer Science*; ORCID and GitHub say *Computer Engineering*. The end date is 2026 in the seed and missing in the CV and ORCID.
  - **Islamic Azad degree:** the CV says *B.Eng., Aerospace Engineering*; ORCID says *Bachelor of Science, Engineering*.
- **Some claims can't be confirmed from public sources:**
  - **ContinualETC details:** Python/pandas, a five-class dataset, handshake indicators and an IEEE manuscript. The linked repository contains only an empty README, and ORCID lists no works.
  - **DeutschRoom as a "team project":** the repository has one contributor.
  - **"Separate editing area" in the portfolio project:** there is an admin API, but no editing UI.
- **Your live database will not pick up any of these corrections.** The seeder inserts only into an empty database and never updates. Any database seeded earlier keeps the old values (for example the old Protonmail address, no display name and no ORCID contact). Update them through the admin API; see §11.
- **Technical:**
  - `tests/ResumeSeedChecks` no longer matches the seed: it expects 1 project, but the seed now creates 3. It will fail.
  - Migration `UpdateResumeSeed` is empty.
  - Your `dotnet-ef` tool (10.0.1) is older than the EF Core runtime (11.0.0).
- **Your CV PDF contains private data** (home address, phone, date of birth, a referee's contact details). It is correctly *not* published (`ResumeUrl = null`), and none of that data appears in this report.

---

## 2. Inventory of seeders and seed-like content

| # | Seeder / content | File | Entities → tables | Runs when |
|---|---|---|---|---|
| 1 | `ResumeSeeder` (orchestrator, transaction + PostgreSQL advisory lock) | `Data/Seeding/ResumeSeeder.cs` | all below | `ResumeSeed:Enabled = true` **and** no portfolio content exists |
| 2 | `ResumeProfile.Languages` | `Data/Seeding/ResumeProfile.cs` | `SupportedLanguage` → `SupportedLanguages` (en default, de, fa RTL) | via #1 |
| 3 | `ResumeProfile.Create` | same | `Profile` + `ProfileTranslation` → `Profiles`, `ProfileTranslations` | via #1 |
| 4 | `ResumeProfile.Contacts` | same | `Contact` → `Contacts` (5 rows) | via #1 |
| 5 | `ResumeProfile.SpokenLanguages` | same | `Language` → `Languages` (3 rows, not translatable) | via #1 |
| 6 | `ResumeSkills.Create` | `Data/Seeding/ResumeSkills.cs` | `Skill` (self-referencing `Parent`) + `SkillTranslation` → `Skills`, `SkillTranslations` (7 categories, 35 skills) | via #1 |
| 7 | `ResumeExperience.Create` | `Data/Seeding/ResumeExperience.cs` | `WorkExperience` + translation, many-to-many `Skills` | via #1 |
| 8 | `ResumeCurrentWork.DeutschRoom / Portfolio` | `Data/Seeding/ResumeCurrentWork.cs` | `Project` + translation, many-to-many `TechnologySkills` | via #1 |
| 9 | `ResumeCurrentWork.ContinualEtc` | same | `Research` + translation → `Researches` | via #1 |
| 10 | `ResumeProjectsAndEducation.*` | `Data/Seeding/ResumeProjectsAndEducation.cs` | `Project` (Berger), `Education` ×2, `Certification` ×1 | via #1 |
| 11 | `ResumeCommunity.*` | `Data/Seeding/ResumeCommunity.cs` | `CustomSection` + `CustomSectionItem` (+ translations) → slugs `community`, `additional-experience` | via #1 |
| 12 | `ResumeTranslations` (helpers) | `Data/Seeding/ResumeTranslations.cs` | attaches translations to language entities (no ID assumptions) | – |
| 13 | `AdminSeeder` | `Presentation.Api/Setup/AdminSeeder.cs` | `User` → `Users` | `AdminSeed:UserName/Password` set **and** no users exist |
| 14 | `PortfolioSeeder` (startup switch for #1) | `Presentation.Api/Setup/PortfolioSeeder.cs` | – | at every API start, after migrations and admin seed |
| 15 | Editorial SEO identity (hardcoded) | `SinaHM.Web/src/seo/content.ts` | – (build-time HTML, JSON-LD, `llms.txt`) | every frontend build |
| 16 | Hardcoded name fallbacks | `SinaHM.Web/src/features/home/About.tsx`, `components/SiteFooter.tsx`, `components/SiteHeader.tsx` | – | when the API returns no profile |
| 17 | UI texts | `SinaHM.Web/src/i18n/en.ts`, `de.ts`, `fa.ts` | – | always |
| 18 | Migrations | `Data/Migrations/*` | `UpdateResumeSeed` is **empty**; `AddProfileDisplayName` adds `Profiles.DisplayName` | at startup if `Database:MigrateOnStartup` |

No JSON seed files, `HasData()` calls or SQL seed scripts exist. Seed verification lives in `tests/ResumeSeedChecks` (needs an isolated PostgreSQL).

---

## 3. Current seed values (summary)

| Section | Current value |
|---|---|
| Name | First `Sina`, Last `Hajianmanesh`, DisplayName `Sina Manesh` |
| Title (en/de) | `C# / .NET Software Engineer · ASP.NET Core · Backend Development` / `C# / .NET Softwareentwickler · ASP.NET Core · Backend-Entwicklung` |
| Location | `Cologne, Germany` / `Köln, Deutschland` / `کلن، آلمان` |
| Photo / CV | `/media/sina-hajianmanesh.png` / `ResumeUrl = null` |
| Availability | `IsAvailable = false` |
| Contacts | Email `sina@sinahm.de`; LinkedIn `https://www.linkedin.com/in/sina-h` (value "Sina Manesh"); GitHub `https://github.com/sinahajian`; Website `https://sinahm.de`; ORCID `https://orcid.org/0009-0004-5753-4035` |
| Spoken languages | Persian Native · German C1 (telc Beruf Deutsch C1) · English **B2** |
| Experience | Sprachschule Berger Köln (09/2025–02/2026) · LOTUS TEL (01/2023–04/2024) · SHEGA (12/2020–12/2022) · Nikoodade Zigurat (08/2017–09/2020) |
| Education | Shiraz University, B.Eng., Computer Science, 2023–2026 ("Completed in 2026") · Islamic Azad University Najafabad, B.Eng., Aerospace Engineering, 2010–2014 |
| Certification | telc Beruf Deutsch C1 (institute `telc`, no date, no link) |
| Projects | DeutschRoom (InProgress, featured) · Engineering portfolio (InProgress, featured) · Sprachschule Berger platform (Completed, featured) |
| Research | ContinualETC (InProgress, GitHub `continual-etc-dataset-analysis`) |
| Custom sections | Community & volunteering (Aliasghar 2015–2023) · Additional experience (Starbucks 01/2025–present) |
| SEO identity | name `Sina Manesh`, fullName `Sina Hajianmanesh`, fa `سینا منش`, jobTitle `C# / .NET Software Engineer`, sameAs LinkedIn (with trailing `/`), GitHub, ORCID |

---

## 4. Sources checked

| Source | Status | What it says (relevant parts only) |
|---|---|---|
| CV `~/Desktop/Sina_Hajianmanesh_De.pdf` (German, 25 Nov 2026) | ✅ read | All jobs/dates/bullets as seeded; Shiraz "sep 2023" (single date), B.Eng. Computer Science; Azad sep 2010–dec 2014, B.Eng. Luft- und Raumfahrttechnik; skills list; languages Persian native, German C1 (telc), **English B2 (fluent)**; LinkedIn link `https://www.linkedin.com/in/sina-h/`; email **Sina.hajian@protonmail.com** (older address). Contains private data → not reproduced. |
| `~/Downloads/CV` folder | ⚠️ empty | Only `.DS_Store`. No English CV was found. |
| GitHub profile + `sinahajian/sinahajian` README | ✅ read | Name "Sina Manesh"; "Software Engineer \| .NET Developer \| Research Enthusiast"; Cologne; "over 7 years"; "Bachelor's degree in **Computer Engineering** from Shiraz University"; English **Excellent**; research interests AI, ML, continual learning, cybersecurity, encrypted traffic classification; email `sina@sinahm.de`; website; ORCID. Extra skills not in the CV: Python, JavaScript, Blazor, Linux, CQRS & Event Sourcing, TDD, distributed systems. |
| Repo `sinahm` | ✅ read | Portfolio: .NET 11 minimal API, EF Core, PostgreSQL, React 19 + TypeScript, Docker Compose; admin edits via API. |
| Repo `DeutschRoom` | ✅ read | Unity 6 + URP 3D German-learning game; documentation in fa/en/de (GDD, 428 tasks); **1 contributor (sinahajian)**; created 2026-10-31; no README, no release. |
| Repo `continual-etc-dataset-analysis` | ✅ read | Description "Data analysis and machine learning experiments using the ContinualETC dataset"; **contains only an empty README**. |
| Other public repos | ✅ listed | `Sinlan`, `TourAntlya`, `Lerni`, `Uni`, `TaxFintaranet`, `BaseProject`, `NewOnion`, `GithubTest`: no portfolio-quality descriptions. ⚠️ `Uni` and `TourAntlya` READMEs show a student/ID number publicly. |
| ORCID `0009-0004-5753-4035` (public API) | ✅ read | Name Sina Hajianmanesh; bio "Bachelor's degree in **Computer Engineering** from Shiraz University and over seven years…", Cologne; Shiraz: Bachelor, Computer Engineering, **start 2023-09-10, no end date**; Azad Najafabad: **Bachelor of Science, Engineering** (no dates); **0 works, 0 employments**; website `https://sinahm.de`. |
| LinkedIn `https://www.linkedin.com/in/sina-h` | ❌ inaccessible | URL exists (the trailing-slash form redirects to it), but LinkedIn returns HTTP 999 to automated requests. Content (headline, dates) **not verified**. |
| `https://sinahm.de` | ❌ not responding | DNS resolves (77.216.231.117), HTTP connection fails. The site appears not to be deployed yet. |
| Project docs (`README.md`, `docs/*.md`, `SinaHM.Web/docs/*`) | ✅ read | Consistent with the code. |
| **Private GitHub repositories** | ❌ not accessible | The repository list could not be read: `gh` is not installed, and reading the saved GitHub sign-in was blocked. Private repos were only seen through local clones (`sprachschuleberger`, `Uni_Project_ObjectDetector`, `Shopy`). |
| Local repos and folders (see §13.0) | ✅ read | DeutschRoom, ContinualETC (code, data, manuscript draft), Sprachschule Berger, TourAntalya (3 versions), Sohrevardi, PaperToWorld/PaperToUnity. |

---

## 5. Proposed replacement values

Each row: Entity · File · Field · Current → Proposed · Source · Reason · Status.

### 5.1 Personal profile

| Entity | File | Field | Current | Proposed | Source | Reason | Status |
|---|---|---|---|---|---|---|---|
| Profile | `Data/Seeding/ResumeProfile.cs` | `DisplayName` | Sina Manesh | – | Reference, GitHub | matches | VERIFIED |
| Profile | same | `FirstName`/`LastName` | Sina / Hajianmanesh | – | CV, ORCID | matches | VERIFIED |
| ProfileTranslation | same | `Title` (en) | C# / .NET Software Engineer · ASP.NET Core · Backend Development | **Software Engineer / .NET Developer** | Reference; GitHub "Software Engineer \| .NET Developer" | Align with the identity you specified | NEEDS APPROVAL |
| ProfileTranslation | same | `Title` (de) | C# / .NET Softwareentwickler · ASP.NET Core · Backend-Entwicklung | **Softwareentwickler / .NET-Entwickler** | same | same | NEEDS APPROVAL |
| ProfileTranslation | same | `Title` (fa) | مهندس نرم‌افزار C# و دات‌نت · ASP.NET Core · توسعه بک‌اند | **مهندس نرم‌افزار / توسعه‌دهنده دات‌نت** | same | same | NEEDS APPROVAL |
| ProfileTranslation | same | `Description` | see §5.8 | see §5.8 | CV, ORCID | Uses the new title; adds "Germany" | NEEDS APPROVAL |
| ProfileTranslation | same | `AboutMe` | see §5.8 | see §5.8 | CV, ORCID, GitHub | Adds the verified research interests; removes the unverified "in a team" | NEEDS APPROVAL |
| ProfileTranslation | same | `Location` | Cologne, Germany | – | Reference, CV, ORCID | matches | VERIFIED |
| ProfileTranslation | same | `ResumeUrl` | null | keep null until you provide a CV **without** private data | CV contains private data | Privacy | VERIFIED |
| Profile | same | `IsAvailable` | false | your decision | – | Not stated anywhere | NEEDS APPROVAL |
| SEO identity | `SinaHM.Web/src/seo/content.ts` | `seoContent.*.jobTitle` | C# / .NET Software Engineer (de: C# / .NET Softwareentwickler) | Software Engineer / .NET Developer (de: Softwareentwickler / .NET-Entwickler; fa: مهندس نرم‌افزار / توسعه‌دهنده دات‌نت) | Reference | Same title everywhere | NEEDS APPROVAL |

### 5.2 Contacts

| Entity | File | Field | Current | Proposed | Source | Reason | Status |
|---|---|---|---|---|---|---|---|
| Contact (Email) | `ResumeProfile.cs` | Value/Url | sina@sinahm.de | – | Reference, GitHub | matches; CV still shows the older Protonmail address | VERIFIED (CV OUTDATED) |
| Contact (LinkedIn) | same | Url | `https://www.linkedin.com/in/sina-h` | – | CV hyperlink; LinkedIn redirect | URL verified; profile content not | VERIFIED (URL) / UNVERIFIED (content) |
| Contact (LinkedIn) | same | Value | Sina Manesh | – (or `linkedin.com/in/sina-h`) | – | The LinkedIn display name couldn't be checked | UNVERIFIED |
| SEO identity | `seo/content.ts` | `sameAs[0]` | `https://www.linkedin.com/in/sina-h/` | `https://www.linkedin.com/in/sina-h` | LinkedIn redirect | One URL spelling everywhere (LinkedIn's canonical form has no slash) | NEEDS APPROVAL |
| Contact (GitHub) | same | Url | `https://github.com/sinahajian` | – | Reference, GitHub API | matches | VERIFIED |
| Contact (Website) | same | Url | `https://sinahm.de` | – | Reference, ORCID | matches; site currently not responding | VERIFIED |
| Contact (ORCID) | same | Url | `https://orcid.org/0009-0004-5753-4035` | – | ORCID API | matches | VERIFIED |

### 5.3 Work experience (`Data/Seeding/ResumeExperience.cs`)

| Entry | Fields | Status | Note |
|---|---|---|---|
| Sprachschule Berger Köln | title, dates 09/2025–02/2026, Cologne, 3 bullets, skills | VERIFIED | Exactly as in the CV. |
| LOTUS TEL | Backend Developer, 01/2023–04/2024, Isfahan, 3 bullets, skills | VERIFIED | As in the CV. |
| SHEGA | Software Developer, 12/2020–12/2022, Isfahan, 3 bullets | VERIFIED | No technologies are listed in the CV, so none are seeded (correct). |
| Nikoodade Zigurat | Software Developer, 08/2017–09/2020, Isfahan, 3 bullets | VERIFIED | Dates and title match. |
| Nikoodade Zigurat | `Description` | NEEDS APPROVAL | The seed says "Development and maintenance of …"; the CV says "**Mitwirkung an** der Entwicklung und Wartung …" (contributed to). Proposed EN: "Contributed to the development and maintenance of backend and enterprise applications for high transaction loads." DE: "Mitwirkung an der Entwicklung und Wartung von Backend- und Unternehmensanwendungen für hohe Transaktionslasten." |
| Timeline | gap 05/2024–08/2025 | MISSING | No source covers this period (Starbucks from 01/2025 is in "Additional experience"). Nothing to add unless you provide it. |
| Total experience | ≈ 7 years 2 months (08/2017–04/2024 + 09/2025–02/2026) | VERIFIED | Supports "over seven years" in ORCID/GitHub. |

### 5.4 Technical skills (`Data/Seeding/ResumeSkills.cs`)

| Group | Seeded | Status |
|---|---|---|
| Professional (CV) | C#, .NET, ASP.NET Core, Razor Pages, ASP.NET Core MVC, Web API, WinForms, WCF, Windows Services, Entity Framework, EF Core, Dapper, RabbitMQ, AutoMapper, MediatR, SQL Server, PostgreSQL, MongoDB, Redis, Microservices, Design Patterns, SOLID, DDD, Clean Code, Docker, IIS, Git, TFS, Visual Studio, VS Code, Swagger | VERIFIED |
| Basic knowledge (CV "Grundkenntnisse") | Java, Kotlin, Swift, Bootstrap (level Beginner + description) | VERIFIED |
| Only on GitHub README (not in CV) | Python, JavaScript, Blazor, Linux, CQRS & Event Sourcing, TDD, RESTful APIs, distributed systems | UNVERIFIED → NEEDS APPROVAL (add only those you have used in real projects) |
| Visible in your public repos | React, TypeScript (sinahm), Unity (DeutschRoom), Python (sinahm scripts, DeutschRoom tools) | VERIFIED as *project use*. Suggest adding React, TypeScript, Unity as skills so projects can reference them. NEEDS APPROVAL |
| Testing, Cloud, AI/ML | none seeded | MISSING. AI/ML/continual learning/cybersecurity are research **interests** (ORCID, GitHub), not professional skills. Don't list them as skills unless you approve. |

### 5.5 Education (`Data/Seeding/ResumeProjectsAndEducation.cs`)

| Entity | Field | Current | Sources | Proposed | Status |
|---|---|---|---|---|---|
| Shiraz University | `FieldOfStudy` | Computer Science (Informatik) | CV: Computer Science · ORCID + GitHub: **Computer Engineering** | Your choice: "Computer Engineering" (de "Technische Informatik") **or** "Computer Science" (de "Informatik"); then align ORCID/GitHub/CV | CONFLICTING |
| Shiraz University | `DegreeName` | Bachelor of Engineering (B.Eng.) | CV: B.Eng. · ORCID: "Bachelor" | keep B.Eng. if correct | NEEDS APPROVAL |
| Shiraz University | `StartDate`/`EndDate` | 2023 / 2026, description "Completed in 2026" | CV: "sep 2023" only · ORCID: start 2023-09-10, no end · code comment: "owner confirmed completion in 2026" | Keep 2023–2026 **only if** you confirm graduation in 2026; then add the end date in ORCID too. Otherwise EndDate = null ("present"). | CONFLICTING |
| Islamic Azad University, Najafabad | `DegreeName`/`FieldOfStudy` | B.Eng., Aerospace Engineering | CV: B.Eng. Luft- und Raumfahrttechnik · ORCID: Bachelor of Science, Engineering | keep the CV values; update ORCID to "Aerospace Engineering" | CONFLICTING (ORCID less specific) |
| Islamic Azad University | dates | 2010–2014 | CV: sep 2010 – dec 2014 · ORCID: none | – | VERIFIED |
| Both | academic achievements / grade | none | none | – | MISSING |

### 5.6 Certifications and languages

| Entity | File | Field | Current | Proposed | Source | Status |
|---|---|---|---|---|---|---|
| Certification | `ResumeProjectsAndEducation.cs` | Name/Institute/Level | telc Beruf Deutsch C1 / telc / C1 | – | CV | VERIFIED |
| Certification | same | `IssueDate`, `CredentialUrl`, `CredentialId` | empty | your values | none | MISSING |
| Language | `ResumeProfile.cs` | Persian | Native | – | CV, GitHub, reference | VERIFIED |
| Language | same | German | C1 (telc Beruf Deutsch C1) | – | CV, GitHub, reference | VERIFIED |
| Language | same | English | **B2** | Reference/GitHub: "Excellent". The model only has A1–C2/Native, so options: (a) keep B2 (matches the CV), (b) C1, (c) C2. Then make the CV match. | CV vs GitHub/reference | CONFLICTING |
| Language | same | `Name` | "فارسی / Persian", "Deutsch", "English" | Spoken-language names are **not translatable** in the model, so the English page shows "Deutsch". Suggest English names (Persian, German, English) or add translations later. | – | NEEDS APPROVAL |

### 5.7 Projects and research

Replaced by **§13 Project portfolio (ten projects)**. It covers DeutschRoom, ContinualETC, Sprachschule Berger, TourAntalya, Lernbox, SohrevardiSchool, AtomicPlanner, AryanaTools, LOTUS Customer Club and PaperToUnity, with full English, German and Persian texts. The seed's current "Engineering portfolio" (SinaHM) project is not in your list of ten; see question 12 in §12.

### 5.8 Complete proposed wording (English and German; Persian follows the same meaning)

**Profile `Title`**
- EN: Software Engineer / .NET Developer
- DE: Softwareentwickler / .NET-Entwickler
- FA: مهندس نرم‌افزار / توسعه‌دهنده دات‌نت

**Profile `Description`**
- EN: Software engineer and .NET developer in Cologne, Germany. I build backends, web applications and APIs with C#, ASP.NET Core, PostgreSQL, SQL Server and Docker.
- DE: Softwareentwickler und .NET-Entwickler in Köln. Ich entwickle Backends, Webanwendungen und APIs mit C#, ASP.NET Core, PostgreSQL, SQL Server und Docker.

**Profile `AboutMe`**
- EN:
  > I am a software engineer with more than seven years of professional experience building backend and enterprise applications with C# and .NET. My work has covered telecommunications services, payment processing, customer management and the automation of business processes.
  >
  > For Sprachschule Berger in Cologne, I completed a multilingual ASP.NET Core 9 platform with teacher and student portals, task management and role-based access. I value clear software boundaries, SOLID principles, Domain-Driven Design and Clean Code, and I have supported and onboarded junior developers.
  >
  > Beyond software engineering, I am interested in artificial intelligence, machine learning, continual learning and cybersecurity. I am currently working on ContinualETC, a research project on continual learning for encrypted network traffic classification, and developing DeutschRoom, a 3D German-learning game built with Unity and C#.
- DE:
  > Ich bin Softwareentwickler mit mehr als sieben Jahren Berufserfahrung in der Entwicklung von Backend- und Unternehmensanwendungen mit C# und .NET. Meine Arbeit umfasste Telekommunikationsdienste, Zahlungsabwicklung, Kundenverwaltung und die Automatisierung betrieblicher Abläufe.
  >
  > Für die Sprachschule Berger in Köln habe ich eine mehrsprachige Plattform mit ASP.NET Core 9, Lehrer- und Schülerportalen, Aufgabenverwaltung und rollenbasierten Zugriffsrechten umgesetzt. Klare Softwaregrenzen, SOLID-Prinzipien, Domain-Driven Design und Clean Code sind mir wichtig. Außerdem habe ich Junior-Entwickler fachlich unterstützt und eingearbeitet.
  >
  > Über die Softwareentwicklung hinaus interessiere ich mich für künstliche Intelligenz, maschinelles Lernen, kontinuierliches Lernen und Cybersicherheit. Derzeit arbeite ich an ContinualETC, einem Forschungsprojekt zum kontinuierlichen Lernen für die Klassifikation verschlüsselten Netzwerkverkehrs, und entwickle DeutschRoom, ein 3D-Lernspiel für Deutsch mit Unity und C#.

**Project and research texts:** see §13 (complete English, German and Persian texts for every project).

**Starbucks item** (`ResumeCommunity.cs`, `Description`): remove the internal phrase "as stated in the supplied resume" / "laut bereitgestelltem Lebenslauf" / "مطابق رزومه ارائه‌شده" from public text.
- EN: Cologne, Germany. January 2025 – present. Customer service in a busy international environment, teamwork, time management and reliable handling of daily operations.
- DE: Köln, Deutschland. Januar 2025 – heute. Kundenservice in einem dynamischen, internationalen Umfeld mit hohem Kundenaufkommen; Teamarbeit, Zeitmanagement und zuverlässige Abwicklung täglicher Betriebsabläufe.

The same internal-source wording appears in the volunteering section ("described in the resume" / "im Lebenslauf beschriebenen"). Proposed:
- EN: Volunteer work with the Aliasghar charity in Iran from 2015 to 2023, including care, educational support, voluntary teaching and software contributions.
- DE: Ehrenamtliche Mitarbeit bei der Wohltätigkeitsorganisation Aliasghar im Iran von 2015 bis 2023, darunter Betreuung, Bildungsbegleitung, ehrenamtliche Lehrtätigkeit und Softwarebeiträge.

---

## 6. Missing information
- Certificate issue date / credential link (telc).
- Academic achievements or grades.
- Graduation status of Shiraz University (see §5.5).
- Project screenshots / cover images (all projects have none).
- Live URLs: sinahm.de (not reachable yet); DeutschRoom has no build or demo.
- Testing / cloud skills: nothing verifiable.
- Activity 05/2024–08/2025.
- An English CV (only a German CV was found).

## 7. Outdated information
- **The CV's email** (Protonmail) is older than `sina@sinahm.de` used everywhere else. Update the CV.
- **Portfolio project wording** "separate editing area": no editing UI exists.
- **Public text quoting "the supplied resume"** (Starbucks, volunteering): reads like an internal note.
- **An already-seeded database** contains the pre-update values: old email, no DisplayName, no ORCID/Website contacts, and an older project set. The seeder will never correct it; see §10.

## 8. Conflicting information
| Topic | Source A | Source B |
|---|---|---|
| Professional title | Reference/GitHub: Software Engineer / .NET Developer | Seed/SEO: C# / .NET Software Engineer · … |
| English level | CV/seed: B2 | Reference/GitHub: Excellent |
| Shiraz field | CV/seed: Computer Science | ORCID/GitHub: Computer Engineering |
| Shiraz completion | Seed: completed 2026 | ORCID: no end date; CV: "sep 2023" only |
| Azad degree | CV/seed: B.Eng. Aerospace Engineering | ORCID: Bachelor of Science, Engineering |
| LinkedIn URL spelling | Seed: no trailing slash | SEO identity / CV: trailing slash (both reach the same page) |
| Berger framework | CV/seed: ASP.NET Core 9 **Razor Pages** | Code: ASP.NET Core **MVC** (40 controllers + views), target framework **.NET 10** (EF Core 9 packages) |
| Berger localization | CV/seed: `.resx` resource files | Code: no `.resx`; a JSON translation file (2,763 lines), 16 UI languages, DeepL API |
| Berger end date | CV/seed: Feb 2026, "completed" | Git: commits until 2026-12-05 (3 in Apr 2026, 1 in Dec 2026) → maintenance after completion? |
| Shiraz field (new evidence) | – | ContinualETC manuscript draft: "Department of Computer Engineering, Shiraz" → supports **Computer Engineering** |

## 9. Unverified claims
- DeutschRoom developed "in a team" (seed overview and AboutMe).
- ~~ContinualETC: IEEE manuscript, Python/pandas, five-class dataset, handshake-indicator checks.~~ **Now VERIFIED** from the local repository and manuscript draft (§13.2). The method (SHAP-guided replay) is only a working title: not implemented, no results.
- LinkedIn profile content and display name "Sina Manesh".
- GitHub-only skills: Python, JavaScript, Blazor, Linux, CQRS & Event Sourcing, TDD, distributed systems.

## 10. Technical risks

**Seed behaviour (answer to §6 of the request):**
- **Running the seed again:** it **skips**. It never inserts duplicates, never updates and never overwrites manual edits.
- **How skipping works:** inside one transaction, a PostgreSQL advisory lock makes parallel API starts wait. If *any* row exists in SupportedLanguages, Profiles, Skills, Projects, WorkExperiences, Educations, Certifications, Researches, FavoriteBooks, Languages, Contacts or CustomSections, it commits nothing. Users don't block it.
- **`RESUME_SEED_ENABLED`:** it sets `ResumeSeed__Enabled` in `docker-compose.yml` (default `false`). `appsettings.json` also defaults to `false`.
- **When it runs:** `PortfolioSeeder` checks the flag at every start, after migrations and the admin seed. When content publishing is enabled, a successful seed also queues a publish event.

**Risks:**

| # | Risk | Severity |
|---|---|---|
| R1 | **Corrections never reach an existing database.** Changing seed files has no effect once content exists. Any seeded database keeps the old values. | High |
| R2 | **`tests/ResumeSeedChecks` is out of date.** `Projects…SingleAsync()` and `Projects.CountAsync() == 1` fail because the seed now creates 3 projects. "Every translation" counts still hold. | Medium |
| R3 | **Partial content blocks the whole seed.** A single favourite book or contact added by hand means the résumé is never seeded. | Low (by design) |
| R4 | **`Profiles.DisplayName` must exist before seeding.** Migration `20261209120224_AddProfileDisplayName` must be applied first. Docker does this automatically (`Database__MigrateOnStartup=true`); a local API without that flag fails when seeding. | Medium (local only) |
| R5 | **Migration `20261209100935_UpdateResumeSeed` is empty.** It does nothing. Removing it now would require editing history, because it isn't the last migration. Leaving it is harmless. | Low |
| R6 | **`ContactType` is stored as an integer.** `ORCID` was appended at the end, which is correct. Inserting new values *before* existing ones would silently change stored contacts. | Low |
| R7 | **ORCID and other unknown contact types show a globe icon** in the UI (`ContactIcon.tsx`). | Cosmetic |
| R8 | **Spoken-language names are not translatable.** "Deutsch" appears on the English page. | Cosmetic |
| R9 | **`dotnet-ef` tool 10.0.1 is older than runtime 11.0.0.** It works today, with a warning. | Low |
| R10 | **No hard-coded secrets in the seeders.** `appsettings.Development.json` contains the local default `postgres/postgres` (development only). Admin credentials come from user-secrets or `.env` (not opened during this audit). | OK |
| R11 | **Your CV PDF contains private data.** Never set `ResumeUrl` to it. | Privacy |
| R12 | **The public GitHub repos `Uni` and `TourAntlya` show an ID/student number** in their READMEs. | Privacy |
| R14 | **Database passwords are public** in `sinahajian/TourAntlya` and `sinahajian/Uni` (`appsettings.json`). Rotate them now; see §14.1 U1. | **Critical** |
| R15 | **The live database is empty**: the seed never ran. See §14.1 U3 and §14.6. | High |
| R13 | **sinahm.de is reachable over HTTP only** (port 443 closed, checked 2026-12-09). Canonical URLs, sitemap and Open Graph point to https, which fails. See §14.1 U2. | High |

---

## 11. Recommended changes (after your approval)
1. Decide the questions in §12.
2. Update the seed files with the approved wording, so that new or empty databases are correct.
3. **Update the existing database through the admin API, not a migration.** It keeps your manual edits and needs no schema change. I would prepare ready-to-send requests in `Presentation.Api/Presentation.Api.http`:
   - `PUT /api/admin/profiles/{id}`
   - `PUT /api/admin/contacts/{id}`
   - `POST /api/admin/contacts` for ORCID and Website if they're missing
   - `PUT /api/admin/projects/{id}`
   - `PUT /api/admin/researches/{id}`
   - `PUT /api/admin/languages/{id}`
   - `PUT /api/admin/custom-section-items/{id}`
4. Fix `tests/ResumeSeedChecks` to expect 3 projects and 1 research entry.
5. Align `seo/content.ts` (`jobTitle`, LinkedIn URL without the trailing slash).
6. Optional: add React, TypeScript and Unity skills; add an ORCID icon; translate spoken-language names.
7. Outside the code: update ORCID (degree names, Shiraz end date) and the CV (email, English level) so every source agrees.

**Commands for you to run yourself (I did not run them):**

```bash
# See which migrations exist and which are applied to your local database
dotnet ef migrations list -p Data -s Presentation.Api

# Apply pending migrations (e.g. AddProfileDisplayName) to your local database
dotnet ef database update -p Data -s Presentation.Api

# Docker: the API applies migrations itself at startup
docker compose up -d --build api

# Optional: update the EF tool to match EF Core 11
dotnet tool update --global dotnet-ef

# Seed checks (after fixing R2), against an isolated PostgreSQL only
SEED_TEST_CONNECTION='Host=127.0.0.1;Port=5432;Username=postgres;Password=...' \
  dotnet run --project tests/ResumeSeedChecks
```

## 12. Questions requiring your approval

> **Answered on 2026-12-09.** See §14.2 for the decisions. Still open: the status of AryanaTools, Lernbox and AtomicPlanner, and whether AryanaTools may be named.

1. **Title:** use "Software Engineer / .NET Developer" (de "Softwareentwickler / .NET-Entwickler") in the seed and SEO?
2. **English level:** B2, C1 or C2? (The model has no "Excellent".)
3. **Shiraz University:** "Computer Science" or "Computer Engineering"? Did you graduate in 2026 (EndDate 2026) or is it ongoing (EndDate empty)?
4. **Islamic Azad degree:** keep "B.Eng., Aerospace Engineering" (CV)?
5. **DeutschRoom:** is it a team project? If yes, what is your role? May I add Unity as a skill and October 2026 as the start date?
6. **ContinualETC:** keep the detailed abstract (IEEE manuscript, Python/pandas, five classes, handshake indicators) or use the neutral version?
7. **Extra skills from GitHub** (Python, JavaScript, Blazor, Linux, CQRS & Event Sourcing, TDD): which have you used professionally, which only in projects, which not at all?
8. **Portfolio project:** rename to "SinaHM — personal portfolio" and set WebsiteUrl once sinahm.de is live?
9. **Wording:** accept the proposed AboutMe, Description, Starbucks and volunteering texts (§5.8)?
10. **`IsAvailable`:** should the hero show "Available for opportunities"?
11. **Existing database:** update it through admin API requests (recommended), or only change the seed for fresh databases?
12. **SinaHM portfolio project:** it isn't in your list of ten. Remove it from the seed, or keep it as an eleventh project?
13. **Lernbox, AtomicPlanner, AryanaTools, LOTUS Customer Club:** ✅ described by you (§13.5–13.9). Please answer each project's "Please confirm" list (features, status, dates, your role, whether the client may be named).
14. **SohrevardiSchool:** ✅ described by you (§13.6). Which technology and which years? Was it live?
15. **Sprachschule Berger:** may the public text name the client and link `https://www.sprachschuleberger.com`? Should the CV and seed say "ASP.NET Core MVC" and ".NET 10" instead of "Razor Pages" and ".resx"? Is the project still maintained?
16. **TourAntalya:** a client project or a personal/portfolio project? Was it ever deployed? Remove the student number from the README before linking the repository?
17. **PaperToUnity:** public name "PaperToWorld" or "PaperToUnity"? Which university course is it for? May the private repository stay unlinked?
18. **ContinualETC:** one Research record only (recommended), or also a Project card? May the co-author named in the manuscript draft be shown publicly?
19. **Featured projects:** accept the suggestions in §13.12?


---

## 13. Project portfolio (ten projects)

Rules followed:
- Every statement comes from source code, documentation or git history that I read.
- Planned work is labelled as planned.
- Nothing was inferred from a project name alone.
- No private repository URLs, credentials or customer data are included.

Word counts: short descriptions are 30–50 words, detailed descriptions 100–150 (English; German and Persian carry the same content).

### 13.0 Where each project was found

| # | Project | Found | Evidence | Result |
|---|---|---|---|---|
| 1 | DeutschRoom | public GitHub `sinahajian/DeutschRoom` + local `~/Desktop/Uni/DeutschRoom` | 20 commits 2026-10-31 → 2026-12-07, GDD in 3 languages, 55 C# scripts | ✅ full content |
| 2 | ContinualETC | public GitHub `continual-etc-dataset-analysis` (README only) + local `~/Documents/ContinualETC` + manuscript draft `~/Desktop/Uni/ContinueETC_docs/` | analysis script, dataset, IEEE draft | ✅ full content (research) |
| 3 | Sprachschule Berger | local `~/spr/sprachschuleberger` (private repo, URL not shown) | 65 commits 2025-10-25 → 2026-12-05, ASP.NET Core MVC app | ✅ full content |
| 4 | TourAntalya | public GitHub `sinahajian/TourAntlya` (spelling!) + older public `Uni` + local `~/TourAntalya`, `~/TourAntalyaNew`, `~/Desktop/projecte/C#/Tour/Anbalya.com` | 26 commits 2025-09-26 → 2026-02-04 | ✅ full content |
| 5 | Lernbox | described by you (Flutter + .NET + MongoDB, AnkiApp-style flashcards); public repo `Lerni` is empty | owner description | ✅ texts (PROVIDED BY OWNER) |
| 6 | SohrevardiSchool | described by you (school platform, Isfahan); local copy is only a Blazor starter | owner description | ✅ texts (PROVIDED BY OWNER) |
| 7 | AtomicPlanner | described by you (Flutter planner / pro to-do app) | owner description | ✅ texts (PROVIDED BY OWNER) |
| 8 | AryanaTools | described by you (tools company website, Blazor + .NET, Onion Architecture) | owner description | ✅ texts (PROVIDED BY OWNER) |
| 9 | LOTUS Customer Club | described by you (customer club for LOTUS) | owner description | ✅ texts (PROVIDED BY OWNER) |
| 10 | PaperToUnity | local `~/Desktop/Uni/Uni_paper_to_unity_project` ("PaperToWorld" Unity package), private repo `Uni_Project_ObjectDetector` (URL not shown) | 5 commits 2026-11-27 → 2026-12-07, README, ARCHITECTURE, VALIDATION, PLATFORMS | ✅ full content |

Other local projects, not in your list: `SinLan` (public repo `Sinlan`, vocabulary API to-do list), `ShopProj` (private repo `Shopy`), `reac-app`. None were added.

---

### 13.1 DeutschRoom

| Field | Value | Status |
|---|---|---|
| Professional subtitle | 3D German-learning game built with Unity | VERIFIED |
| Business purpose | Learn German through everyday actions in a virtual home instead of word lists | VERIFIED (GDD) |
| Languages | C# (game), Python (content/tooling scripts in `Tools`) | VERIFIED (repo languages) |
| Frameworks | Unity 6 with the Universal Render Pipeline (URP) | VERIFIED (GDD) |
| Database | none; progress is saved on the device | VERIFIED |
| Architecture | Unity component scripts (`Assets/scripts`, 55 files); course progression in `LearningProgress.cs`; rooms, objects and vocabulary in JSON content files | VERIFIED |
| My role | Design and development. Sole committer in the Git history. The seed's "team project" is **UNVERIFIED** | NEEDS APPROVAL |
| Status | In development, not released | VERIFIED |
| Dates | started 2026-10 (first commit 2026-10-31); ongoing | VERIFIED (git) |
| GitHub | https://github.com/sinahajian/DeutschRoom (public) | VERIFIED |
| Live URL | none | – |
| Screenshots | 72 images in `Documentation/Presentation/assets` and `Documentation/VisualReview` (e.g. kitchen, bedroom, bathroom). Copy 3–4 into `SinaHM.Web/public/media/projects/deutschroom/` | VERIFIED (available) |
| Category (`ProjectType`) | Personal | suggestion |
| Featured | **Yes** | suggestion |

**Implemented (per GDD and code):**
- Explore a furnished 3D home.
- Choose a support language.
- Instructions as text or audio.
- Task-based course with 428 tasks, from object names to grammar exercises and multi-step household scenarios.
- Feedback that explains errors without revealing the answer.
- A map with target hints.
- Progress and object positions saved on the device.
- Free practice after the course.
- Touch and mouse/keyboard controls.

**Planned / not verified:** release builds, store or web distribution, team members.

**Technical challenges and achievements:**
- Task completion checks the actual target object, the order of actions and the final states (for example placing an object correctly or switching a device), not just whether the object was seen.
- Content is data-driven (JSON files) and documented in three languages.

**Public texts**

- **EN subtitle:** 3D German-learning game built with Unity
- **EN short (44 words):** DeutschRoom is a 3D game for learning German through everyday tasks in a virtual home. Players read or listen to instructions, find objects and carry out actions, building from vocabulary to grammar and household situations. Built with Unity 6 and C#; still in development.
- **EN detailed (149 words):** DeutschRoom teaches German through action rather than word lists. The player explores a furnished 3D home, chooses a support language and receives each instruction as text or audio. Every task has a concrete target: find the spoon, put an object in the right place or change the state of a device. The course starts with object names and gradually moves to grammar exercises and multi-step household scenarios; it currently contains 428 tasks. Wrong answers explain the mistake without revealing the solution, and a map and instruction translations help when the player is stuck. Progress and object positions are saved on the device, and free practice remains available after the course. The game runs with touch or mouse-and-keyboard controls. Rooms, objects and vocabulary are kept in structured data files, and the design is documented in English, German and Persian. The game is in active development and has not been released.

- **DE Untertitel:** 3D-Lernspiel für Deutsch, entwickelt mit Unity
- **DE kurz:** DeutschRoom ist ein 3D-Spiel, mit dem man Deutsch durch Alltagsaufgaben in einer virtuellen Wohnung lernt. Spielende lesen oder hören Anweisungen, finden Gegenstände und führen Handlungen aus – vom Wortschatz bis zu Grammatik und Alltagssituationen. Entwickelt mit Unity 6 und C#; noch in Entwicklung.
- **DE ausführlich:** DeutschRoom vermittelt Deutsch durch Handeln statt durch Wortlisten. Spielende erkunden eine eingerichtete 3D-Wohnung, wählen eine Hilfssprache und erhalten jede Anweisung als Text oder Audio. Jede Aufgabe hat ein konkretes Ziel: den Löffel finden, einen Gegenstand an den richtigen Platz stellen oder ein Gerät ein- und ausschalten. Der Lernpfad beginnt mit den Namen von Gegenständen und führt schrittweise zu Grammatikübungen und mehrstufigen Alltagssituationen im Haushalt; derzeit umfasst er 428 Aufgaben. Falsche Antworten erklären den Fehler, ohne die Lösung zu verraten; eine Karte und übersetzte Anweisungen helfen weiter. Fortschritt und Positionen der Gegenstände werden auf dem Gerät gespeichert, und nach dem Kurs bleibt freies Üben möglich. Das Spiel lässt sich per Touch oder mit Maus und Tastatur steuern. Räume, Gegenstände und Wortschatz liegen in strukturierten Datendateien; das Design ist auf Deutsch, Englisch und Persisch dokumentiert. Das Spiel ist in aktiver Entwicklung und noch nicht veröffentlicht.

- **FA زیرعنوان:** بازی سه‌بعدی آموزش زبان آلمانی با Unity
- **FA کوتاه:** DeutschRoom یک بازی سه‌بعدی برای یادگیری زبان آلمانی از طریق کارهای روزمره در یک خانهٔ مجازی است. بازیکن دستورها را می‌خواند یا می‌شنود، وسایل را پیدا می‌کند و کار خواسته‌شده را انجام می‌دهد؛ از واژگان تا دستور زبان و موقعیت‌های روزمره. ساخته‌شده با Unity 6 و C#؛ در حال توسعه.
- **FA کامل:** DeutschRoom زبان آلمانی را به‌جای فهرست واژه‌ها، از راه انجام کار آموزش می‌دهد. بازیکن در یک خانهٔ سه‌بعدی مبله می‌گردد، زبان راهنما را انتخاب می‌کند و هر دستور را به‌صورت متن یا صدا دریافت می‌کند. هر وظیفه هدف مشخصی دارد: پیدا کردن قاشق، گذاشتن وسیله در جای درست یا تغییر وضعیت یک دستگاه. مسیر درسی با نام اشیا آغاز می‌شود و به‌تدریج به تمرین‌های دستور زبان و موقعیت‌های چندمرحله‌ای خانگی می‌رسد و اکنون ۴۲۸ وظیفه دارد. پاسخ نادرست، خطا را توضیح می‌دهد بی‌آنکه جواب را لو بدهد و نقشه و ترجمهٔ دستورها به بازیکن کمک می‌کنند. پیشرفت و جای اشیا روی دستگاه ذخیره می‌شود و پس از پایان دوره، تمرین آزاد در دسترس است. بازی با لمس یا ماوس و صفحه‌کلید کنترل می‌شود. اتاق‌ها، اشیا و واژگان در فایل‌های دادهٔ ساختاریافته نگهداری می‌شوند و طراحی بازی به فارسی، انگلیسی و آلمانی مستند شده است. بازی در حال توسعه است و هنوز منتشر نشده است.

**Seed mapping:** existing `Project` (DeutschRoom) in `ResumeCurrentWork.cs`:
- Replace `Overview`/`Description` with the texts above; overview = short text.
- `StartDate` 2026-10-01 (NEEDS APPROVAL).
- Add a `Unity` skill.

---

### 13.2 ContinualETC (research)

| Field | Value | Status |
|---|---|---|
| Professional subtitle | Continual learning for encrypted network traffic classification | VERIFIED |
| Manuscript working title | "ContinualETC: SHAP-Guided Replay for Continual Encrypted Traffic Classification" (IEEE conference template) | VERIFIED (draft) |
| Business / research purpose | Classify encrypted traffic when new traffic classes appear over time | VERIFIED (topic) |
| Languages / libraries | Python, pandas | VERIFIED (`inspect_data.py`) |
| Dataset | BCCC-DarkNet-2025 (York University), `MultiTotalDS.csv`: 7,921 flows, 475 columns, five classes (ZeroNet 2,327 · I2P 2,099 · VPN 2,081 · Tor 1,258 · Freenet 156) | VERIFIED |
| Database | none (CSV) | – |
| Architecture | analysis script; no model code yet | VERIFIED |
| My role | Author. The draft lists you (Department of Computer Engineering, Shiraz) and one co-author; the co-author's affiliation is not filled in | VERIFIED / NEEDS APPROVAL (naming the co-author) |
| Status | **Ongoing research. The manuscript is an early draft (only the dataset section is written). Not submitted, not published.** ORCID lists 0 works | VERIFIED |
| Dates | first commit 2026-11-24; draft edited 2026-12-01; ongoing | VERIFIED |
| GitHub | https://github.com/sinahajian/continual-etc-dataset-analysis (public; **only the README is pushed**, the script and data are staged locally but not committed) | VERIFIED |
| Live URL / screenshots | none | – |
| Category | Research record (`Research`, status InProgress) | suggestion |
| Featured | n/a (research section) | – |

**Implemented:**
- Class-distribution analysis showing strong imbalance (Freenet 1.97%, ZeroNet 29.38%).
- A data-quality check: `handshake_duration` and `delta_start` carry the marker "not a complete handshake" in the same 4,242 of 7,921 rows (53.55%).
- In the remaining rows, both fields are complete, finite numbers (ranges 0.0004–9.3315 and −6.3307–14.3398).

**Planned (title only, not implemented):**
- The SHAP-guided replay method.
- Preprocessing, experiments, results.

**Technical challenges:** heavy class imbalance and partly incomplete handshake features in the dataset.

**Public texts**

- **EN subtitle:** Continual learning for encrypted network traffic classification
- **EN short (42 words):** ContinualETC is ongoing research on continual learning for encrypted network traffic classification. The goal is a classifier that learns new traffic classes without forgetting earlier ones. Current work covers dataset analysis and data-quality checks; the method and results are not yet published.
- **EN detailed (≈132 words):** Encrypted traffic hides packet contents, so classifiers must rely on flow statistics, and new kinds of traffic keep appearing. ContinualETC studies continual learning for this problem: adding new traffic classes to a model without forgetting earlier ones. The working title of the manuscript, "SHAP-Guided Replay for Continual Encrypted Traffic Classification", names the planned approach. So far, the work uses the public BCCC-DarkNet-2025 dataset (7,921 labelled flows in five classes: ZeroNet, I2P, VPN, Tor and Freenet). An analysis in Python and pandas documented the strong class imbalance and checked the handshake fields: 53.55% of flows are marked as incomplete handshakes in both fields, and all remaining values are valid numbers. The IEEE-format manuscript is an early draft; no method results have been produced or published yet.

- **DE Untertitel:** Kontinuierliches Lernen zur Klassifikation verschlüsselten Netzwerkverkehrs
- **DE kurz:** ContinualETC ist ein laufendes Forschungsprojekt zum kontinuierlichen Lernen für die Klassifikation verschlüsselten Netzwerkverkehrs. Ziel ist ein Klassifikator, der neue Verkehrsklassen lernt, ohne frühere zu vergessen. Bisher umfasst die Arbeit Datensatzanalyse und Datenqualitätsprüfungen; Methode und Ergebnisse sind noch nicht veröffentlicht.
- **DE ausführlich:** Verschlüsselter Datenverkehr verbirgt die Paketinhalte, daher müssen Klassifikatoren mit Flussstatistiken arbeiten – und es entstehen laufend neue Verkehrsarten. ContinualETC untersucht kontinuierliches Lernen für dieses Problem: neue Verkehrsklassen in ein Modell aufnehmen, ohne frühere zu vergessen. Der Arbeitstitel des Manuskripts, „SHAP-Guided Replay for Continual Encrypted Traffic Classification“, benennt den geplanten Ansatz. Bisher nutzt die Arbeit den öffentlichen Datensatz BCCC-DarkNet-2025 (7.921 gelabelte Flüsse in fünf Klassen: ZeroNet, I2P, VPN, Tor und Freenet). Eine Analyse mit Python und pandas dokumentierte das starke Klassenungleichgewicht und prüfte die Handshake-Felder: 53,55 % der Flüsse sind in beiden Feldern als unvollständiger Handshake markiert, alle übrigen Werte sind gültige Zahlen. Das Manuskript im IEEE-Format ist ein früher Entwurf; Ergebnisse der Methode liegen noch nicht vor und wurden nicht veröffentlicht.

- **FA زیرعنوان:** یادگیری مستمر برای طبقه‌بندی ترافیک رمزگذاری‌شدهٔ شبکه
- **FA کوتاه:** ContinualETC پژوهشی در حال انجام دربارهٔ یادگیری مستمر برای طبقه‌بندی ترافیک رمزگذاری‌شدهٔ شبکه است. هدف، مدلی است که کلاس‌های جدید ترافیک را بدون فراموش‌کردن کلاس‌های قبلی یاد بگیرد. کار فعلی شامل تحلیل مجموعه‌داده و بررسی کیفیت داده است؛ روش و نتایج هنوز منتشر نشده‌اند.
- **FA کامل:** ترافیک رمزگذاری‌شده محتوای بسته‌ها را پنهان می‌کند؛ بنابراین مدل‌های طبقه‌بندی باید به آمار جریان‌ها تکیه کنند و انواع تازهٔ ترافیک هم پیوسته پدید می‌آیند. ContinualETC یادگیری مستمر را برای این مسئله بررسی می‌کند: افزودن کلاس‌های جدید ترافیک به مدل بدون فراموش‌کردن کلاس‌های قبلی. عنوان کاری مقاله، «SHAP-Guided Replay for Continual Encrypted Traffic Classification»، رویکرد برنامه‌ریزی‌شده را نام می‌برد. تاکنون از مجموعه‌دادهٔ عمومی BCCC-DarkNet-2025 استفاده شده است (۷٬۹۲۱ جریان برچسب‌دار در پنج کلاس: ZeroNet، I2P، VPN، Tor و Freenet). تحلیلی با Python و pandas عدم توازن شدید کلاس‌ها را مستند کرد و فیلدهای دست‌دهی را بررسی کرد: ۵۳٫۵۵٪ جریان‌ها در هر دو فیلد با نشان «دست‌دهی ناقص» مشخص شده‌اند و همهٔ مقادیر دیگر عدد معتبرند. مقاله در قالب IEEE پیش‌نویسی اولیه است و هنوز نتیجه‌ای از روش تولید یا منتشر نشده است.

**Seed mapping:**
- Keep the **single existing `Research` record** in `ResumeCurrentWork.cs`; replace `Abstract` with the detailed text and the title with "ContinualETC: Continual Learning for Encrypted Traffic Classification".
- **No duplicate `Project` record** (recommended). The About text already names it. If you want a project card, a `Project` of type `Academic` that links the same GitHub repo would be a second record; approve explicitly.

**Risk:**
- Before committing `data/raw/MultiTotalDS.csv` (26.6 MB) to a public repository, check that the BCCC dataset licence allows redistribution. Linking the dataset is the safer option.
- The repository's public text should state that the analysis code is not pushed yet, or you should push `inspect_data.py` first.

---

### 13.3 Sprachschule Berger

| Field | Value | Status |
|---|---|---|
| Professional subtitle | School management and learning platform for a language school in Cologne | VERIFIED |
| Business purpose | One system for the school's public website, course sales and daily administration | VERIFIED (code) |
| Languages | C#, Razor (CSHTML), JavaScript, CSS | VERIFIED |
| Frameworks / libraries | ASP.NET Core **MVC** (target **.NET 10**), Entity Framework Core 9 + Npgsql, Bootstrap, QuestPDF + LaTeX-based PDF service, QRCoder, SkiaSharp/Svg.Skia, Resend + SMTP email, DeepL API (translation), Google Gemini API (vocabulary) | VERIFIED |
| Database | PostgreSQL (≈ 45 tables, e.g. courses, chapters, students, teachers, registrations, accommodation, payments, documents, newsletters) | VERIFIED |
| Architecture | Layered MVC: controllers → services → repositories → EF Core `DbContext`; view models; background service for payment reminders; cookie authentication with roles Student, Teacher, Admin, SuperAdmin | VERIFIED |
| My role | Developer of the whole application. Sole committer (65 commits). The CV says "project-based collaboration" | VERIFIED |
| Status | Completed (CV) and live; maintenance commits until 2026-12 | VERIFIED / CONFLICTING (end date) |
| Dates | CV: 09/2025 – 02/2026; git: 2025-10-25 → 2026-12-05 | CONFLICTING |
| GitHub | private, **not shown** | – |
| Live URL | https://www.sprachschuleberger.com (configured in the code as the site URL; the domain responds) | VERIFIED / NEEDS APPROVAL to publish |
| Screenshots | none of the application. Screenshots of public pages could be taken from the live site (your approval; never admin or student data) | MISSING |
| Category | Commercial (or Freelance, if you invoiced as a freelancer) | NEEDS APPROVAL |
| Featured | **Yes** | suggestion |

**Implemented (controllers, views, services):**
- **Public website:**
  - course catalogue and course pages
  - registration for fixed and flexible courses with price tiers
  - accommodation offers with photos and availability
  - trial-lesson booking
  - blog, grammar articles and grammar tests
  - contact form with automatic replies
  - newsletter sign-up
  - CMS pages, menus and slides
  - SEO metadata and sitemap
- **Student portal:** dashboard, course chapters, exercises, vocabulary practice and history, grammar walkthroughs, documents.
- **Teacher portal:** courses and students, chapter creation, grammar articles, teaching resources, student answers, course notes.
- **Administration:**
  - enrolments and attendance
  - payments and student accounts
  - discounts and newsletter campaigns
  - course and accommodation invoices
  - document templates and branding
  - QR-based document verification
  - registration templates and email settings
  - localization management
  - a super-admin area
- **Background job:** automatic payment reminders.
- **Localization:** 16 interface languages (default German) via a JSON translation file and the DeepL API.

**Not verified / don't claim:** Razor Pages and `.resx` (the CV wording; the code uses MVC and JSON); traffic or business results.

**Technical challenges and achievements:**
- One codebase serves the public site, three portals and back-office finance.
- Generated PDF documents carry QR codes that can be checked online.
- Automatic translation into 16 languages.
- A background reminder service.

**Public texts**

- **EN subtitle:** School management and learning platform for a language school in Cologne
- **EN short (42 words):** A web platform for Sprachschule Berger in Cologne that combines the school's public website, online course registration and accommodation offers with student and teacher portals, invoicing and document management. Built with ASP.NET Core MVC, Entity Framework Core and PostgreSQL; live at sprachschuleberger.com.
- **EN detailed (≈140 words):** Sprachschule Berger needed one system for its website and its daily school administration. I developed an ASP.NET Core MVC application with Entity Framework Core and PostgreSQL, packaged with Docker. Visitors can browse courses, register for fixed or flexible courses with price tiers, book trial lessons and request accommodation. Students get a portal with course chapters, exercises, vocabulary practice, grammar walkthroughs and their documents. Teachers manage chapters, resources, grammar articles and student answers. Administrators handle enrolments, attendance, payments, student accounts, discounts, newsletters, blog posts and website content. The system creates invoices and student documents as PDF files with QR codes for verification, sends automatic payment reminders and offers 16 interface languages, with automatic translation through DeepL. Role-based access separates students, teachers, administrators and a super administrator.

- **DE Untertitel:** Verwaltungs- und Lernplattform für eine Sprachschule in Köln
- **DE kurz:** Eine Webplattform für die Sprachschule Berger in Köln, die Website, Online-Kursanmeldung und Unterkunftsangebote mit Schüler- und Lehrerportal, Rechnungsstellung und Dokumentenverwaltung verbindet. Entwickelt mit ASP.NET Core MVC, Entity Framework Core und PostgreSQL; online unter sprachschuleberger.com.
- **DE ausführlich:** Die Sprachschule Berger brauchte ein System für ihre Website und die tägliche Schulverwaltung. Ich habe eine ASP.NET-Core-MVC-Anwendung mit Entity Framework Core und PostgreSQL entwickelt, bereitgestellt mit Docker. Besucher können Kurse ansehen, sich für feste oder flexible Kurse mit Preisstaffeln anmelden, Probestunden buchen und Unterkünfte anfragen. Schülerinnen und Schüler erhalten ein Portal mit Kurskapiteln, Übungen, Vokabeltraining, Grammatik-Erklärungen und ihren Dokumenten. Lehrkräfte verwalten Kapitel, Materialien, Grammatikartikel und Antworten der Lernenden. Die Verwaltung bearbeitet Anmeldungen, Anwesenheit, Zahlungen, Schülerkonten, Rabatte, Newsletter, Blogbeiträge und Website-Inhalte. Das System erstellt Rechnungen und Schülerdokumente als PDF mit QR-Code zur Prüfung, verschickt automatische Zahlungserinnerungen und bietet 16 Oberflächensprachen mit automatischer Übersetzung über DeepL. Rollenbasierte Zugriffe trennen Lernende, Lehrkräfte, Administratoren und einen Super-Administrator.

- **FA زیرعنوان:** پلتفرم مدیریت و آموزش برای یک آموزشگاه زبان در کلن
- **FA کوتاه:** پلتفرمی وب برای آموزشگاه زبان Berger در کلن که وب‌سایت عمومی، ثبت‌نام آنلاین دوره‌ها و پیشنهادهای اقامت را با پنل دانش‌آموز و معلم، صدور صورت‌حساب و مدیریت اسناد یکجا می‌کند. ساخته‌شده با ASP.NET Core MVC، Entity Framework Core و PostgreSQL؛ فعال در sprachschuleberger.com.
- **FA کامل:** آموزشگاه زبان Berger به یک سامانهٔ واحد برای وب‌سایت و امور روزانهٔ مدرسه نیاز داشت. من یک برنامهٔ ASP.NET Core MVC با Entity Framework Core و PostgreSQL توسعه دادم که با Docker اجرا می‌شود. بازدیدکنندگان دوره‌ها را می‌بینند، در دوره‌های ثابت یا منعطف با سطوح قیمتی ثبت‌نام می‌کنند، جلسهٔ آزمایشی رزرو می‌کنند و اقامت درخواست می‌دهند. دانش‌آموزان پنلی با فصل‌های درسی، تمرین‌ها، تمرین واژگان، توضیح دستور زبان و اسناد خود دارند. معلمان فصل‌ها، منابع آموزشی، مقاله‌های دستوری و پاسخ‌های دانش‌آموزان را مدیریت می‌کنند. مدیران ثبت‌نام‌ها، حضور و غیاب، پرداخت‌ها، حساب دانش‌آموزان، تخفیف‌ها، خبرنامه، بلاگ و محتوای سایت را اداره می‌کنند. سامانه صورت‌حساب‌ها و اسناد دانش‌آموزی را به‌صورت PDF با کد QR برای تأیید می‌سازد، یادآوری پرداخت را خودکار می‌فرستد و ۱۶ زبان رابط کاربری با ترجمهٔ خودکار DeepL دارد. دسترسی‌ها بر اساس نقش برای دانش‌آموز، معلم، مدیر و مدیر ارشد جدا شده است.

**Seed mapping:**
- Existing `Project` (Berger) in `ResumeProjectsAndEducation.cs`: replace the texts and set `WebsiteUrl` (after approval).
- Technology skills: ASP.NET Core MVC, EF Core, PostgreSQL, Docker, Bootstrap. Replace Razor Pages if you confirm.
- `WorkExperience` (Berger) bullets: replace "Razor Pages" and ".resx" if you confirm (CV correction).

---

### 13.4 TourAntalya

| Field | Value | Status |
|---|---|---|
| Professional subtitle | Tour booking website with online payment | VERIFIED |
| Business purpose | Sell tours in Antalya (tours, boat trips, experiences) online. The site's default description: "Discover Antalya tours, boat trips, and curated experiences" | VERIFIED |
| Languages | C#, Razor, JavaScript, CSS/SCSS | VERIFIED |
| Frameworks / libraries | ASP.NET Core MVC (.NET 9), Entity Framework Core + Npgsql, PayPal Server SDK, PdfSharpCore + HtmlRenderer (PDF invoices), Colorlib HTML template for the public design | VERIFIED |
| Database | PostgreSQL (Docker Compose) | VERIFIED |
| Architecture | MVC with repository interfaces and implementations, DTO/view models, an email sender service, an invoice document service and a custom tag helper | VERIFIED |
| My role | Developer. Sole committer (26 commits) | VERIFIED |
| Status | Last change 2026-02-04. **No live deployment found.** A Clean-Architecture rewrite was started in `~/TourAntalyaNew` (.NET 10, 8 projects, only 11 source files: **planned**, not implemented). An earlier prototype `Anbalya.com` (.NET 7, MongoDB, 2025) also exists | VERIFIED |
| Dates | 2025-09-26 → 2026-02-04 | VERIFIED (git) |
| GitHub | https://github.com/sinahajian/TourAntlya (public). ⚠️ the README shows a student number; rename the repo to `TourAntalya` and clean the README before linking | VERIFIED / NEEDS APPROVAL |
| Live URL | none found | – |
| Screenshots | none in the repository (only template images). Need to be taken from a local run | MISSING |
| Category | Personal (or Freelance/Commercial if it was for a client: unknown) | NEEDS APPROVAL |
| Featured | No (until a deployment or screenshots exist) | suggestion |

**Implemented:**
- **Public site:**
  - home page with banners, categories, facilities, accommodation and testimonial sections
  - tour and category pages
  - booking form with reservation
  - PayPal payment with success/cancel pages
  - confirmation or failure emails
  - PDF invoice
  - reservation confirmation page
  - contact form with email notification
  - robots.txt and XML sitemap
  - language switcher with resource files for six languages (English default, German, Persian, Arabic, Polish, Russian)
- **Manager area:**
  - login and dashboard
  - add and edit tours, including weekdays
  - reservations and contact messages
  - landing-page, about and facility content
  - payment options, PayPal and invoice settings
  - email server settings

**Planned:** the Clean-Architecture rewrite (`TourAntalyaNew`).

**Technical challenges and achievements:** a complete booking-to-payment flow (reservation → PayPal → email → PDF invoice) with all business settings editable by managers instead of hard-coded.

**Public texts**

- **EN subtitle:** Tour booking website with online payment
- **EN short (46 words):** A multilingual website for selling tours in Antalya: visitors browse tours by category, book a date and pay online with PayPal, then receive a confirmation email and a PDF invoice. Managers maintain tours, reservations and site content in a protected area. Built with ASP.NET Core MVC and PostgreSQL.
- **EN detailed (≈146 words):** TourAntalya is a booking website for tours, boat trips and experiences in Antalya. Visitors browse tours and categories, read tour details and facilities, choose a date and submit a reservation. Payment runs through PayPal with separate success and cancellation flows; the system then sends confirmation or failure emails and creates a PDF invoice. A protected manager area covers tours (including the weekdays a tour runs), reservations, contact messages, landing-page, about and facility content, payment options, PayPal and invoice settings, and email server settings. A language switcher and resource files support six languages: English, German, Persian, Arabic, Polish and Russian. The site also provides robots.txt and an XML sitemap. It is built with ASP.NET Core MVC on .NET 9, Entity Framework Core and PostgreSQL, and runs in Docker. The public design is based on a Colorlib template.

- **DE Untertitel:** Buchungswebsite für Touren mit Online-Zahlung
- **DE kurz:** Eine mehrsprachige Website für Touren in Antalya: Besucher finden Touren nach Kategorien, buchen einen Termin, zahlen online mit PayPal und erhalten eine Bestätigungs-E-Mail sowie eine PDF-Rechnung. Im geschützten Bereich pflegen Manager Touren, Reservierungen und Inhalte. Entwickelt mit ASP.NET Core MVC und PostgreSQL.
- **DE ausführlich:** TourAntalya ist eine Buchungswebsite für Touren, Bootsausflüge und Erlebnisse in Antalya. Besucher durchsuchen Touren und Kategorien, lesen Details und Ausstattungsmerkmale, wählen einen Termin und senden eine Reservierung. Die Zahlung läuft über PayPal mit getrennten Abläufen für Erfolg und Abbruch; anschließend verschickt das System Bestätigungs- oder Fehler-E-Mails und erstellt eine PDF-Rechnung. Ein geschützter Managerbereich umfasst Touren (einschließlich der Wochentage, an denen sie stattfinden), Reservierungen, Kontaktanfragen, Inhalte für Startseite, „Über uns“ und Ausstattung, Zahlungsoptionen, PayPal- und Rechnungseinstellungen sowie E-Mail-Server-Einstellungen. Ein Sprachumschalter und Ressourcendateien unterstützen sechs Sprachen: Englisch, Deutsch, Persisch, Arabisch, Polnisch und Russisch. Außerdem stellt die Website robots.txt und eine XML-Sitemap bereit. Sie basiert auf ASP.NET Core MVC mit .NET 9, Entity Framework Core und PostgreSQL und läuft in Docker. Das öffentliche Design beruht auf einer Colorlib-Vorlage.

- **FA زیرعنوان:** وب‌سایت رزرو تور با پرداخت آنلاین
- **FA کوتاه:** وب‌سایتی چندزبانه برای فروش تورهای آنتالیا: بازدیدکننده تورها را بر اساس دسته‌بندی می‌بیند، تاریخ را رزرو می‌کند، با PayPal پرداخت می‌کند و ایمیل تأیید و فاکتور PDF دریافت می‌کند. مدیران تورها، رزروها و محتوای سایت را در بخش محافظت‌شده مدیریت می‌کنند. ساخته‌شده با ASP.NET Core MVC و PostgreSQL.
- **FA کامل:** TourAntalya وب‌سایت رزرو تور، گشت دریایی و تجربه‌های گردشگری در آنتالیا است. بازدیدکنندگان تورها و دسته‌ها را مرور می‌کنند، جزئیات و امکانات هر تور را می‌خوانند، تاریخ را انتخاب می‌کنند و درخواست رزرو می‌فرستند. پرداخت از طریق PayPal با مسیرهای جداگانه برای موفقیت و لغو انجام می‌شود؛ سپس سامانه ایمیل تأیید یا خطا می‌فرستد و فاکتور PDF می‌سازد. بخش محافظت‌شدهٔ مدیران شامل تورها (همراه با روزهای برگزاری در هفته)، رزروها، پیام‌های تماس، محتوای صفحهٔ اصلی، «دربارهٔ ما» و امکانات، گزینه‌های پرداخت، تنظیمات PayPal و فاکتور و تنظیمات سرور ایمیل است. انتخاب‌گر زبان و فایل‌های منبع از شش زبان پشتیبانی می‌کنند: انگلیسی، آلمانی، فارسی، عربی، لهستانی و روسی. سایت robots.txt و نقشهٔ XML هم دارد. این سامانه با ASP.NET Core MVC روی ‎.NET 9، Entity Framework Core و PostgreSQL ساخته شده و در Docker اجرا می‌شود. طراحی بخش عمومی بر پایهٔ یک قالب Colorlib است.

**Seed mapping:**
- New `Project` record, status **Completed or Archived (NEEDS APPROVAL)**, `StartDate` 2025-09, `EndDate` 2026-02.
- Skills: ASP.NET Core MVC, EF Core, PostgreSQL, Docker, plus new skills **PayPal**? (or list it only in the text).

---

### 13.5 Lernbox (PROVIDED BY OWNER)

| Field | Value | Status |
|---|---|---|
| Professional subtitle | Flashcard learning app with Flutter and .NET | PROVIDED BY OWNER |
| Business purpose | Help learners memorise content with flashcards, in the style of AnkiApp | PROVIDED BY OWNER |
| Languages | Dart (Flutter), C# (.NET) | PROVIDED BY OWNER |
| Frameworks | Flutter (mobile app), .NET (backend) | PROVIDED BY OWNER |
| Database | MongoDB | PROVIDED BY OWNER |
| Architecture | Flutter client + .NET backend + MongoDB | PROVIDED BY OWNER |
| My role | to confirm (whole app? backend only?) | NEEDS APPROVAL |
| Status / dates | to confirm (the public `Lerni` repo has only an empty solution file, last push 2026-01-11) | NEEDS APPROVAL |
| GitHub / live URL / screenshots | none found | MISSING |
| Category / featured | Personal · not featured until screenshots exist | suggestion |

**Please confirm before I add these to the text:**
- spaced-repetition scheduling (AnkiApp's core feature)
- user accounts and sync
- shared decks
- images or audio on cards
- target platforms (Android, iOS)

**Public texts**

- **EN subtitle:** Flashcard learning app with Flutter and .NET
- **EN short (44 words):** Lernbox – German for "learning box" – is a flashcard app in the style of AnkiApp. Learners collect what they want to remember in card decks and review them regularly until it sticks. A Flutter mobile app works with a .NET backend that stores the data in MongoDB.
- **EN detailed (≈130 words):** Lernbox helps learners remember what they study by turning it into flashcards. Each card holds a question or term on one side and the answer on the other, and cards are organised into decks by topic. Instead of reading material once and forgetting it, learners work through their decks in short, regular review sessions until the knowledge stays. The app follows the proven flashcard approach of AnkiApp and is made for everyday learning on a phone, whether for languages, exams or any other subject. The client is a cross-platform Flutter app with a clean, focused interface. It talks to a backend built with .NET, which manages the decks and cards and stores them in MongoDB, a document database that suits flexible card content.

- **DE Untertitel:** Karteikarten-Lern-App mit Flutter und .NET
- **DE kurz:** Lernbox ist eine Karteikarten-App im Stil von AnkiApp. Lernende sammeln, was sie sich merken wollen, in Kartenstapeln und wiederholen sie regelmäßig, bis das Wissen sitzt. Eine mobile Flutter-App arbeitet mit einem .NET-Backend zusammen, das die Daten in MongoDB speichert.
- **DE ausführlich:** Lernbox hilft dabei, Gelerntes dauerhaft zu behalten, indem es in Karteikarten verwandelt wird. Jede Karte trägt auf der einen Seite eine Frage oder einen Begriff und auf der anderen die Antwort; die Karten sind nach Themen in Stapeln geordnet. Statt Stoff einmal zu lesen und wieder zu vergessen, gehen Lernende ihre Stapel in kurzen, regelmäßigen Wiederholungen durch, bis das Wissen sitzt. Die App folgt dem bewährten Karteikartenprinzip von AnkiApp und ist für das tägliche Lernen auf dem Smartphone gemacht – ob für Sprachen, Prüfungen oder jedes andere Fach. Der Client ist eine plattformübergreifende Flutter-App mit einer klaren, fokussierten Oberfläche. Sie kommuniziert mit einem .NET-Backend, das Stapel und Karten verwaltet und in MongoDB speichert, einer Dokumentendatenbank, die gut zu flexiblen Karteninhalten passt.

- **FA زیرعنوان:** اپلیکیشن یادگیری با فلش‌کارت با Flutter و ‎.NET
- **FA کوتاه:** Lernbox (به آلمانی یعنی «جعبهٔ یادگیری») اپلیکیشنی فلش‌کارتی به سبک AnkiApp است. کاربر آنچه را می‌خواهد به خاطر بسپارد در دسته‌کارت‌ها جمع می‌کند و آن‌ها را مرتب مرور می‌کند تا در ذهنش بماند. اپ موبایل با Flutter ساخته شده و با بک‌اند ‎.NET کار می‌کند که داده‌ها را در MongoDB ذخیره می‌کند.
- **FA کامل:** Lernbox کمک می‌کند آنچه یاد گرفته‌اید ماندگار شود، با تبدیل آن به فلش‌کارت. هر کارت در یک رو پرسش یا واژه و در روی دیگر پاسخ را دارد و کارت‌ها بر اساس موضوع در دسته‌ها مرتب می‌شوند. به‌جای اینکه مطلبی یک بار خوانده و فراموش شود، کاربر دسته‌هایش را در جلسه‌های کوتاه و منظم مرور می‌کند تا دانش در ذهن بماند. این اپ از روش امتحان‌پس‌دادهٔ فلش‌کارت در AnkiApp پیروی می‌کند و برای یادگیری روزانه روی گوشی ساخته شده است؛ برای زبان، آزمون یا هر موضوع دیگر. کلاینت یک اپ چندسکویی Flutter با رابطی ساده و متمرکز است. این اپ با بک‌اندی بر پایهٔ ‎.NET ارتباط دارد که دسته‌ها و کارت‌ها را مدیریت می‌کند و در MongoDB ذخیره می‌کند؛ پایگاه‌داده‌ای سندمحور که برای محتوای انعطاف‌پذیر کارت‌ها مناسب است.

**Seed mapping:** new `Project`, type Personal; status and dates to confirm. Skills: Flutter, Dart, MongoDB (exists), .NET (exists).

---

### 13.6 SohrevardiSchool (PROVIDED BY OWNER)

| Field | Value | Status |
|---|---|---|
| Professional subtitle | School management and learning platform for a school in Isfahan | PROVIDED BY OWNER |
| Business purpose | One digital system for the school's public website, registration, student and teacher portals and administration | PROVIDED BY OWNER |
| Location | Isfahan, Iran | PROVIDED BY OWNER |
| Languages / frameworks / database | to confirm. The only local copy is a Blazor WebAssembly (.NET 7) starter from 2024 | NEEDS APPROVAL |
| My role / status / dates | to confirm | NEEDS APPROVAL |
| GitHub / live URL / screenshots | none found | MISSING |
| Category / featured | Commercial or Freelance · not featured until confirmed | suggestion |

Per your instruction, the public texts describe the school's platform on its own and don't compare it with Sprachschule Berger.

**Please confirm before I add these to the text:**
- the technology stack
- whether payments/invoices and online learning content were included
- the interface language (Persian?)
- whether the site was live

**Public texts**

- **EN subtitle:** School management and learning platform for a school in Isfahan
- **EN short (38 words):** A web platform for Sohrevardi School in Isfahan, Iran. It brings the school's public website, online registration, portals for students and teachers, and the administration's everyday tools together in one system.
- **EN detailed (≈120 words):** Sohrevardi School needed one digital home for its public presence and its everyday organisation. This platform brings both together. Families and students find information about the school and its classes on the public website and can register online. Students have their own portal with their courses and learning materials, and teachers use a separate portal to manage their classes and resources. The school administration works in the same system to handle enrolments and student records, instead of spreading this work across paper forms and separate tools. Access is role-based, so students, teachers and administrators each see exactly what they need. The platform was built for a school in Isfahan, Iran, around the way the school actually works.

- **DE Untertitel:** Verwaltungs- und Lernplattform für eine Schule in Isfahan
- **DE kurz:** Eine Webplattform für die Sohrevardi-Schule in Isfahan (Iran). Sie vereint die Website der Schule, die Online-Anmeldung, Portale für Schüler und Lehrkräfte sowie die täglichen Werkzeuge der Verwaltung in einem System.
- **DE ausführlich:** Die Sohrevardi-Schule brauchte ein gemeinsames digitales Zuhause für ihren öffentlichen Auftritt und ihre tägliche Organisation. Diese Plattform verbindet beides. Familien und Schüler finden auf der Website Informationen über die Schule und ihre Klassen und können sich online anmelden. Schülerinnen und Schüler haben ein eigenes Portal mit ihren Kursen und Lernmaterialien, Lehrkräfte verwalten ihre Klassen und Materialien in einem eigenen Portal. Die Schulverwaltung arbeitet im selben System, um Anmeldungen und Schülerdaten zu bearbeiten, statt die Arbeit auf Papierformulare und verschiedene Werkzeuge zu verteilen. Der Zugriff ist rollenbasiert, sodass Lernende, Lehrkräfte und Verwaltung jeweils genau das sehen, was sie brauchen. Die Plattform wurde für eine Schule in Isfahan im Iran entwickelt – passend zu ihren tatsächlichen Abläufen.

- **FA زیرعنوان:** پلتفرم مدیریت و آموزش برای مدرسه‌ای در اصفهان
- **FA کوتاه:** پلتفرمی وب برای مدرسهٔ سهروردی در اصفهان. وب‌سایت عمومی مدرسه، ثبت‌نام آنلاین، پنل‌های دانش‌آموز و معلم و ابزارهای روزانهٔ کادر اداری را در یک سامانه گرد هم می‌آورد.
- **FA کامل:** مدرسهٔ سهروردی به یک خانهٔ دیجیتال واحد برای حضور عمومی و سازمان‌دهی روزانه‌اش نیاز داشت و این پلتفرم هر دو را یکجا فراهم می‌کند. خانواده‌ها و دانش‌آموزان اطلاعات مدرسه و کلاس‌ها را در وب‌سایت عمومی می‌بینند و می‌توانند آنلاین ثبت‌نام کنند. دانش‌آموزان پنل خودشان را با دوره‌ها و منابع آموزشی دارند و معلمان در پنلی جداگانه کلاس‌ها و منابعشان را مدیریت می‌کنند. کادر اداری مدرسه در همین سامانه ثبت‌نام‌ها و پروندهٔ دانش‌آموزان را رسیدگی می‌کند، به‌جای آنکه کار میان فرم‌های کاغذی و ابزارهای پراکنده تقسیم شود. دسترسی‌ها بر اساس نقش است تا دانش‌آموز، معلم و مدیر هر کدام دقیقاً همان چیزی را ببینند که نیاز دارند. این پلتفرم برای مدرسه‌ای در اصفهان و متناسب با روند واقعی کار آن ساخته شده است.

**Seed mapping:** new `Project`; type, status, dates and skills to confirm.

---

### 13.7 AtomicPlanner (PROVIDED BY OWNER)

| Field | Value | Status |
|---|---|---|
| Professional subtitle | Planner and advanced to-do app built with Flutter | PROVIDED BY OWNER |
| Business purpose | A professional to-do list and planner for organising tasks and days | PROVIDED BY OWNER |
| Languages / frameworks | Dart, Flutter | PROVIDED BY OWNER |
| Backend / database | to confirm (local storage? own API?) | NEEDS APPROVAL |
| My role / status / dates | to confirm | NEEDS APPROVAL |
| GitHub / live URL / screenshots | none found | MISSING |
| Category / featured | Personal · not featured until screenshots exist | suggestion |

**Please confirm before I add these to the text:**
- the features beyond tasks, e.g. projects/lists, due dates, reminders, priorities, calendar view, statistics, sync
- the platforms

**Public texts**

- **EN subtitle:** Planner and advanced to-do app built with Flutter
- **EN short (39 words):** AtomicPlanner is a planning app for people who need more than a basic to-do list. It brings tasks and day planning together in one clean interface, so nothing gets lost. Built as a cross-platform mobile app with Flutter.
- **EN detailed (≈110 words):** AtomicPlanner is a planning app for people who need more than a basic to-do list. It brings tasks and day planning together in one place: users capture what needs to be done, organise it and see at a glance what is still open. The aim is a calm, focused workflow: plan the day, work through the list and mark each task as done. The app is built with Flutter, Google's cross-platform UI toolkit, so one codebase delivers a consistent, responsive interface on different devices. The project puts a clear user experience and a well-structured task model first, ready to grow with further planning features.

- **DE Untertitel:** Planer- und Profi-To-do-App mit Flutter
- **DE kurz:** AtomicPlanner ist eine Planungs-App für alle, denen eine einfache To-do-Liste nicht reicht. Sie verbindet Aufgaben und Tagesplanung in einer klaren Oberfläche, damit nichts verloren geht. Entwickelt als plattformübergreifende mobile App mit Flutter.
- **DE ausführlich:** AtomicPlanner ist eine Planungs-App für alle, denen eine einfache To-do-Liste nicht reicht. Sie bringt Aufgaben und Tagesplanung an einem Ort zusammen: Nutzer erfassen, was zu tun ist, ordnen es und sehen auf einen Blick, was noch offen ist. Ziel ist ein ruhiger, fokussierter Arbeitsablauf: den Tag planen, die Liste abarbeiten und jede Aufgabe als erledigt markieren. Die App ist mit Flutter entwickelt, Googles plattformübergreifendem UI-Toolkit, sodass eine Codebasis eine einheitliche, reaktionsschnelle Oberfläche auf verschiedenen Geräten liefert. Im Mittelpunkt stehen eine klare Bedienung und ein gut strukturiertes Aufgabenmodell, das mit weiteren Planungsfunktionen wachsen kann.

- **FA زیرعنوان:** اپلیکیشن برنامه‌ریزی و فهرست کارهای حرفه‌ای با Flutter
- **FA کوتاه:** AtomicPlanner اپلیکیشن برنامه‌ریزی برای کسانی است که یک فهرست کار ساده برایشان کافی نیست. کارها و برنامهٔ روزانه را در رابطی تمیز کنار هم می‌آورد تا چیزی از قلم نیفتد. ساخته‌شده به‌صورت اپ موبایل چندسکویی با Flutter.
- **FA کامل:** AtomicPlanner اپلیکیشن برنامه‌ریزی برای کسانی است که یک فهرست کار ساده برایشان کافی نیست. کارها و برنامه‌ریزی روزانه را یکجا جمع می‌کند: کاربر کارهای لازم را ثبت می‌کند، آن‌ها را مرتب می‌کند و در یک نگاه می‌بیند چه چیزی هنوز باقی مانده است. هدف، روندی آرام و متمرکز است: برنامه‌ریزی روز، پیش‌رفتن در فهرست و علامت‌زدن هر کار پس از انجام. این اپ با Flutter، ابزار چندسکویی گوگل برای رابط کاربری، ساخته شده تا یک کد واحد رابطی یکدست و روان روی دستگاه‌های مختلف ارائه دهد. تمرکز پروژه بر تجربهٔ کاربری روشن و مدل ساختاریافتهٔ کارهاست که می‌تواند با امکانات برنامه‌ریزی بیشتر گسترش یابد.

**Seed mapping:** new `Project`, type Personal; status and dates to confirm. Skills: Flutter, Dart (new).

---

### 13.8 AryanaTools (PROVIDED BY OWNER)

| Field | Value | Status |
|---|---|---|
| Professional subtitle | Company website for a tools supplier, built with Blazor and .NET | PROVIDED BY OWNER |
| Business purpose | Website for a company that sells tools | PROVIDED BY OWNER |
| Languages / frameworks | C#, Blazor, .NET | PROVIDED BY OWNER |
| Architecture | Onion Architecture | PROVIDED BY OWNER |
| Database | to confirm | NEEDS APPROVAL |
| My role / status / dates / client | to confirm; also whether the company may be named publicly | NEEDS APPROVAL |
| GitHub / live URL / screenshots | none found | MISSING |
| Category / featured | Commercial or Freelance · featured only with screenshots | suggestion |

**Please confirm before I add these to the text:**
- product catalogue with categories and search?
- online ordering or enquiry only?
- admin panel for products?
- Blazor Server or WebAssembly?

**Public texts**

- **EN subtitle:** Company website for a tools supplier, built with Blazor and .NET
- **EN short (46 words):** AryanaTools is the website of a company that sells tools. It presents the company and its products online and helps customers find what they need. Built with Blazor and .NET following the Onion Architecture, which keeps the business logic independent of the user interface and database.
- **EN detailed (≈125 words):** AryanaTools gave a tools company a professional presence on the web. The website presents the company and its tools in a clear, structured way, so customers can explore the range and find what they need. It is built with Blazor and .NET, which allows rich, interactive pages written in C# instead of JavaScript. The code follows the Onion Architecture: the domain model sits at the centre, application services surround it, and infrastructure such as data access and the Blazor user interface form the outer layers. Dependencies point inward only, so business rules stay independent of frameworks and the database, and each layer can be tested and changed on its own. The result is a maintainable codebase that can grow with the business.

- **DE Untertitel:** Unternehmenswebsite für einen Werkzeughändler mit Blazor und .NET
- **DE kurz:** AryanaTools ist die Website eines Unternehmens, das Werkzeuge verkauft. Sie präsentiert das Unternehmen und seine Produkte online und hilft Kunden, das Richtige zu finden. Entwickelt mit Blazor und .NET nach der Onion-Architektur, die die Geschäftslogik unabhängig von Oberfläche und Datenbank hält.
- **DE ausführlich:** AryanaTools verschaffte einem Werkzeugunternehmen einen professionellen Auftritt im Web. Die Website stellt das Unternehmen und seine Werkzeuge klar und übersichtlich vor, sodass Kunden das Sortiment erkunden und finden, was sie brauchen. Sie ist mit Blazor und .NET entwickelt, wodurch interaktive Seiten in C# statt in JavaScript entstehen. Der Code folgt der Onion-Architektur: Im Zentrum steht das Domänenmodell, darum liegen die Anwendungsdienste, und die Infrastruktur – Datenzugriff und Blazor-Oberfläche – bildet die äußeren Schichten. Abhängigkeiten zeigen nur nach innen, sodass Geschäftsregeln unabhängig von Frameworks und Datenbank bleiben und jede Schicht für sich getestet und geändert werden kann. Das Ergebnis ist eine wartbare Codebasis, die mit dem Unternehmen wachsen kann.

- **FA زیرعنوان:** وب‌سایت شرکتی برای فروشندهٔ ابزار با Blazor و ‎.NET
- **FA کوتاه:** AryanaTools وب‌سایت شرکتی است که ابزار می‌فروشد. شرکت و محصولاتش را آنلاین معرفی می‌کند و به مشتریان کمک می‌کند آنچه نیاز دارند را پیدا کنند. ساخته‌شده با Blazor و ‎.NET بر پایهٔ معماری پیازی (Onion) که منطق کسب‌وکار را مستقل از رابط کاربری و پایگاه‌داده نگه می‌دارد.
- **FA کامل:** AryanaTools برای یک شرکت ابزار، حضوری حرفه‌ای در وب فراهم کرد. این وب‌سایت شرکت و ابزارهایش را روشن و منظم معرفی می‌کند تا مشتریان مجموعهٔ محصولات را ببینند و آنچه لازم دارند را پیدا کنند. سایت با Blazor و ‎.NET ساخته شده که صفحه‌های تعاملی را با C# به‌جای JavaScript ممکن می‌کند. کد از معماری پیازی پیروی می‌کند: مدل دامنه در مرکز است، سرویس‌های برنامه گرد آن قرار دارند و زیرساخت، یعنی دسترسی به داده و رابط کاربری Blazor، لایه‌های بیرونی را می‌سازند. وابستگی‌ها فقط به سمت داخل هستند؛ بنابراین قواعد کسب‌وکار مستقل از فریم‌ورک و پایگاه‌داده می‌مانند و هر لایه جداگانه قابل آزمون و تغییر است. نتیجه، کدی نگهداشت‌پذیر است که می‌تواند همراه با کسب‌وکار رشد کند.

**Seed mapping:** new `Project`; type Commercial/Freelance (to confirm). Skills: Blazor (new), .NET (exists); architecture skill **Onion Architecture** (new).

---

### 13.9 LOTUS Customer Club (PROVIDED BY OWNER)

| Field | Value | Status |
|---|---|---|
| Professional subtitle | Customer loyalty club for the LOTUS company | PROVIDED BY OWNER |
| Business purpose | A customer club that keeps LOTUS customers engaged and rewards loyal members | PROVIDED BY OWNER |
| Relation to CV | Probably built during your LOTUS TEL employment (01/2023–04/2024, Isfahan) | NEEDS APPROVAL (please confirm) |
| Languages / frameworks / database | to confirm (your LOTUS TEL work used C#/.NET, microservices, SQL Server, PostgreSQL, MongoDB, but which of these the club used is not known) | NEEDS APPROVAL |
| My role / dates | to confirm | NEEDS APPROVAL |
| GitHub / live URL / screenshots | company property, **not shown** | – |
| Category / featured | Commercial · featured optional | suggestion |
| Confidentiality | Describe the purpose only; no internal names, numbers or customer data | – |

**Please confirm before I add these to the text:**
- points or rewards
- membership levels
- campaigns
- SMS/app channels
- admin dashboard
- your exact part (backend APIs?)
- whether the employer allows naming the project publicly

**Public texts**

- **EN subtitle:** Customer loyalty club for the LOTUS company
- **EN short (37 words):** LOTUS Customer Club is a loyalty platform developed for the LOTUS company. It gives the company one place to manage its club members, recognise and reward loyal customers and turn one-time buyers into returning members.
- **EN detailed (≈110 words):** LOTUS Customer Club is a loyalty platform built for the LOTUS company. A customer club gives a business a direct, lasting relationship with its customers: members are managed in one place, and the company can recognise and reward those who stay loyal. For LOTUS, the club provides a central system for members and their benefits and helps keep customers engaged over time. Building such a system means handling customer data reliably and securely, keeping member information consistent and making the club easy for the company's staff to run. As commercial work, the source code and customer data are confidential; this description covers only the purpose of the system.

- **DE Untertitel:** Kundenclub für das Unternehmen LOTUS
- **DE kurz:** LOTUS Customer Club ist eine Kundenbindungsplattform für das Unternehmen LOTUS. Sie bietet einen zentralen Ort, um Clubmitglieder zu verwalten, treue Kunden zu würdigen und zu belohnen und aus Einmalkäufern wiederkehrende Mitglieder zu machen.
- **DE ausführlich:** LOTUS Customer Club ist eine Kundenbindungsplattform für das Unternehmen LOTUS. Ein Kundenclub schafft eine direkte, dauerhafte Beziehung zwischen Unternehmen und Kunden: Mitglieder werden an einem Ort verwaltet, und das Unternehmen kann treue Kunden würdigen und belohnen. Für LOTUS bildet der Club ein zentrales System für Mitglieder und ihre Vorteile und hilft, Kunden langfristig zu binden. Ein solches System erfordert einen zuverlässigen und sicheren Umgang mit Kundendaten, konsistente Mitgliederinformationen und eine einfache Bedienung für die Mitarbeitenden. Da es sich um ein kommerzielles Projekt handelt, sind Quellcode und Kundendaten vertraulich; diese Beschreibung umfasst nur den Zweck des Systems.

- **FA زیرعنوان:** باشگاه مشتریان برای شرکت LOTUS
- **FA کوتاه:** باشگاه مشتریان LOTUS پلتفرمی برای وفادارسازی مشتریان شرکت LOTUS است. جایی واحد برای مدیریت اعضای باشگاه، قدردانی و پاداش‌دادن به مشتریان وفادار و تبدیل خریداران یک‌باره به اعضای همیشگی فراهم می‌کند.
- **FA کامل:** باشگاه مشتریان LOTUS پلتفرمی برای وفادارسازی مشتریان است که برای شرکت LOTUS ساخته شد. باشگاه مشتریان رابطه‌ای مستقیم و پایدار میان کسب‌وکار و مشتریانش ایجاد می‌کند: اعضا در یک جا مدیریت می‌شوند و شرکت می‌تواند از مشتریان وفادار قدردانی کند و به آن‌ها پاداش بدهد. برای LOTUS، این باشگاه سامانه‌ای مرکزی برای اعضا و مزایایشان است و به حفظ ارتباط بلندمدت با مشتریان کمک می‌کند. ساخت چنین سامانه‌ای نیازمند مدیریت قابل‌اعتماد و امن داده‌های مشتریان، یکپارچه نگه‌داشتن اطلاعات اعضا و کار آسان برای کارکنان شرکت است. چون این پروژه تجاری است، کد منبع و داده‌های مشتریان محرمانه‌اند و این توضیح فقط هدف سامانه را شرح می‌دهد.

**Seed mapping:** recommended as a new `Project` (type Commercial) **or** as an extra bullet in the existing LOTUS TEL `WorkExperience`. Your choice.

---

### 13.10 PaperToUnity ("PaperToWorld")

| Field | Value | Status |
|---|---|---|
| Professional subtitle | Unity tool that turns drawings on paper into game sprites | VERIFIED |
| Business purpose | Let a Unity scene use drawings made on real paper: scan, cut out, use as sprites | VERIFIED (README) |
| Languages | C#, C++17 (native image processing) | VERIFIED |
| Frameworks | Unity 6 (6000.6.7f1), Unity package `com.university.paper-to-world` v0.2.0, Unity inference engine (only in the optional, inactive OCR package) | VERIFIED |
| Database | none | – |
| Architecture | Layers **Core** (frames, settings, DTOs), **Application** (use cases, scheduling), **Processing** (masks, page fitting, projective rectification, grouping, cutouts), **Unity** (camera/photo, display), **Editor**, **Tests**; native C++ plugin with managed C# fallbacks | VERIFIED (ARCHITECTURE.md) |
| My role | Developer (all commits by you). Folder and package name indicate a university project | VERIFIED / NEEDS APPROVAL (course name) |
| Status | **In development.** Processing tested outside Unity; Unity player builds and on-device camera tests are pending (PLATFORMS.md). OCR was moved to an optional, inactive package | VERIFIED |
| Dates | 2026-11-27 → 2026-12-07 | VERIFIED (git) |
| GitHub | private, **not shown** | – |
| Live URL | none | – |
| Screenshots | processing outputs (not UI): `Documentation~/Validation/drawing-1.png` … `drawing-3.png` | VERIFIED (available) |
| Category | Academic | suggestion |
| Featured | Yes (strong technical depth), shown as "In development" | suggestion |

**Implemented:**
- Photo import, sample photo and live camera acquisition.
- White-paper detection and perspective correction.
- Separating ink from paper.
- Transparent sprite cutouts in original colours.
- A shadow-robust photo detector that estimates the paper colour per pixel.
- Combining evidence across recent live frames.
- Grouping nearby strokes into one object.
- PNG/JSON export.
- Diagnostics tool.
- Native C++ libraries built for macOS (arm64/x86_64) and cross-compiled for Android; iOS source compiled.

**Planned / pending:** Unity player builds per platform; on-device camera verification; OCR (exists in the optional package, currently inactive); WebGL file download.

**Technical challenges and achievements:**
- A synthetic benchmark with known ground truth.
- The new photo detector finds the page in four scenes where the old one failed (hard shadow, warm light, mixed light, dim room).
- Page-corner error on a clean photo dropped from 9.2 px to 1.4 px.
- The colour error of extracted ink dropped in every scene.

**Public texts**

- **EN subtitle:** Unity tool that turns drawings on paper into game sprites
- **EN short (45 words):** PaperToWorld is a Unity package that finds a sheet of white paper in a photo or live camera image, corrects its perspective and cuts out the drawings on it as transparent sprites. Image processing runs in C++ with C# fallbacks. A university project, still in development.
- **EN detailed (≈148 words):** PaperToWorld (repository name: PaperToUnity) lets a Unity scene use drawings made on real paper. The user imports a photo or points a camera at a sheet; the package detects the page, corrects its perspective, separates ink from paper and returns each drawing as a transparent sprite in its original colours. A dedicated photo detector estimates the paper's colour at every pixel, so shadows and coloured light are not mistaken for drawings. The pixel pipeline is written in dependency-free C++17 with matching managed C# fallbacks, and the package is split into Core, Application, Processing and Unity layers. On a synthetic benchmark, the new photo detector found the page in scenes where the previous version failed and cut the page-corner error on a clean photo from 9.2 to 1.4 pixels. Results export as PNG and JSON. Unity player builds and on-device camera tests are still pending.

- **DE Untertitel:** Unity-Werkzeug, das Zeichnungen auf Papier in Spielgrafiken verwandelt
- **DE kurz:** PaperToWorld ist ein Unity-Paket, das ein weißes Blatt Papier in einem Foto oder Live-Kamerabild erkennt, die Perspektive korrigiert und die Zeichnungen darauf als transparente Sprites ausschneidet. Die Bildverarbeitung läuft in C++ mit C#-Fallbacks. Ein Universitätsprojekt, noch in Entwicklung.
- **DE ausführlich:** PaperToWorld (Repository-Name: PaperToUnity) macht Zeichnungen auf echtem Papier in einer Unity-Szene nutzbar. Man importiert ein Foto oder richtet die Kamera auf ein Blatt; das Paket erkennt die Seite, korrigiert die Perspektive, trennt Tinte vom Papier und liefert jede Zeichnung als transparentes Sprite in ihren Originalfarben. Ein eigener Fotodetektor schätzt die Papierfarbe an jedem Pixel, sodass Schatten und farbiges Licht nicht als Zeichnung gelten. Die Pixelverarbeitung ist in abhängigkeitsfreiem C++17 geschrieben, mit gleichwertigen C#-Fallbacks; das Paket ist in die Schichten Core, Application, Processing und Unity gegliedert. In einem synthetischen Benchmark fand der neue Fotodetektor die Seite auch dort, wo die Vorversion scheiterte, und senkte den Eckfehler bei einem sauberen Foto von 9,2 auf 1,4 Pixel. Ergebnisse lassen sich als PNG und JSON exportieren. Unity-Player-Builds und Kameratests auf Geräten stehen noch aus.

- **FA زیرعنوان:** ابزار Unity برای تبدیل نقاشی روی کاغذ به اسپرایت بازی
- **FA کوتاه:** PaperToWorld یک پکیج Unity است که برگهٔ کاغذ سفید را در عکس یا تصویر زندهٔ دوربین پیدا می‌کند، پرسپکتیو آن را اصلاح می‌کند و نقاشی‌های روی آن را به‌صورت اسپرایت شفاف جدا می‌کند. پردازش تصویر با C++ و جایگزین C# انجام می‌شود. پروژهٔ دانشگاهی، در حال توسعه.
- **FA کامل:** PaperToWorld (نام مخزن: PaperToUnity) نقاشی‌های روی کاغذ واقعی را در صحنهٔ Unity قابل‌استفاده می‌کند. کاربر عکسی وارد می‌کند یا دوربین را رو به برگه می‌گیرد؛ پکیج صفحه را تشخیص می‌دهد، پرسپکتیو را اصلاح می‌کند، جوهر را از کاغذ جدا می‌کند و هر نقاشی را به‌صورت اسپرایت شفاف با رنگ‌های اصلی برمی‌گرداند. یک آشکارساز ویژهٔ عکس، رنگ کاغذ را در هر پیکسل تخمین می‌زند تا سایه و نور رنگی با نقاشی اشتباه گرفته نشوند. پردازش پیکسل‌ها با C++17 بدون وابستگی نوشته شده و معادل مدیریت‌شدهٔ C# هم دارد؛ پکیج به لایه‌های Core، Application، Processing و Unity تقسیم شده است. در یک آزمون مصنوعی، آشکارساز جدید صفحه را در صحنه‌هایی که نسخهٔ قبلی شکست می‌خورد پیدا کرد و خطای گوشهٔ صفحه را در عکس تمیز از ۹٫۲ به ۱٫۴ پیکسل رساند. خروجی به‌صورت PNG و JSON ذخیره می‌شود. ساخت نسخهٔ اجرایی Unity و آزمون دوربین روی دستگاه‌ها هنوز انجام نشده است.

**Seed mapping:**
- New `Project`, type Academic, status InProgress, `StartDate` 2026-11, no GitHub URL (private).
- Skills: Unity, C++ (new), C#.

---

### 13.11 How to give me access to the private repositories

I could not read your private GitHub repositories: `gh` is not installed, and reading the saved git sign-in was blocked by the tool's permissions. Choose one:

```bash
# Option A: install and log in to the GitHub CLI yourself (then tell me to continue)
brew install gh
gh auth login            # GitHub.com → HTTPS → login with a web browser
gh repo list sinahajian --limit 200 --visibility private
```

Or **Option B:** clone the repositories for Lernbox, SohrevardiSchool, AtomicPlanner, AryanaTools and LOTUS Customer Club into a local folder (e.g. `~/portfolio-sources/`) and tell me the path.

Or **Option C:** send a short description of each, and I'll mark it as "provided by owner".

### 13.12 Summary and suggested order

| Order | Project | Record | Type | Status | Featured |
|---|---|---|---|---|---|
| 1 | Sprachschule Berger | Project (exists) | Commercial / Freelance | Completed (live) | ✅ |
| 2 | DeutschRoom | Project (exists) | Personal | In progress | ✅ |
| 3 | PaperToUnity / PaperToWorld | Project (new) | Academic | In progress | ✅ |
| 4 | TourAntalya | Project (new) | Personal or Freelance | Completed / Archived | ❌ (until a demo or screenshots exist) |
| – | ContinualETC | Research (exists), no Project duplicate | – | In progress | research section |
| 5 | SohrevardiSchool | Project (new) | Commercial / Freelance (confirm) | confirm | ❌ until confirmed |
| 6 | AryanaTools | Project (new) | Commercial / Freelance (confirm) | confirm | ❌ until screenshots |
| 7 | LOTUS Customer Club | Project (new) **or** LOTUS TEL bullet | Commercial | Completed? (confirm) | optional |
| 8 | Lernbox | Project (new) | Personal | confirm | ❌ until screenshots |
| 9 | AtomicPlanner | Project (new) | Personal | confirm | ❌ until screenshots |
| ? | SinaHM portfolio | Project (exists) | Personal | In progress | your decision (question 12) |

New skills needed for these texts: **Unity**, **C++**, **PayPal API**, **QuestPDF**, **React**, **TypeScript** (verified in code), and **Flutter**, **Dart**, **Blazor**, **Onion Architecture** (provided by you). Only add those you approve.


---

## 14. Your decisions (2026-12-09) and the final plan

This section **overrides** earlier proposals where they differ. Nothing has been implemented yet.

### 14.1 Urgent findings from today's checks

| # | Finding | Severity | What to do |
|---|---|---|---|
| U1 | **Database passwords are public on GitHub.** `sinahajian/TourAntlya` → `Anbalya.App.Empty/appsettings.json` has two connection strings with passwords (one named "SinaRailway"). `sinahajian/Uni` has one more (`Default`). `bin/` copies of the files are committed too. | **Critical** | 1) **Change those database passwords now.** Anyone can read them, and removing the file later doesn't remove it from Git history. 2) Make both repositories private (GitHub → Settings → Danger Zone → Change visibility) or remove the secrets from history. 3) Store connection strings in user-secrets / environment variables from now on. |
| U2 | **sinahm.de has no HTTPS.** Port 80 answers (nginx/1.24 on Ubuntu), port 443 is closed. All canonical, Open Graph and sitemap URLs use `https://sinahm.de`, so search engines and browsers that use HTTPS cannot reach the site. | High | Set up TLS on the host nginx (commands in §14.6). |
| U3 | **The live database is empty.** Every public API list returns `[]` and `/api/profile` returns 404. The API runs fine, so the résumé seed **never ran**: `RESUME_SEED_ENABLED` was not `true` when the API started. | High | Don't enable the seed until the new seed (this plan) is deployed. Otherwise the old content is inserted and later seeding skips. Steps in §14.6. |
| U4 | anbalya.com did not answer today (connection timeout). | Info | Per your instruction it's listed as live (PROVIDED BY OWNER). Check it before publishing. |

### 14.2 Answers recorded

| Q | Decision | Resulting seed value |
|---|---|---|
| 1 Title | ✅ yes | EN "Software Engineer / .NET Developer" · DE "Softwareentwickler / .NET-Entwickler" · FA "مهندس نرم‌افزار / توسعه‌دهنده دات‌نت". The same in SEO `jobTitle` |
| 2 English | **B2** | unchanged (B2) |
| 3 Shiraz | **Computer Engineering**, ends 2027 | FieldOfStudy EN "Computer Engineering" · DE "Technische Informatik" · FA "مهندسی کامپیوتر"; StartDate 2023, **EndDate 2027**; Description "Shiraz, Iran." (no "in progress", no "completed": the dates speak for themselves. Writing "completed" before the certificate is issued in Feb 2027 could cause trouble if an employer asks for it) |
| 4 Azad | CV is correct | unchanged: B.Eng., Aerospace Engineering, 2010–2014 (update ORCID yourself) |
| 5 DeutschRoom | one person; add Unity and start date | no "team" wording; skill **Unity**; StartDate 2026-10-01; status In progress |
| 6 ContinualETC text | detailed version | §13.2 texts |
| 7 Extra skills | Python = junior | **Python (Beginner)**. Not added (no confirmation): JavaScript, Linux, CQRS & Event Sourcing, TDD. Added because a project uses it: Blazor, Flutter, Dart, Unity, C++, Onion Architecture |
| 8 sinahm.de | online (HTTP only, see U2) | Website contact stays `https://sinahm.de` |
| 9 Texts §5.8 | not answered → **my recommendation applied** | proposed AboutMe/Description/Starbucks/volunteering texts, with the new title |
| 10 Available badge | set to on in the seed on 2026-12-09 (outside this audit) | `IsAvailable = true` (kept) |
| 11 Database | recreate by seeding | no admin-API update script; fresh seed on the empty database (§14.6) |
| 12 SinaHM project | not a portfolio project | **removed** from the seed |
| 13 Four projects | your summaries (below) | unconfirmed details stay out of public text; LOTUS **not public yet** |
| 14 SohrevardiSchool | Blazor + .NET, finished, not online | status Completed, no URL, no dates |
| 15 Berger | not answered → **my recommendation applied** | client named, WebsiteUrl `https://www.sprachschuleberger.com`, tech "ASP.NET Core MVC / .NET 10", status Completed, dates 09/2025–02/2026 (CV); WorkExperience bullets corrected from "Razor Pages / .resx" to "ASP.NET Core MVC / JSON-based localization". **Update your CV the same way** |
| 16 TourAntalya | client project, live at anbalya.com | type Commercial, status Completed, WebsiteUrl `https://anbalya.com`, dates 2025-09 → 2026-02, **no GitHub link** (exposed secrets, client code) |
| 17 PaperToUnity | my choice | public name **"PaperToWorld"**, type Academic, In progress, no repo link, "university project" (course not named) |
| 18 ContinualETC | my recommendation | one **Research** record only; co-author **not** named publicly |
| 19 Featured + photos | placeholders now, your photos later | featured: **Sprachschule Berger, TourAntalya, DeutschRoom, PaperToWorld** (the home page shows 4). Every project gets a **placeholder cover image** (`/media/projects/<slug>/cover.png`, clearly marked as a placeholder) that you replace later |

### 14.3 Final project list for the seed

| Order | Project | Record | Type | Status | Dates | Links | Featured |
|---|---|---|---|---|---|---|---|
| 1 | Sprachschule Berger | Project + WorkExperience | Commercial | Completed | 2025-09 → 2026-02 | website | ✅ |
| 2 | TourAntalya | Project | Commercial | Completed | 2025-09 → 2026-02 | anbalya.com | ✅ |
| 3 | DeutschRoom | Project | Personal | In progress | 2026-10 → | GitHub | ✅ |
| 4 | PaperToWorld | Project | Academic | In progress | 2026-11 → | – | ✅ |
| 5 | SohrevardiSchool | Project | Commercial | Completed | – | – | – |
| 6 | AryanaTools | Project | Commercial | **? (needs you)** | – | – | – |
| 7 | Lernbox | Project | Personal | **? (needs you)** | – | – | – |
| 8 | AtomicPlanner | Project | Personal | **? (needs you)** | – | – | – |
| – | ContinualETC | Research | – | In progress | 2026-11 → | GitHub | research section |
| – | LOTUS Customer Club | **not seeded** (private until you confirm the LOTUS TEL link and that it may be named publicly) | – | – | – | – | – |

Every project needs a status (Planned / In progress / Completed / Archived), and the site displays it. Items 6–8 need your answer, or I leave them out of the seed for now.

### 14.4 Revised public texts (unconfirmed details removed)

These replace the texts in §13.5, §13.7 and §13.8. Without the unconfirmed details the texts are shorter than 100 words; I didn't pad them.

**Lernbox**
- EN subtitle: Anki-style flashcard app with Flutter, .NET and MongoDB
- EN short: Lernbox – German for "learning box" – is an Anki-style flashcard app. Learners turn what they want to remember into question-and-answer cards and review them to build lasting knowledge. It combines a Flutter app with a .NET backend that stores the data in MongoDB.
- EN detailed: Lernbox helps learners remember what they study by turning it into flashcards, following the approach made popular by Anki. Each card holds a question or term on one side and the answer on the other, and learners review their cards instead of rereading long notes. This active recall makes knowledge easier to retain, whether for languages, exams or any other subject. The application consists of three parts: a Flutter app that learners use, a .NET backend with the application logic, and a MongoDB database, a document store that suits the flexible content of flashcards.
- DE Untertitel: Karteikarten-App nach dem Vorbild von Anki mit Flutter, .NET und MongoDB
- DE kurz: Lernbox ist eine Karteikarten-App nach dem Vorbild von Anki. Lernende verwandeln, was sie sich merken wollen, in Frage-Antwort-Karten und wiederholen sie, um dauerhaftes Wissen aufzubauen. Eine Flutter-App arbeitet mit einem .NET-Backend zusammen, das die Daten in MongoDB speichert.
- DE ausführlich: Lernbox hilft dabei, Gelerntes zu behalten, indem es in Karteikarten verwandelt wird – nach dem Prinzip, das Anki bekannt gemacht hat. Jede Karte trägt auf der einen Seite eine Frage oder einen Begriff und auf der anderen die Antwort; statt lange Notizen erneut zu lesen, wiederholen Lernende ihre Karten. Dieses aktive Abrufen macht Wissen leichter merkbar, ob für Sprachen, Prüfungen oder jedes andere Fach. Die Anwendung besteht aus drei Teilen: einer Flutter-App für die Lernenden, einem .NET-Backend mit der Anwendungslogik und einer MongoDB-Datenbank, einem Dokumentenspeicher, der gut zu flexiblen Karteninhalten passt.
- FA زیرعنوان: اپلیکیشن فلش‌کارت به سبک Anki با Flutter، ‎.NET و MongoDB
- FA کوتاه: Lernbox (به آلمانی یعنی «جعبهٔ یادگیری») اپلیکیشن فلش‌کارت به سبک Anki است. کاربر آنچه را می‌خواهد به خاطر بسپارد به کارت‌های پرسش و پاسخ تبدیل می‌کند و با مرور آن‌ها دانشی ماندگار می‌سازد. این برنامه از یک اپ Flutter و بک‌اند ‎.NET تشکیل شده که داده‌ها را در MongoDB ذخیره می‌کند.
- FA کامل: Lernbox کمک می‌کند آنچه یاد می‌گیرید ماندگار شود، با تبدیل آن به فلش‌کارت؛ همان روشی که Anki آن را شناخته‌شده کرد. هر کارت در یک رو پرسش یا واژه و در روی دیگر پاسخ را دارد و کاربر به‌جای خواندن دوبارهٔ یادداشت‌های طولانی، کارت‌هایش را مرور می‌کند. این یادآوری فعال، به خاطر سپردن را آسان‌تر می‌کند؛ برای زبان، آزمون یا هر موضوع دیگر. برنامه سه بخش دارد: اپ Flutter برای کاربران، بک‌اند ‎.NET برای منطق برنامه و پایگاه‌دادهٔ MongoDB، یک پایگاه‌دادهٔ سندمحور که برای محتوای انعطاف‌پذیر کارت‌ها مناسب است.

**AtomicPlanner**
- EN subtitle: Personal planner and advanced to-do app built with Flutter
- EN short: AtomicPlanner is a personal planner and advanced to-do app built with Flutter. It is designed for people who need more than a simple checklist and want their tasks and plans organised in one place.
- EN detailed: AtomicPlanner is a personal planning app for people who have outgrown a simple to-do list. A basic checklist quickly becomes hard to manage once tasks pile up and plans change. AtomicPlanner brings planning and task management together in one place, so it stays clear what needs to be done next. The app is built with Flutter, Google's UI toolkit for building applications from a single codebase, with a focus on a clear and well-structured user experience.
- DE Untertitel: Persönliche Planer- und Profi-To-do-App mit Flutter
- DE kurz: AtomicPlanner ist eine persönliche Planer- und Profi-To-do-App, entwickelt mit Flutter. Sie richtet sich an alle, denen eine einfache Checkliste nicht reicht und die Aufgaben und Pläne an einem Ort organisieren möchten.
- DE ausführlich: AtomicPlanner ist eine persönliche Planungs-App für alle, denen eine einfache To-do-Liste nicht mehr genügt. Eine schlichte Checkliste wird schnell unübersichtlich, wenn sich Aufgaben stapeln und Pläne ändern. AtomicPlanner bringt Planung und Aufgabenverwaltung an einem Ort zusammen, damit immer klar ist, was als Nächstes zu tun ist. Die App ist mit Flutter entwickelt, Googles UI-Toolkit für Anwendungen aus einer gemeinsamen Codebasis, mit Fokus auf eine klare und gut strukturierte Bedienung.
- FA زیرعنوان: اپلیکیشن شخصی برنامه‌ریزی و فهرست کارهای حرفه‌ای با Flutter
- FA کوتاه: AtomicPlanner اپلیکیشن شخصی برنامه‌ریزی و فهرست کارهای حرفه‌ای است که با Flutter ساخته شده است. برای کسانی طراحی شده که یک چک‌لیست ساده برایشان کافی نیست و می‌خواهند کارها و برنامه‌هایشان را یکجا سازمان دهند.
- FA کامل: AtomicPlanner اپلیکیشن شخصی برنامه‌ریزی برای کسانی است که دیگر یک فهرست کار ساده برایشان کافی نیست. وقتی کارها انباشته می‌شوند و برنامه‌ها تغییر می‌کنند، یک چک‌لیست ساده به‌سرعت نامنظم می‌شود. AtomicPlanner برنامه‌ریزی و مدیریت کارها را یکجا جمع می‌کند تا همیشه روشن باشد قدم بعدی چیست. این اپ با Flutter، ابزار گوگل برای ساخت برنامه از یک کد واحد، ساخته شده و تمرکزش بر تجربهٔ کاربری روشن و ساختاریافته است.

**AryanaTools.** The texts don't name the company, because permission isn't confirmed. The card title is "AryanaTools" only once you confirm; until then it is "Website for a tool retailer".
- EN subtitle: Company website for a tool retailer, built with Blazor and .NET
- EN short: A company website for a tool retailer, built with Blazor and .NET. The code follows the Onion Architecture, which keeps the business logic at the centre and independent of the user interface and data access.
- EN detailed: This project gave a tool retailer a professional presence on the web, presenting the company and its products online. It is built with Blazor and .NET, which makes it possible to write interactive web pages in C# instead of JavaScript. The code follows the Onion Architecture: the domain model sits at the centre, application services surround it, and infrastructure such as data access and the Blazor user interface form the outer layers. Dependencies point inward only, so business rules stay independent of frameworks and storage, and each layer can be tested and changed on its own.
- DE Untertitel: Unternehmenswebsite für einen Werkzeughändler mit Blazor und .NET
- DE kurz: Eine Unternehmenswebsite für einen Werkzeughändler, entwickelt mit Blazor und .NET. Der Code folgt der Onion-Architektur, die die Geschäftslogik ins Zentrum stellt und unabhängig von Oberfläche und Datenzugriff hält.
- DE ausführlich: Dieses Projekt verschaffte einem Werkzeughändler einen professionellen Auftritt im Web und stellt das Unternehmen und seine Produkte online vor. Es ist mit Blazor und .NET entwickelt, wodurch interaktive Webseiten in C# statt in JavaScript entstehen. Der Code folgt der Onion-Architektur: Im Zentrum steht das Domänenmodell, darum liegen die Anwendungsdienste, und die Infrastruktur – Datenzugriff und Blazor-Oberfläche – bildet die äußeren Schichten. Abhängigkeiten zeigen nur nach innen, sodass Geschäftsregeln unabhängig von Frameworks und Speicherung bleiben und jede Schicht für sich getestet und geändert werden kann.
- FA زیرعنوان: وب‌سایت شرکتی برای یک فروشندهٔ ابزار با Blazor و ‎.NET
- FA کوتاه: وب‌سایت شرکتی برای یک فروشندهٔ ابزار، ساخته‌شده با Blazor و ‎.NET. کد از معماری پیازی (Onion) پیروی می‌کند که منطق کسب‌وکار را در مرکز و مستقل از رابط کاربری و دسترسی به داده نگه می‌دارد.
- FA کامل: این پروژه برای یک فروشندهٔ ابزار حضوری حرفه‌ای در وب فراهم کرد و شرکت و محصولاتش را آنلاین معرفی می‌کند. سایت با Blazor و ‎.NET ساخته شده که نوشتن صفحه‌های تعاملی وب را با C# به‌جای JavaScript ممکن می‌کند. کد از معماری پیازی پیروی می‌کند: مدل دامنه در مرکز است، سرویس‌های برنامه گرد آن قرار دارند و زیرساخت، یعنی دسترسی به داده و رابط کاربری Blazor، لایه‌های بیرونی را می‌سازند. وابستگی‌ها فقط به سمت داخل هستند؛ بنابراین قواعد کسب‌وکار مستقل از فریم‌ورک و ذخیره‌سازی می‌مانند و هر لایه جداگانه قابل آزمون و تغییر است.

**SohrevardiSchool** (§13.6 texts stay, plus the technology):
- Short, append: EN "Built with Blazor and .NET." · DE "Entwickelt mit Blazor und .NET." · FA "ساخته‌شده با Blazor و ‎.NET."
- Detailed, last sentence becomes: EN "The platform was built with Blazor and .NET for a school in Isfahan, Iran, around the way the school actually works." · DE "Die Plattform wurde mit Blazor und .NET für eine Schule in Isfahan im Iran entwickelt – passend zu ihren tatsächlichen Abläufen." · FA "این پلتفرم با Blazor و ‎.NET برای مدرسه‌ای در اصفهان و متناسب با روند واقعی کار آن ساخته شده است."

**TourAntalya** (§13.4 texts, with these changes):
- EN short: A multilingual booking website, developed for a client, for tours in Antalya: visitors browse tours by category, book a date, pay online with PayPal and receive a confirmation email and PDF invoice. Managers maintain tours, reservations and content. Built with ASP.NET Core MVC and PostgreSQL; live at anbalya.com.
- DE kurz: Eine mehrsprachige Buchungswebsite, entwickelt für einen Kunden, für Touren in Antalya: Besucher finden Touren nach Kategorien, buchen einen Termin, zahlen online mit PayPal und erhalten eine Bestätigungs-E-Mail und eine PDF-Rechnung. Manager pflegen Touren, Reservierungen und Inhalte. Entwickelt mit ASP.NET Core MVC und PostgreSQL; online unter anbalya.com.
- FA کوتاه: وب‌سایت چندزبانهٔ رزرو تور در آنتالیا که برای یک مشتری توسعه داده شد: بازدیدکننده تورها را بر اساس دسته‌بندی می‌بیند، تاریخ را رزرو می‌کند، با PayPal پرداخت می‌کند و ایمیل تأیید و فاکتور PDF دریافت می‌کند. مدیران تورها، رزروها و محتوا را مدیریت می‌کنند. ساخته‌شده با ASP.NET Core MVC و PostgreSQL؛ فعال در anbalya.com.
- Detailed, first sentence becomes: EN "TourAntalya is a booking website that I developed for a client offering tours, boat trips and experiences in Antalya." · DE "TourAntalya ist eine Buchungswebsite, die ich für einen Kunden entwickelt habe, der Touren, Bootsausflüge und Erlebnisse in Antalya anbietet." · FA "TourAntalya وب‌سایت رزروی است که برای مشتری‌ای ارائه‌دهندهٔ تور، گشت دریایی و تجربه‌های گردشگری در آنتالیا توسعه دادم."
- Detailed, the robots/sitemap sentence becomes: EN "The site is live at anbalya.com." · DE "Die Website ist unter anbalya.com online." · FA "سایت در anbalya.com فعال است."

### 14.5 Implementation plan (runs only after your "go")

1. **Seed files:**
   - `ResumeProfile.cs`: new title, Description and AboutMe.
   - `ResumeProjectsAndEducation.cs`: Shiraz, Berger.
   - `ResumeExperience.cs`: Berger bullets.
   - `ResumeCurrentWork.cs`: DeutschRoom, ContinualETC; the portfolio project is removed.
   - New `ResumeClientProjects.cs`: TourAntalya, SohrevardiSchool, AryanaTools.
   - New `ResumePersonalProjects.cs`: PaperToWorld, Lernbox, AtomicPlanner.
   - `ResumeSkills.cs`: Python (Beginner), Unity, C++, Flutter, Dart, Blazor, Onion Architecture, ASP.NET Core MVC links.
   - `ResumeCommunity.cs`: Starbucks and volunteering texts.
2. **SEO:** `SinaHM.Web/src/seo/content.ts`: `jobTitle`, LinkedIn URL without a trailing slash, editorial descriptions that mention the old portfolio project.
3. **Placeholder images:** one cover per project in `SinaHM.Web/public/media/projects/<slug>/cover.png`, generated locally, with the project name and a "placeholder" note. Referenced through `CoverImageUrl`.
4. **Tests:** update `tests/ResumeSeedChecks` (project count, single Research record), then build, run the frontend tests and the build.
5. **Not touched:** database, migrations, `.env`, the live server, LOTUS Customer Club.

No migration is needed: these are data changes only, and `Profiles.DisplayName` already exists.

### 14.6 Commands for you (run on the server after deploying the new seed)

```bash
# 1. TLS for sinahm.de on the host nginx (once)
sudo ufw allow 443/tcp                       # if ufw is active
sudo apt install -y certbot python3-certbot-nginx
sudo certbot --nginx -d sinahm.de -d www.sinahm.de

# 2. Deploy the new code and seed the EMPTY database
cd /path/to/sinahm                            # your DEPLOY_PATH
git pull
# in .env set:  RESUME_SEED_ENABLED=true
docker compose up -d --build api
docker compose logs api | grep -iE "seed|migrat|admin"
#   expected: "Created initial portfolio content from the owner's resume."

# 3. Rebuild the website so the static SEO pages contain the new content
SEO_API_BASE_URL=http://sinahm.de/api docker compose up -d --build web
#   (switch to https://sinahm.de/api once step 1 works, or run the "Publish content SEO" workflow)

# 4. Optional: turn the flag off again (re-runs would skip anyway)
# in .env set:  RESUME_SEED_ENABLED=false
```

**Only if the log says "Skipped resume seed"** (some hidden row exists), recreate the database. ⚠️ This deletes **all** data, including the admin user. The admin user is re-created from `ADMIN_USERNAME`/`ADMIN_PASSWORD`.

```bash
docker compose down
docker volume rm sinahm_postgres-data
docker compose up -d --build
```

### 14.7 Implemented (2026-12-09)

Final answers:
- Lernbox, AtomicPlanner and AryanaTools are **online**. Their status is Completed; you add the links later.
- AryanaTools is shown as **"Website for a tool retailer"**.

**Changed seed files (`Data/Seeding/`):**
- `ResumeProfile.cs`: title, short profile and About-me text.
- `ResumeExperience.cs`: Berger now ASP.NET Core MVC / .NET 10 with JSON localization; Nikoodade "contributed to".
- `ResumeSkills.cs`: added Python (Beginner), C++, Blazor, Onion Architecture, Flutter, Dart and Unity, plus the categories *Mobile development* and *Game development*; removed Razor Pages.

**New seed files:**
- `ResumeEducation.cs`: Shiraz Computer Engineering 2023–2027, Azad, telc.
- `ResumeProjects.cs`: order and texts helper.
- `ResumeClientProjects.cs`: Berger, TourAntalya, Sohrevardi School, tool-retailer website.
- `ResumePersonalProjects.cs`: DeutschRoom, PaperToWorld, Lernbox, AtomicPlanner.
- `ResumeResearch.cs`: ContinualETC.

**Removed:** `ResumeCurrentWork.cs` and `ResumeProjectsAndEducation.cs`. Their content moved to the files above; the SinaHM portfolio project is dropped.

**Other changes:**
- `SinaHM.Web/src/seo/content.ts`: `jobTitle` and the projects-page description (en/de/fa).
- `SinaHM.Web/public/media/projects/<slug>/cover.png`: 8 placeholder covers (1200×630).
- `tests/ResumeSeedChecks`: new project list, 4 featured projects, covers, public repositories only, unnamed tool retailer, degree and title.

**Migration:** none. `dotnet ef migrations has-pending-model-changes` reports no model changes. All changes are data, which the seed inserts into an empty database.

**Verified:**
- backend build;
- 10 database-free seed checks;
- frontend type check, 46 tests, formatting and build.

**Not run:** the PostgreSQL seed scenarios, because Docker was not running.

### 14.8 Later changes (2026-12-09)

- **Download:** the résumé download is a two-page A4 PDF made with the browser's "Save as PDF" (print styles in `SinaHM.Web/src/styles/resume-page.css`). Projects appear on the web page only.
- **Download CV buttons:** the header and hero buttons open `/<lang>/resume?download=1` while no PDF file is published.
- **Nikoodade description:** shortened to "Backend and enterprise applications for high transaction loads." (en/de/fa), so it no longer repeats the first bullet.
- **Verified with the real seed on a throwaway PostgreSQL:**
  - en, de and fa each print on 2 pages;
  - all 5 PostgreSQL seed scenarios pass.
- **Public CV files:** `scripts/build-public-cv.py` now saves the website's résumé page as PDF in en, de and fa (headless Chrome, standard library only). It writes `output/pdf/sina-manesh-cv-{en,de,fa}.pdf`, each 2 pages, made from the real seed. The old ReportLab script content and `sina-manesh-public-cv.pdf` were removed.
