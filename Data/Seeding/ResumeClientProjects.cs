using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using static SinaHM.Data.Seeding.ResumeProjects;

namespace SinaHM.Data.Seeding;

/// <summary>Projects built for clients and companies. No private repository URLs or customer data.</summary>
internal static class ResumeClientProjects
{
    public static Project SprachschuleBerger(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) => new()
    {
        Type = ProjectType.Commercial,
        Status = ProjectStatus.Completed,
        IsFeatured = true,
        DisplayOrder = 0,
        StartDate = new DateOnly(2025, 9, 1),
        EndDate = new DateOnly(2026, 2, 28),
        WebsiteUrl = "https://www.sprachschuleberger.com",
        CoverImageUrl = Cover("sprachschule-berger"),
        TechnologySkills = [skills["aspnet-core"], skills["mvc"], skills["ef-core"], skills["postgresql"], skills["docker"], skills["bootstrap"]],
        Translations = Translate(languages,
            new ProjectCopy(
                "Sprachschule Berger",
                "School management and learning platform for a language school in Cologne.",
                "A web platform for Sprachschule Berger in Cologne that combines the school's public website, online course registration and accommodation offers with student and teacher portals, invoicing and document management. Built with ASP.NET Core MVC, Entity Framework Core and PostgreSQL; live at sprachschuleberger.com.",
                "Sprachschule Berger needed one system for its website and its daily school administration. I developed an ASP.NET Core MVC application with Entity Framework Core and PostgreSQL, packaged with Docker. Visitors can browse courses, register for fixed or flexible courses with price tiers, book trial lessons and request accommodation. Students get a portal with course chapters, exercises, vocabulary practice, grammar walkthroughs and their documents. Teachers manage chapters, resources, grammar articles and student answers. Administrators handle enrolments, attendance, payments, student accounts, discounts, newsletters, blog posts and website content. The system creates invoices and student documents as PDF files with QR codes for verification, sends automatic payment reminders and offers 16 interface languages, with automatic translation through DeepL. Role-based access separates students, teachers, administrators and a super administrator.",
                "I developed the entire application on my own: data model, back end, public website, the student, teacher and administration portals, PDF documents, localization and the Docker setup."),
            new ProjectCopy(
                "Sprachschule Berger",
                "Verwaltungs- und Lernplattform für eine Sprachschule in Köln.",
                "Eine Webplattform für die Sprachschule Berger in Köln, die Website, Online-Kursanmeldung und Unterkunftsangebote mit Schüler- und Lehrerportal, Rechnungsstellung und Dokumentenverwaltung verbindet. Entwickelt mit ASP.NET Core MVC, Entity Framework Core und PostgreSQL; online unter sprachschuleberger.com.",
                "Die Sprachschule Berger brauchte ein System für ihre Website und die tägliche Schulverwaltung. Ich habe eine ASP.NET-Core-MVC-Anwendung mit Entity Framework Core und PostgreSQL entwickelt, bereitgestellt mit Docker. Besucher können Kurse ansehen, sich für feste oder flexible Kurse mit Preisstaffeln anmelden, Probestunden buchen und Unterkünfte anfragen. Schülerinnen und Schüler erhalten ein Portal mit Kurskapiteln, Übungen, Vokabeltraining, Grammatik-Erklärungen und ihren Dokumenten. Lehrkräfte verwalten Kapitel, Materialien, Grammatikartikel und Antworten der Lernenden. Die Verwaltung bearbeitet Anmeldungen, Anwesenheit, Zahlungen, Schülerkonten, Rabatte, Newsletter, Blogbeiträge und Website-Inhalte. Das System erstellt Rechnungen und Schülerdokumente als PDF mit QR-Code zur Prüfung, verschickt automatische Zahlungserinnerungen und bietet 16 Oberflächensprachen mit automatischer Übersetzung über DeepL. Rollenbasierte Zugriffe trennen Lernende, Lehrkräfte, Administratoren und einen Super-Administrator.",
                "Ich habe die gesamte Anwendung allein entwickelt: Datenmodell, Backend, öffentliche Website, Schüler-, Lehrer- und Verwaltungsportal, PDF-Dokumente, Lokalisierung und Docker-Setup."),
            new ProjectCopy(
                "آموزشگاه زبان Berger",
                "پلتفرم مدیریت و آموزش برای یک آموزشگاه زبان در کلن.",
                "پلتفرمی وب برای آموزشگاه زبان Berger در کلن که وب‌سایت عمومی، ثبت‌نام آنلاین دوره‌ها و پیشنهادهای اقامت را با پنل دانش‌آموز و معلم، صدور صورت‌حساب و مدیریت اسناد یکجا می‌کند. ساخته‌شده با ASP.NET Core MVC، Entity Framework Core و PostgreSQL؛ فعال در sprachschuleberger.com.",
                "آموزشگاه زبان Berger به یک سامانهٔ واحد برای وب‌سایت و امور روزانهٔ مدرسه نیاز داشت. من یک برنامهٔ ASP.NET Core MVC با Entity Framework Core و PostgreSQL توسعه دادم که با Docker اجرا می‌شود. بازدیدکنندگان دوره‌ها را می‌بینند، در دوره‌های ثابت یا منعطف با سطوح قیمتی ثبت‌نام می‌کنند، جلسهٔ آزمایشی رزرو می‌کنند و اقامت درخواست می‌دهند. دانش‌آموزان پنلی با فصل‌های درسی، تمرین‌ها، تمرین واژگان، توضیح دستور زبان و اسناد خود دارند. معلمان فصل‌ها، منابع آموزشی، مقاله‌های دستوری و پاسخ‌های دانش‌آموزان را مدیریت می‌کنند. مدیران ثبت‌نام‌ها، حضور و غیاب، پرداخت‌ها، حساب دانش‌آموزان، تخفیف‌ها، خبرنامه، بلاگ و محتوای سایت را اداره می‌کنند. سامانه صورت‌حساب‌ها و اسناد دانش‌آموزی را به‌صورت PDF با کد QR برای تأیید می‌سازد، یادآوری پرداخت را خودکار می‌فرستد و ۱۶ زبان رابط کاربری با ترجمهٔ خودکار DeepL دارد. دسترسی‌ها بر اساس نقش برای دانش‌آموز، معلم، مدیر و مدیر ارشد جدا شده است.",
                "کل برنامه را به‌تنهایی توسعه دادم: مدل داده، بک‌اند، وب‌سایت عمومی، پنل‌های دانش‌آموز، معلم و مدیریت، اسناد PDF، بومی‌سازی و راه‌اندازی Docker.")),
    };

    public static Project TourAntalya(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) => new()
    {
        Type = ProjectType.Commercial,
        Status = ProjectStatus.Completed,
        IsFeatured = true,
        DisplayOrder = 1,
        StartDate = new DateOnly(2025, 9, 1),
        EndDate = new DateOnly(2026, 2, 1),
        // Client project: the public repository is not linked (it contains configuration that must be removed first).
        WebsiteUrl = "https://anbalya.com",
        CoverImageUrl = Cover("tourantalya"),
        TechnologySkills = [skills["aspnet-core"], skills["mvc"], skills["ef-core"], skills["postgresql"], skills["docker"]],
        Translations = Translate(languages,
            new ProjectCopy(
                "TourAntalya",
                "Tour booking website with online payment.",
                "A multilingual booking website, developed for a client, for tours in Antalya: visitors browse tours by category, book a date, pay online with PayPal and receive a confirmation email and PDF invoice. Managers maintain tours, reservations and content. Built with ASP.NET Core MVC and PostgreSQL; live at anbalya.com.",
                "TourAntalya is a booking website that I developed for a client offering tours, boat trips and experiences in Antalya. Visitors browse tours and categories, read tour details and facilities, choose a date and submit a reservation. Payment runs through PayPal with separate success and cancellation flows; the system then sends confirmation or failure emails and creates a PDF invoice. A protected manager area covers tours (including the weekdays a tour runs), reservations, contact messages, landing-page, about and facility content, payment options, PayPal and invoice settings, and email server settings. A language switcher and resource files support six languages: English, German, Persian, Arabic, Polish and Russian. The site is live at anbalya.com. It is built with ASP.NET Core MVC on .NET 9, Entity Framework Core and PostgreSQL, and runs in Docker. The public design is based on a Colorlib template.",
                "I developed the complete website for the client: booking and PayPal payment flow, manager area, PDF invoices, email notifications, localization and the Docker setup."),
            new ProjectCopy(
                "TourAntalya",
                "Buchungswebsite für Touren mit Online-Zahlung.",
                "Eine mehrsprachige Buchungswebsite, entwickelt für einen Kunden, für Touren in Antalya: Besucher finden Touren nach Kategorien, buchen einen Termin, zahlen online mit PayPal und erhalten eine Bestätigungs-E-Mail und eine PDF-Rechnung. Manager pflegen Touren, Reservierungen und Inhalte. Entwickelt mit ASP.NET Core MVC und PostgreSQL; online unter anbalya.com.",
                "TourAntalya ist eine Buchungswebsite, die ich für einen Kunden entwickelt habe, der Touren, Bootsausflüge und Erlebnisse in Antalya anbietet. Besucher durchsuchen Touren und Kategorien, lesen Details und Ausstattungsmerkmale, wählen einen Termin und senden eine Reservierung. Die Zahlung läuft über PayPal mit getrennten Abläufen für Erfolg und Abbruch; anschließend verschickt das System Bestätigungs- oder Fehler-E-Mails und erstellt eine PDF-Rechnung. Ein geschützter Managerbereich umfasst Touren (einschließlich der Wochentage, an denen sie stattfinden), Reservierungen, Kontaktanfragen, Inhalte für Startseite, „Über uns“ und Ausstattung, Zahlungsoptionen, PayPal- und Rechnungseinstellungen sowie E-Mail-Server-Einstellungen. Ein Sprachumschalter und Ressourcendateien unterstützen sechs Sprachen: Englisch, Deutsch, Persisch, Arabisch, Polnisch und Russisch. Die Website ist unter anbalya.com online. Sie basiert auf ASP.NET Core MVC mit .NET 9, Entity Framework Core und PostgreSQL und läuft in Docker. Das öffentliche Design beruht auf einer Colorlib-Vorlage.",
                "Ich habe die komplette Website für den Kunden entwickelt: Buchungs- und PayPal-Zahlungsablauf, Managerbereich, PDF-Rechnungen, E-Mail-Benachrichtigungen, Lokalisierung und Docker-Setup."),
            new ProjectCopy(
                "TourAntalya",
                "وب‌سایت رزرو تور با پرداخت آنلاین.",
                "وب‌سایت چندزبانهٔ رزرو تور در آنتالیا که برای یک مشتری توسعه داده شد: بازدیدکننده تورها را بر اساس دسته‌بندی می‌بیند، تاریخ را رزرو می‌کند، با PayPal پرداخت می‌کند و ایمیل تأیید و فاکتور PDF دریافت می‌کند. مدیران تورها، رزروها و محتوا را مدیریت می‌کنند. ساخته‌شده با ASP.NET Core MVC و PostgreSQL؛ فعال در anbalya.com.",
                "TourAntalya وب‌سایت رزروی است که برای مشتری‌ای ارائه‌دهندهٔ تور، گشت دریایی و تجربه‌های گردشگری در آنتالیا توسعه دادم. بازدیدکنندگان تورها و دسته‌ها را مرور می‌کنند، جزئیات و امکانات هر تور را می‌خوانند، تاریخ را انتخاب می‌کنند و درخواست رزرو می‌فرستند. پرداخت از طریق PayPal با مسیرهای جداگانه برای موفقیت و لغو انجام می‌شود؛ سپس سامانه ایمیل تأیید یا خطا می‌فرستد و فاکتور PDF می‌سازد. بخش محافظت‌شدهٔ مدیران شامل تورها (همراه با روزهای برگزاری در هفته)، رزروها، پیام‌های تماس، محتوای صفحهٔ اصلی، «دربارهٔ ما» و امکانات، گزینه‌های پرداخت، تنظیمات PayPal و فاکتور و تنظیمات سرور ایمیل است. انتخاب‌گر زبان و فایل‌های منبع از شش زبان پشتیبانی می‌کنند: انگلیسی، آلمانی، فارسی، عربی، لهستانی و روسی. سایت در anbalya.com فعال است. این سامانه با ASP.NET Core MVC روی ‎.NET 9، Entity Framework Core و PostgreSQL ساخته شده و در Docker اجرا می‌شود. طراحی بخش عمومی بر پایهٔ یک قالب Colorlib است.",
                "کل وب‌سایت را برای مشتری توسعه دادم: فرایند رزرو و پرداخت PayPal، بخش مدیران، فاکتورهای PDF، اعلان‌های ایمیلی، بومی‌سازی و راه‌اندازی Docker.")),
    };

    public static Project SohrevardiSchool(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) => new()
    {
        // Described by the owner; no source code available for verification. Not online any more.
        Type = ProjectType.Commercial,
        Status = ProjectStatus.Completed,
        DisplayOrder = 4,
        CoverImageUrl = Cover("sohrevardi-school"),
        TechnologySkills = [skills["blazor"], skills["dotnet"]],
        Translations = Translate(languages,
            new ProjectCopy(
                "Sohrevardi School",
                "School management and learning platform for a school in Isfahan.",
                "A web platform for Sohrevardi School in Isfahan, Iran. It brings the school's public website, online registration, portals for students and teachers, and the administration's everyday tools together in one system. Built with Blazor and .NET.",
                "Sohrevardi School needed one digital home for its public presence and its everyday organisation. This platform brings both together. Families and students find information about the school and its classes on the public website and can register online. Students have their own portal with their courses and learning materials, and teachers use a separate portal to manage their classes and resources. The school administration works in the same system to handle enrolments and student records, instead of spreading this work across paper forms and separate tools. Access is role-based, so students, teachers and administrators each see exactly what they need. The platform was built with Blazor and .NET for a school in Isfahan, Iran, around the way the school actually works."),
            new ProjectCopy(
                "Sohrevardi-Schule",
                "Verwaltungs- und Lernplattform für eine Schule in Isfahan.",
                "Eine Webplattform für die Sohrevardi-Schule in Isfahan (Iran). Sie vereint die Website der Schule, die Online-Anmeldung, Portale für Schüler und Lehrkräfte sowie die täglichen Werkzeuge der Verwaltung in einem System. Entwickelt mit Blazor und .NET.",
                "Die Sohrevardi-Schule brauchte ein gemeinsames digitales Zuhause für ihren öffentlichen Auftritt und ihre tägliche Organisation. Diese Plattform verbindet beides. Familien und Schüler finden auf der Website Informationen über die Schule und ihre Klassen und können sich online anmelden. Schülerinnen und Schüler haben ein eigenes Portal mit ihren Kursen und Lernmaterialien, Lehrkräfte verwalten ihre Klassen und Materialien in einem eigenen Portal. Die Schulverwaltung arbeitet im selben System, um Anmeldungen und Schülerdaten zu bearbeiten, statt die Arbeit auf Papierformulare und verschiedene Werkzeuge zu verteilen. Der Zugriff ist rollenbasiert, sodass Lernende, Lehrkräfte und Verwaltung jeweils genau das sehen, was sie brauchen. Die Plattform wurde mit Blazor und .NET für eine Schule in Isfahan im Iran entwickelt – passend zu ihren tatsächlichen Abläufen."),
            new ProjectCopy(
                "مدرسهٔ سهروردی",
                "پلتفرم مدیریت و آموزش برای مدرسه‌ای در اصفهان.",
                "پلتفرمی وب برای مدرسهٔ سهروردی در اصفهان. وب‌سایت عمومی مدرسه، ثبت‌نام آنلاین، پنل‌های دانش‌آموز و معلم و ابزارهای روزانهٔ کادر اداری را در یک سامانه گرد هم می‌آورد. ساخته‌شده با Blazor و ‎.NET.",
                "مدرسهٔ سهروردی به یک خانهٔ دیجیتال واحد برای حضور عمومی و سازمان‌دهی روزانه‌اش نیاز داشت و این پلتفرم هر دو را یکجا فراهم می‌کند. خانواده‌ها و دانش‌آموزان اطلاعات مدرسه و کلاس‌ها را در وب‌سایت عمومی می‌بینند و می‌توانند آنلاین ثبت‌نام کنند. دانش‌آموزان پنل خودشان را با دوره‌ها و منابع آموزشی دارند و معلمان در پنلی جداگانه کلاس‌ها و منابعشان را مدیریت می‌کنند. کادر اداری مدرسه در همین سامانه ثبت‌نام‌ها و پروندهٔ دانش‌آموزان را رسیدگی می‌کند، به‌جای آنکه کار میان فرم‌های کاغذی و ابزارهای پراکنده تقسیم شود. دسترسی‌ها بر اساس نقش است تا دانش‌آموز، معلم و مدیر هر کدام دقیقاً همان چیزی را ببینند که نیاز دارند. این پلتفرم با Blazor و ‎.NET برای مدرسه‌ای در اصفهان و متناسب با روند واقعی کار آن ساخته شده است.")),
    };

    public static Project ToolRetailerWebsite(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) => new()
    {
        // Internally "AryanaTools". The company is not named publicly until the owner confirms permission.
        Type = ProjectType.Commercial,
        Status = ProjectStatus.Completed,
        DisplayOrder = 5,
        CoverImageUrl = Cover("tool-retailer-website"),
        TechnologySkills = [skills["blazor"], skills["dotnet"]],
        ArchitectureSkills = [skills["onion-architecture"]],
        Translations = Translate(languages,
            new ProjectCopy(
                "Website for a tool retailer",
                "Company website for a tool retailer, built with Blazor and .NET.",
                "A company website for a tool retailer, built with Blazor and .NET. The code follows the Onion Architecture, which keeps the business logic at the centre and independent of the user interface and data access.",
                "This project gave a tool retailer a professional presence on the web, presenting the company and its products online. It is built with Blazor and .NET, which makes it possible to write interactive web pages in C# instead of JavaScript. The code follows the Onion Architecture: the domain model sits at the centre, application services surround it, and infrastructure such as data access and the Blazor user interface form the outer layers. Dependencies point inward only, so business rules stay independent of frameworks and storage, and each layer can be tested and changed on its own."),
            new ProjectCopy(
                "Website für einen Werkzeughändler",
                "Unternehmenswebsite für einen Werkzeughändler mit Blazor und .NET.",
                "Eine Unternehmenswebsite für einen Werkzeughändler, entwickelt mit Blazor und .NET. Der Code folgt der Onion-Architektur, die die Geschäftslogik ins Zentrum stellt und unabhängig von Oberfläche und Datenzugriff hält.",
                "Dieses Projekt verschaffte einem Werkzeughändler einen professionellen Auftritt im Web und stellt das Unternehmen und seine Produkte online vor. Es ist mit Blazor und .NET entwickelt, wodurch interaktive Webseiten in C# statt in JavaScript entstehen. Der Code folgt der Onion-Architektur: Im Zentrum steht das Domänenmodell, darum liegen die Anwendungsdienste, und die Infrastruktur – Datenzugriff und Blazor-Oberfläche – bildet die äußeren Schichten. Abhängigkeiten zeigen nur nach innen, sodass Geschäftsregeln unabhängig von Frameworks und Speicherung bleiben und jede Schicht für sich getestet und geändert werden kann."),
            new ProjectCopy(
                "وب‌سایت فروشندهٔ ابزار",
                "وب‌سایت شرکتی برای یک فروشندهٔ ابزار با Blazor و ‎.NET.",
                "وب‌سایت شرکتی برای یک فروشندهٔ ابزار، ساخته‌شده با Blazor و ‎.NET. کد از معماری پیازی (Onion) پیروی می‌کند که منطق کسب‌وکار را در مرکز و مستقل از رابط کاربری و دسترسی به داده نگه می‌دارد.",
                "این پروژه برای یک فروشندهٔ ابزار حضوری حرفه‌ای در وب فراهم کرد و شرکت و محصولاتش را آنلاین معرفی می‌کند. سایت با Blazor و ‎.NET ساخته شده که نوشتن صفحه‌های تعاملی وب را با C# به‌جای JavaScript ممکن می‌کند. کد از معماری پیازی پیروی می‌کند: مدل دامنه در مرکز است، سرویس‌های برنامه گرد آن قرار دارند و زیرساخت، یعنی دسترسی به داده و رابط کاربری Blazor، لایه‌های بیرونی را می‌سازند. وابستگی‌ها فقط به سمت داخل هستند؛ بنابراین قواعد کسب‌وکار مستقل از فریم‌ورک و ذخیره‌سازی می‌مانند و هر لایه جداگانه قابل آزمون و تغییر است.")),
    };
}
