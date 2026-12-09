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
        DisplayName = "Sina Manesh",
        PhotoUrl = "/media/sina-hajianmanesh.png",
        IsAvailable = true,
        Translations = ResumeTranslations.Create(languages, code => new ProfileTranslation
        {
            Title = Text(code,
                "Software Engineer / .NET Developer",
                "Softwareentwickler / .NET-Entwickler",
                "مهندس نرم‌افزار / توسعه‌دهنده دات‌نت"),
            Description = Text(code,
                "Software engineer and .NET developer in Cologne, Germany. I build backends, web applications and APIs with C#, ASP.NET Core, PostgreSQL, SQL Server and Docker.",
                "Softwareentwickler und .NET-Entwickler in Köln. Ich entwickle Backends, Webanwendungen und APIs mit C#, ASP.NET Core, PostgreSQL, SQL Server und Docker.",
                "مهندس نرم‌افزار و توسعه‌دهندهٔ دات‌نت در کلن آلمان. بک‌اند، برنامه‌های وب و APIها را با C#، ASP.NET Core، PostgreSQL، SQL Server و Docker می‌سازم."),
            AboutMe = Text(code,
                "I am a software engineer with more than seven years of professional experience building backend and enterprise applications with C# and .NET. My work has covered telecommunications services, payment processing, customer management and the automation of business processes.\n\n" +
                "For Sprachschule Berger in Cologne, I completed a multilingual ASP.NET Core platform with teacher and student portals, task management and role-based access. I value clear software boundaries, SOLID principles, Domain-Driven Design and Clean Code, and I have supported and onboarded junior developers.\n\n" +
                "Beyond software engineering, I am interested in artificial intelligence, machine learning, continual learning and cybersecurity. I am currently working on ContinualETC, a research project on continual learning for encrypted network traffic classification, and developing DeutschRoom, a 3D German-learning game built with Unity and C#.",
                "Ich bin Softwareentwickler mit mehr als sieben Jahren Berufserfahrung in der Entwicklung von Backend- und Unternehmensanwendungen mit C# und .NET. Meine Arbeit umfasste Telekommunikationsdienste, Zahlungsabwicklung, Kundenverwaltung und die Automatisierung betrieblicher Abläufe.\n\n" +
                "Für die Sprachschule Berger in Köln habe ich eine mehrsprachige ASP.NET-Core-Plattform mit Lehrer- und Schülerportalen, Aufgabenverwaltung und rollenbasierten Zugriffsrechten umgesetzt. Klare Softwaregrenzen, SOLID-Prinzipien, Domain-Driven Design und Clean Code sind mir wichtig. Außerdem habe ich Junior-Entwickler fachlich unterstützt und eingearbeitet.\n\n" +
                "Über die Softwareentwicklung hinaus interessiere ich mich für künstliche Intelligenz, maschinelles Lernen, kontinuierliches Lernen und Cybersicherheit. Derzeit arbeite ich an ContinualETC, einem Forschungsprojekt zum kontinuierlichen Lernen für die Klassifikation verschlüsselten Netzwerkverkehrs, und entwickle DeutschRoom, ein 3D-Lernspiel für Deutsch mit Unity und C#.",
                "من مهندس نرم‌افزاری با بیش از هفت سال تجربهٔ حرفه‌ای در توسعهٔ برنامه‌های بک‌اند و سازمانی با C# و دات‌نت هستم. کارم شامل خدمات مخابراتی، پردازش پرداخت، مدیریت مشتریان و خودکارسازی فرایندهای کسب‌وکار بوده است.\n\n" +
                "برای آموزشگاه زبان Berger در کلن، یک پلتفرم چندزبانه با ASP.NET Core شامل پنل معلم و دانش‌آموز، مدیریت تکالیف و کنترل دسترسی مبتنی بر نقش تکمیل کردم. مرزبندی روشن نرم‌افزار، اصول SOLID، طراحی دامنه‌محور و کدنویسی تمیز برایم مهم است و در آموزش و راهنمایی توسعه‌دهندگان تازه‌کار نیز همکاری داشته‌ام.\n\n" +
                "فراتر از مهندسی نرم‌افزار، به هوش مصنوعی، یادگیری ماشین، یادگیری مستمر و امنیت سایبری علاقه دارم. در حال حاضر روی ContinualETC، پژوهشی دربارهٔ یادگیری مستمر برای طبقه‌بندی ترافیک رمزگذاری‌شدهٔ شبکه، کار می‌کنم و DeutschRoom، یک بازی سه‌بعدی آموزش زبان آلمانی با Unity و C#، را توسعه می‌دهم."),
            Location = Text(code, "Cologne, Germany", "Köln, Deutschland", "کلن، آلمان"),
            // The supplied PDF contains private address/referee details, so it is not published as a download.
            ResumeUrl = null,
        }),
    };

    public static Contact[] Contacts() =>
    [
        new() { Type = ContactType.Email, Value = "sina@sinahm.de", Url = "mailto:sina@sinahm.de", DisplayOrder = 0 },
        new() { Type = ContactType.LinkedIn, Value = "Sina Manesh", Url = "https://www.linkedin.com/in/sina-h", DisplayOrder = 1 },
        new() { Type = ContactType.GitHub, Value = "github.com/sinahajian", Url = "https://github.com/sinahajian", DisplayOrder = 2 },
        new() { Type = ContactType.Website, Value = "https://sinahm.de", Url = "https://sinahm.de", DisplayOrder = 3 },
        new() { Type = ContactType.ORCID, Value = "0009-0004-5753-4035", Url = "https://orcid.org/0009-0004-5753-4035", DisplayOrder = 4 },
    ];

    public static Language[] SpokenLanguages() =>
    [
        new() { Name = "فارسی / Persian", Level = LanguageLevel.Native, DisplayOrder = 0 },
        new() { Name = "Deutsch", Level = LanguageLevel.C1, Certificate = "telc Beruf Deutsch C1", DisplayOrder = 1 },
        new() { Name = "English", Level = LanguageLevel.B2, DisplayOrder = 2 },
    ];
}
