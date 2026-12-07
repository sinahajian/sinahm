using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Translations;
using static SinaHM.Data.Seeding.ResumeTranslations;

namespace SinaHM.Data.Seeding;

internal static class ResumeProjectsAndEducation
{
    public static Education ComputerScienceDegree(IReadOnlyList<SupportedLanguage> languages) => new()
    {
        // The resume lists September 2023; the owner confirmed completion in 2026.
        StartDate = 2023,
        EndDate = 2026,
        DisplayOrder = 0,
        Translations = Create(languages, code => new EducationTranslation
        {
            InstituteName = "Shiraz University",
            DegreeName = "Bachelor of Engineering (B.Eng.)",
            FieldOfStudy = Text(code, "Computer Science", "Informatik", "علوم کامپیوتر"),
            Description = Text(code, "Shiraz, Iran. Completed in 2026.", "Shiraz, Iran. Abschluss 2026.", "شیراز، ایران. پایان تحصیل در سال ۲۰۲۶."),
        }),
    };

    public static Project BergerPlatform(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) => new()
    {
        Type = ProjectType.Commercial,
        Status = ProjectStatus.Completed,
        IsFeatured = true,
        StartDate = new DateOnly(2025, 9, 1),
        EndDate = new DateOnly(2026, 2, 28),
        TechnologySkills = [skills["aspnet-core"], skills["razor-pages"], skills["postgresql"], skills["docker"], skills["bootstrap"]],
        // The resume does not identify this project's architectural patterns or a public repository.
        Translations = Create(languages, code => new ProjectTranslation
        {
            Name = Text(code, "Sprachschule Berger — multilingual learning platform", "Sprachschule Berger — mehrsprachige Lernplattform", "مدرسه زبان Berger — پلتفرم آموزشی چندزبانه"),
            ShortDescription = Text(code,
                "An ASP.NET Core 9 web platform with teacher and student portals, task management and role-based access.",
                "Eine ASP.NET-Core-9-Webplattform mit Lehrer- und Schülerportalen, Aufgabenverwaltung und rollenbasierten Zugriffsrechten.",
                "یک پلتفرم وب با ASP.NET Core 9 شامل پنل معلم و دانش‌آموز، مدیریت تکالیف و کنترل دسترسی مبتنی بر نقش."),
            Overview = Text(code,
                "Completed project-based collaboration with Sprachschule Berger in Cologne, from September 2025 to February 2026.",
                "Abgeschlossene projektbasierte Zusammenarbeit mit der Sprachschule Berger in Köln von September 2025 bis Februar 2026.",
                "همکاری پروژه‌ای تکمیل‌شده با مدرسه زبان Berger در کلن، از سپتامبر ۲۰۲۵ تا فوریه ۲۰۲۶."),
            Description = Text(code,
                "The application uses ASP.NET Core 9 with Razor Pages, PostgreSQL and Docker. It provides teacher and student portals with task management, role-based authentication and authorization. Bootstrap 5 supports the responsive interface, while .resx resource files provide multilingual content.",
                "Die Anwendung nutzt ASP.NET Core 9 mit Razor Pages, PostgreSQL und Docker. Lehrer- und Schülerportale bieten Aufgabenverwaltung sowie rollenbasierte Authentifizierung und Autorisierung. Bootstrap 5 bildet die Grundlage der responsiven Oberfläche; .resx-Ressourcendateien ermöglichen die Mehrsprachigkeit.",
                "این برنامه از ASP.NET Core 9 همراه با Razor Pages، PostgreSQL و Docker استفاده می‌کند. پنل معلم و دانش‌آموز، مدیریت تکالیف و احراز هویت و مجوزدهی مبتنی بر نقش را ارائه می‌دهد. رابط واکنش‌گرا با Bootstrap 5 و محتوای چندزبانه با فایل‌های منبع .resx پیاده‌سازی شده است."),
            MyResponsibilities = Text(code,
                "Development of the web platform, teacher and student portals, task management, role-based access, responsive interface and multilingual resources.",
                "Entwicklung der Webplattform, Lehrer- und Schülerportale, Aufgabenverwaltung, rollenbasierten Zugriffe, responsiven Oberfläche und mehrsprachigen Ressourcen.",
                "توسعه پلتفرم وب، پنل معلم و دانش‌آموز، مدیریت تکالیف، دسترسی مبتنی بر نقش، رابط واکنش‌گرا و منابع چندزبانه."),
        }),
    };

    public static Education AerospaceDegree(IReadOnlyList<SupportedLanguage> languages) => new()
    {
        StartDate = 2010,
        EndDate = 2014,
        DisplayOrder = 1,
        Translations = Create(languages, code => new EducationTranslation
        {
            InstituteName = "Islamic Azad University, Najafabad",
            DegreeName = "Bachelor of Engineering (B.Eng.)",
            FieldOfStudy = Text(code, "Aerospace Engineering", "Luft- und Raumfahrttechnik", "مهندسی هوافضا"),
            Description = Text(code, "September 2010 – December 2014, Isfahan, Iran.", "September 2010 – Dezember 2014, Isfahan, Iran.", "سپتامبر ۲۰۱۰ تا دسامبر ۲۰۱۴، اصفهان، ایران."),
        }),
    };

    public static Certification GermanCertificate(IReadOnlyList<SupportedLanguage> languages) => new()
    {
        Institute = "telc",
        Level = "C1",
        Translations = Create(languages, code => new CertificationTranslation
        {
            Name = "telc Beruf Deutsch C1",
            Description = Text(code, "Professional German, C1 level.", "Berufsbezogene Deutschkenntnisse auf Niveau C1.", "زبان آلمانی حرفه‌ای در سطح C1."),
        }),
    };
}
