using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Translations;
using static SinaHM.Data.Seeding.ResumeTranslations;

namespace SinaHM.Data.Seeding;

internal static class ResumeProfile
{
    public static List<SupportedLanguage> Languages() =>
    [
        new() { Code = "en", Name = "English", NativeName = "English", IsDefault = true, DisplayOrder = 0 },
        new() { Code = "de", Name = "German", NativeName = "Deutsch", DisplayOrder = 1 },
        new() { Code = "fa", Name = "Persian", NativeName = "فارسی", IsRtl = true, DisplayOrder = 2 },
    ];

    public static Profile Create(IReadOnlyList<SupportedLanguage> languages) => new()
    {
        FirstName = "Sina",
        LastName = "Hajianmanesh",
        PhotoUrl = "/media/sina-hajianmanesh.png",
        // Availability is not stated in the resume; do not infer it from employment dates.
        IsAvailable = false,
        Translations = ResumeTranslations.Create(languages, code => new ProfileTranslation
        {
            Title = Text(code,
                "C# / .NET Software Engineer · ASP.NET Core · Backend Development",
                "C# / .NET Softwareentwickler · ASP.NET Core · Backend-Entwicklung",
                "مهندس نرم‌افزار C# و دات‌نت · ASP.NET Core · توسعه بک‌اند"),
            Description = Text(code,
                "Software engineer in Cologne building C#/.NET backends, ASP.NET Core web applications and APIs. Experience with PostgreSQL, SQL Server, Docker and microservices.",
                "Softwareentwickler in Köln für C#/.NET-Backends, ASP.NET-Core-Webanwendungen und APIs. Erfahrung mit PostgreSQL, SQL Server, Docker und Microservices.",
                "مهندس نرم‌افزار ساکن کلن با تجربه در توسعه بک‌اند C# و دات‌نت، برنامه‌های وب ASP.NET Core و APIها؛ با PostgreSQL، SQL Server، Docker و میکروسرویس‌ها."),
            AboutMe = Text(code,
                "I develop backend and enterprise applications with C# and .NET. My work includes telecommunications services, payment processing, customer management and business-process automation.\n\nFor Sprachschule Berger in Cologne, I completed a multilingual ASP.NET Core 9 platform with teacher and student portals, task management and role-based access. I value clear software boundaries, SOLID principles, Domain-Driven Design and Clean Code, and have supported and onboarded junior developers.",
                "Ich entwickle Backend- und Unternehmensanwendungen mit C# und .NET. Meine Arbeit umfasst Telekommunikationsdienste, Zahlungsabwicklung, Kundenverwaltung und die Automatisierung betrieblicher Abläufe.\n\nFür die Sprachschule Berger in Köln habe ich eine mehrsprachige Plattform mit ASP.NET Core 9, Lehrer- und Schülerportalen, Aufgabenverwaltung und rollenbasierten Zugriffsrechten umgesetzt. Klare Softwaregrenzen, SOLID-Prinzipien, Domain-Driven Design und Clean Code sind mir wichtig. Außerdem habe ich Junior-Entwickler fachlich unterstützt und eingearbeitet.",
                "من برنامه‌های بک‌اند و سازمانی را با C# و دات‌نت توسعه می‌دهم. تجربه‌ام شامل خدمات مخابراتی، پردازش پرداخت، مدیریت مشتریان و خودکارسازی فرایندهای کسب‌وکار است.\n\nبرای مدرسه زبان Berger در کلن، یک پلتفرم چندزبانه با ASP.NET Core 9، پنل معلم و دانش‌آموز، مدیریت تکالیف و کنترل دسترسی مبتنی بر نقش پیاده‌سازی کردم. مرزبندی روشن نرم‌افزار، اصول SOLID، طراحی دامنه‌محور و کدنویسی تمیز برایم اهمیت دارند. همچنین در آموزش و راهنمایی توسعه‌دهندگان تازه‌کار همکاری داشته‌ام."),
            Location = Text(code, "Cologne, Germany", "Köln, Deutschland", "کلن، آلمان"),
            // The supplied PDF contains private address/referee details, so it is not published as a download.
            ResumeUrl = null,
        }),
    };

    public static Contact[] Contacts() =>
    [
        new() { Type = ContactType.Email, Value = "Sina.hajian@protonmail.com", Url = "mailto:Sina.hajian@protonmail.com", DisplayOrder = 0 },
        new() { Type = ContactType.LinkedIn, Value = "Sina Hajianmanesh", Url = "https://www.linkedin.com/in/sina-h/", DisplayOrder = 1 },
        new() { Type = ContactType.GitHub, Value = "sinahajian", Url = "https://github.com/sinahajian", DisplayOrder = 2 },
    ];

    public static Language[] SpokenLanguages() =>
    [
        new() { Name = "فارسی / Persian", Level = LanguageLevel.Native, DisplayOrder = 0 },
        new() { Name = "Deutsch", Level = LanguageLevel.C1, Certificate = "telc Beruf Deutsch C1", DisplayOrder = 1 },
        new() { Name = "English", Level = LanguageLevel.B2, DisplayOrder = 2 },
    ];
}
