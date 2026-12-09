using SinaHM.Domain.Entities;
using SinaHM.Domain.Translations;
using static SinaHM.Data.Seeding.ResumeTranslations;

namespace SinaHM.Data.Seeding;

internal static class ResumeExperience
{
    public static WorkExperience[] Create(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) =>
    [
        new()
        {
            CompanyName = "Sprachschule Berger Köln",
            StartDate = new DateOnly(2025, 9, 1),
            EndDate = new DateOnly(2026, 2, 28),
            DisplayOrder = 0,
            Skills = [skills["aspnet-core"], skills["mvc"], skills["ef-core"], skills["postgresql"], skills["docker"], skills["bootstrap"]],
            Translations = ResumeTranslations.Create(languages, code => new WorkExperienceTranslation
            {
                JobTitle = Text(code, "Software Developer (project-based collaboration)", "Softwareentwickler (projektbasierte Zusammenarbeit)", "توسعه‌دهنده نرم‌افزار (همکاری پروژه‌ای)"),
                Location = Text(code, "Cologne, Germany", "Köln, Deutschland", "کلن، آلمان"),
                Description = Text(code, "Development of a multilingual web platform as part of a completed project.", "Entwicklung einer mehrsprachigen Webplattform im Rahmen eines abgeschlossenen Projekts.", "توسعه یک پلتفرم وب چندزبانه در قالب یک پروژه تکمیل‌شده."),
                Responsibilities =
                [
                    Text(code, "Built the platform with ASP.NET Core MVC (.NET 10), Entity Framework Core, PostgreSQL and Docker.", "Entwicklung mit ASP.NET Core MVC (.NET 10), Entity Framework Core, PostgreSQL und Docker.", "توسعه پلتفرم با ASP.NET Core MVC (‎.NET 10)، Entity Framework Core، PostgreSQL و Docker."),
                    Text(code, "Implemented teacher and student portals with task management, role-based authentication and authorization.", "Implementierung eines Lehrer- und Schülerportals mit Aufgabenverwaltung sowie rollenbasierter Authentifizierung und Autorisierung.", "پیاده‌سازی پنل معلم و دانش‌آموز، مدیریت تکالیف و احراز هویت و مجوزدهی مبتنی بر نقش."),
                    Text(code, "Created a responsive Bootstrap 5 interface and JSON-based localization for 16 interface languages.", "Umsetzung einer responsiven Oberfläche mit Bootstrap 5 und JSON-basierter Lokalisierung für 16 Oberflächensprachen.", "ساخت رابط واکنش‌گرا با Bootstrap 5 و بومی‌سازی مبتنی بر JSON برای ۱۶ زبان رابط کاربری."),
                ],
            }),
        },
        new()
        {
            CompanyName = "LOTUS TEL",
            StartDate = new DateOnly(2023, 1, 1),
            EndDate = new DateOnly(2024, 4, 30),
            DisplayOrder = 1,
            Skills = [skills["csharp"], skills["dotnet"], skills["microservices"], skills["sql-server"], skills["postgresql"], skills["mongodb"]],
            Translations = ResumeTranslations.Create(languages, code => new WorkExperienceTranslation
            {
                JobTitle = Text(code, "Backend Developer", "Backend Developer", "توسعه‌دهنده بک‌اند"),
                Location = Text(code, "Isfahan, Iran", "Isfahan, Iran", "اصفهان، ایران"),
                Description = Text(code, "Backend development for telecommunications, payment processing and customer management.", "Backend-Entwicklung für Telekommunikationsdienste, Zahlungsabwicklung und Kundenverwaltung.", "توسعه بک‌اند برای خدمات مخابراتی، پردازش پرداخت و مدیریت مشتریان."),
                Responsibilities =
                [
                    Text(code, "Developed backend components and APIs with C# and .NET.", "Entwicklung von Backend-Komponenten und APIs mit C# und .NET.", "توسعه مؤلفه‌های بک‌اند و APIها با C# و دات‌نت."),
                    Text(code, "Contributed to a microservices architecture and optimization of API response times and server utilization.", "Mitwirkung an einer Microservices-Architektur sowie an der Optimierung von API-Antwortzeiten und Serverauslastung.", "همکاری در معماری میکروسرویس و بهینه‌سازی زمان پاسخ APIها و مصرف منابع سرور."),
                    Text(code, "Integrated SQL Server, PostgreSQL and MongoDB; supported and onboarded junior developers.", "Anbindung von SQL Server, PostgreSQL und MongoDB sowie fachliche Unterstützung und Einarbeitung von Junior-Entwicklern.", "اتصال SQL Server، PostgreSQL و MongoDB و راهنمایی و آموزش توسعه‌دهندگان تازه‌کار."),
                ],
            }),
        },
        new()
        {
            CompanyName = "SHEGA",
            StartDate = new DateOnly(2020, 12, 1),
            EndDate = new DateOnly(2022, 12, 31),
            DisplayOrder = 2,
            Translations = ResumeTranslations.Create(languages, code => new WorkExperienceTranslation
            {
                JobTitle = Text(code, "Software Developer", "Softwareentwickler", "توسعه‌دهنده نرم‌افزار"),
                Location = Text(code, "Isfahan, Iran", "Isfahan, Iran", "اصفهان، ایران"),
                Description = Text(code, "Software for marketing automation and internal business processes.", "Software zur Automatisierung von Marketinginteraktionen und betrieblichen Abläufen.", "توسعه نرم‌افزار برای خودکارسازی تعاملات بازاریابی و فرایندهای داخلی کسب‌وکار."),
                Responsibilities =
                [
                    Text(code, "Developed a system to automate marketing interactions and business operations.", "Entwicklung eines Systems zur Automatisierung von Marketinginteraktionen und betrieblichen Abläufen.", "توسعه سیستمی برای خودکارسازی تعاملات بازاریابی و عملیات کسب‌وکار."),
                    Text(code, "Implemented employee tracking to provide real-time information for internal processes.", "Implementierung eines Mitarbeiter-Tracking-Systems zur Bereitstellung von Echtzeitinformationen für interne Prozesse.", "پیاده‌سازی سامانه ردیابی کارکنان برای ارائه اطلاعات بلادرنگ در فرایندهای داخلی."),
                    Text(code, "Built accounting-system interfaces to automate data exchange.", "Entwicklung von Schnittstellen zu Buchhaltungssystemen zur Automatisierung des Datenaustauschs.", "توسعه رابط با سیستم‌های حسابداری برای خودکارسازی تبادل داده."),
                ],
            }),
        },
        new()
        {
            CompanyName = "Nikoodade Zigurat",
            StartDate = new DateOnly(2017, 8, 1),
            EndDate = new DateOnly(2020, 9, 30),
            DisplayOrder = 3,
            Translations = ResumeTranslations.Create(languages, code => new WorkExperienceTranslation
            {
                JobTitle = Text(code, "Software Developer", "Softwareentwickler", "توسعه‌دهنده نرم‌افزار"),
                Location = Text(code, "Isfahan, Iran", "Isfahan, Iran", "اصفهان، ایران"),
                Description = Text(code, "Backend and enterprise applications for high transaction loads.", "Backend- und Unternehmensanwendungen für hohe Transaktionslasten.", "برنامه‌های بک‌اند و سازمانی برای بار تراکنشی بالا."),
                Responsibilities =
                [
                    Text(code, "Contributed to the development and maintenance of enterprise applications.", "Mitwirkung an der Entwicklung und Wartung von Unternehmensanwendungen.", "همکاری در توسعه و نگهداری برنامه‌های سازمانی."),
                    Text(code, "Optimized performance, stability and availability of existing systems.", "Optimierung bestehender Systeme hinsichtlich Performance, Stabilität und Verfügbarkeit.", "بهینه‌سازی عملکرد، پایداری و دسترس‌پذیری سیستم‌های موجود."),
                    Text(code, "Analyzed and resolved technical issues and contributed to software architecture improvements.", "Analyse und Behebung technischer Probleme sowie Mitwirkung an der Weiterentwicklung der Softwarearchitektur.", "تحلیل و رفع مشکلات فنی و همکاری در بهبود معماری نرم‌افزار."),
                ],
            }),
        },
    ];
}
