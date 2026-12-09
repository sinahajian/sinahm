using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Translations;
using static SinaHM.Data.Seeding.ResumeTranslations;

namespace SinaHM.Data.Seeding;

internal static class ResumeCurrentWork
{
    public static Project DeutschRoom(
        IReadOnlyList<SupportedLanguage> languages,
        IReadOnlyDictionary<string, Skill> skills) => new()
    {
        Type = ProjectType.Personal,
        Status = ProjectStatus.InProgress,
        IsFeatured = true,
        DisplayOrder = 0,
        GitHubUrl = "https://github.com/sinahajian/DeutschRoom",
        TechnologySkills = [skills["csharp"]],
        Translations = Create(languages, code => new ProjectTranslation
        {
            Name = "DeutschRoom",
            ShortDescription = Text(code,
                "A 3D German-learning game in development with Unity and C#.",
                "Ein 3D-Lernspiel für Deutsch, entwickelt mit Unity und C#.",
                "بازی سه‌بعدی آموزش زبان آلمانی در دست توسعه با Unity و سی‌شارپ."),
            Overview = Text(code,
                "A team project for practising German vocabulary in a virtual room.",
                "Ein Teamprojekt, mit dem sich deutsche Wörter in einem virtuellen Raum üben lassen sollen.",
                "یک پروژه تیمی برای تمرین واژگان آلمانی در یک اتاق مجازی."),
            Description = Text(code,
                "The concept connects German vocabulary with everyday objects and simple search tasks in a 3D environment. The game is still in development.",
                "Das Konzept verbindet deutsche Wörter mit Alltagsgegenständen und einfachen Suchaufgaben in einer 3D-Umgebung. Das Spiel ist noch in Entwicklung.",
                "ایده این است که واژه‌های آلمانی با اشیای روزمره و تمرین‌های ساده جست‌وجو در یک محیط سه‌بعدی پیوند بخورند. بازی هنوز در دست توسعه است."),
        }),
    };

    public static Project Portfolio(
        IReadOnlyList<SupportedLanguage> languages,
        IReadOnlyDictionary<string, Skill> skills) => new()
    {
        Type = ProjectType.Personal,
        Status = ProjectStatus.InProgress,
        IsFeatured = true,
        DisplayOrder = 1,
        GitHubUrl = "https://github.com/sinahajian/sinahm",
        TechnologySkills = [skills["aspnet-core"], skills["ef-core"], skills["postgresql"], skills["docker"]],
        Translations = Create(languages, code => new ProjectTranslation
        {
            Name = Text(code, "Engineering portfolio", "Entwicklerportfolio", "پورتفولیوی مهندسی نرم‌افزار"),
            ShortDescription = Text(code,
                "A multilingual portfolio built with ASP.NET Core and React.",
                "Ein mehrsprachiges Portfolio mit ASP.NET Core und React.",
                "یک پورتفولیوی چندزبانه با ASP.NET Core و React."),
            Overview = Text(code,
                "A public portfolio in English, German and Persian with a separate editing area.",
                "Ein öffentliches Portfolio auf Englisch, Deutsch und Persisch mit einem separaten Bearbeitungsbereich.",
                "یک پورتفولیوی عمومی به انگلیسی، آلمانی و فارسی با بخش جداگانه برای ویرایش محتوا."),
            Description = Text(code,
                "The React and TypeScript frontend uses an ASP.NET Core API. EF Core and PostgreSQL store portfolio content, and Docker Compose defines the local services.",
                "Das Frontend mit React und TypeScript greift auf eine ASP.NET-Core-API zu. EF Core und PostgreSQL speichern die Inhalte; Docker Compose definiert die lokalen Dienste.",
                "رابط React و TypeScript به یک API مبتنی بر ASP.NET Core متصل است. محتوا با EF Core و PostgreSQL ذخیره می‌شود و سرویس‌های محلی در Docker Compose تعریف شده‌اند."),
        }),
    };

    public static Research ContinualEtc(IReadOnlyList<SupportedLanguage> languages) => new()
    {
        Status = ResearchStatus.InProgress,
        GitHubUrl = "https://github.com/sinahajian/continual-etc-dataset-analysis",
        Translations = Create(languages, code => new ResearchTranslation
        {
            Title = Text(code,
                "ContinualETC: Continual Learning for Encrypted Traffic Classification",
                "ContinualETC: Kontinuierliches Lernen zur Klassifikation verschlüsselten Netzwerkverkehrs",
                "ContinualETC: یادگیری مستمر برای طبقه‌بندی ترافیک رمزگذاری‌شده شبکه"),
            Abstract = Text(code,
                "Ongoing research prepared in IEEE format. The project explores how classifiers can learn new classes of encrypted network traffic. The current work uses Python and pandas to examine class imbalance and check the consistency of handshake indicators in a five-class dataset.",
                "Laufendes Forschungsprojekt mit einem Manuskript im IEEE-Format. Untersucht wird, wie Klassifikationsmodelle neue Klassen verschlüsselten Netzwerkverkehrs dazulernen können. Der aktuelle Arbeitsschritt nutzt Python und pandas, um das Klassenungleichgewicht und die Übereinstimmung von Handshake-Markierungen in einem Datensatz mit fünf Klassen zu prüfen.",
                "پژوهشی در حال انجام با پیش‌نویسی در قالب IEEE که بررسی می‌کند مدل‌های طبقه‌بندی چگونه کلاس‌های جدید ترافیک رمزگذاری‌شده شبکه را یاد می‌گیرند. در مرحله فعلی، با Python و pandas عدم توازن کلاس‌ها و هم‌خوانی نشانگرهای دست‌دهی در یک مجموعه‌داده پنج‌کلاسه بررسی می‌شود."),
            Keywords = code switch
            {
                "de" => ["Kontinuierliches Lernen", "Verschlüsselter Netzwerkverkehr", "Klassifikation", "Datenqualität"],
                "fa" => ["یادگیری مستمر", "ترافیک رمزگذاری‌شده شبکه", "طبقه‌بندی", "کیفیت داده"],
                _ => ["Continual learning", "Encrypted network traffic", "Classification", "Data quality"],
            },
        }),
    };
}
