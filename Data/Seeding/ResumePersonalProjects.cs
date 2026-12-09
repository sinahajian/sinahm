using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using static SinaHM.Data.Seeding.ResumeProjects;

namespace SinaHM.Data.Seeding;

/// <summary>Personal and university projects.</summary>
internal static class ResumePersonalProjects
{
    public static Project DeutschRoom(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) => new()
    {
        Type = ProjectType.Personal,
        Status = ProjectStatus.InProgress,
        IsFeatured = true,
        DisplayOrder = 2,
        StartDate = new DateOnly(2026, 10, 1),
        GitHubUrl = "https://github.com/sinahajian/DeutschRoom",
        CoverImageUrl = Cover("deutschroom"),
        TechnologySkills = [skills["unity"], skills["csharp"]],
        Translations = Translate(languages,
            new ProjectCopy(
                "DeutschRoom",
                "3D German-learning game built with Unity.",
                "DeutschRoom is a 3D game for learning German through everyday tasks in a virtual home. Players read or listen to instructions, find objects and carry out actions, building from vocabulary to grammar and household situations. Built with Unity 6 and C#; still in development.",
                "DeutschRoom teaches German through action rather than word lists. The player explores a furnished 3D home, chooses a support language and receives each instruction as text or audio. Every task has a concrete target: find the spoon, put an object in the right place or change the state of a device. The course starts with object names and gradually moves to grammar exercises and multi-step household scenarios; it currently contains 428 tasks. Wrong answers explain the mistake without revealing the solution, and a map and instruction translations help when the player is stuck. Progress and object positions are saved on the device, and free practice remains available after the course. The game runs with touch or mouse-and-keyboard controls. Rooms, objects and vocabulary are kept in structured data files, and the design is documented in English, German and Persian. The game is in active development and has not been released.",
                "A solo project: game design, Unity development, course content and the design documentation in three languages."),
            new ProjectCopy(
                "DeutschRoom",
                "3D-Lernspiel für Deutsch, entwickelt mit Unity.",
                "DeutschRoom ist ein 3D-Spiel, mit dem man Deutsch durch Alltagsaufgaben in einer virtuellen Wohnung lernt. Spielende lesen oder hören Anweisungen, finden Gegenstände und führen Handlungen aus – vom Wortschatz bis zu Grammatik und Alltagssituationen. Entwickelt mit Unity 6 und C#; noch in Entwicklung.",
                "DeutschRoom vermittelt Deutsch durch Handeln statt durch Wortlisten. Spielende erkunden eine eingerichtete 3D-Wohnung, wählen eine Hilfssprache und erhalten jede Anweisung als Text oder Audio. Jede Aufgabe hat ein konkretes Ziel: den Löffel finden, einen Gegenstand an den richtigen Platz stellen oder ein Gerät ein- und ausschalten. Der Lernpfad beginnt mit den Namen von Gegenständen und führt schrittweise zu Grammatikübungen und mehrstufigen Alltagssituationen im Haushalt; derzeit umfasst er 428 Aufgaben. Falsche Antworten erklären den Fehler, ohne die Lösung zu verraten; eine Karte und übersetzte Anweisungen helfen weiter. Fortschritt und Positionen der Gegenstände werden auf dem Gerät gespeichert, und nach dem Kurs bleibt freies Üben möglich. Das Spiel lässt sich per Touch oder mit Maus und Tastatur steuern. Räume, Gegenstände und Wortschatz liegen in strukturierten Datendateien; das Design ist auf Deutsch, Englisch und Persisch dokumentiert. Das Spiel ist in aktiver Entwicklung und noch nicht veröffentlicht.",
                "Ein Soloprojekt: Spieldesign, Unity-Entwicklung, Kursinhalte und die Design-Dokumentation in drei Sprachen."),
            new ProjectCopy(
                "DeutschRoom",
                "بازی سه‌بعدی آموزش زبان آلمانی با Unity.",
                "DeutschRoom یک بازی سه‌بعدی برای یادگیری زبان آلمانی از طریق کارهای روزمره در یک خانهٔ مجازی است. بازیکن دستورها را می‌خواند یا می‌شنود، وسایل را پیدا می‌کند و کار خواسته‌شده را انجام می‌دهد؛ از واژگان تا دستور زبان و موقعیت‌های روزمره. ساخته‌شده با Unity 6 و C#؛ در حال توسعه.",
                "DeutschRoom زبان آلمانی را به‌جای فهرست واژه‌ها، از راه انجام کار آموزش می‌دهد. بازیکن در یک خانهٔ سه‌بعدی مبله می‌گردد، زبان راهنما را انتخاب می‌کند و هر دستور را به‌صورت متن یا صدا دریافت می‌کند. هر وظیفه هدف مشخصی دارد: پیدا کردن قاشق، گذاشتن وسیله در جای درست یا تغییر وضعیت یک دستگاه. مسیر درسی با نام اشیا آغاز می‌شود و به‌تدریج به تمرین‌های دستور زبان و موقعیت‌های چندمرحله‌ای خانگی می‌رسد و اکنون ۴۲۸ وظیفه دارد. پاسخ نادرست، خطا را توضیح می‌دهد بی‌آنکه جواب را لو بدهد و نقشه و ترجمهٔ دستورها به بازیکن کمک می‌کنند. پیشرفت و جای اشیا روی دستگاه ذخیره می‌شود و پس از پایان دوره، تمرین آزاد در دسترس است. بازی با لمس یا ماوس و صفحه‌کلید کنترل می‌شود. اتاق‌ها، اشیا و واژگان در فایل‌های دادهٔ ساختاریافته نگهداری می‌شوند و طراحی بازی به فارسی، انگلیسی و آلمانی مستند شده است. بازی در حال توسعه است و هنوز منتشر نشده است.",
                "پروژه‌ای انفرادی: طراحی بازی، توسعه با Unity، محتوای درسی و مستندات طراحی به سه زبان.")),
    };

    public static Project PaperToWorld(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) => new()
    {
        // University project; the repository is private and therefore not linked.
        Type = ProjectType.Academic,
        Status = ProjectStatus.InProgress,
        IsFeatured = true,
        DisplayOrder = 3,
        StartDate = new DateOnly(2026, 11, 1),
        CoverImageUrl = Cover("papertoworld"),
        TechnologySkills = [skills["unity"], skills["csharp"], skills["cpp"]],
        Translations = Translate(languages,
            new ProjectCopy(
                "PaperToWorld",
                "Unity tool that turns drawings on paper into game sprites.",
                "PaperToWorld is a Unity package that finds a sheet of white paper in a photo or live camera image, corrects its perspective and cuts out the drawings on it as transparent sprites. Image processing runs in C++ with C# fallbacks. A university project, still in development.",
                "PaperToWorld (repository name: PaperToUnity) lets a Unity scene use drawings made on real paper. The user imports a photo or points a camera at a sheet; the package detects the page, corrects its perspective, separates ink from paper and returns each drawing as a transparent sprite in its original colours. A dedicated photo detector estimates the paper's colour at every pixel, so shadows and coloured light are not mistaken for drawings. The pixel pipeline is written in dependency-free C++17 with matching managed C# fallbacks, and the package is split into Core, Application, Processing and Unity layers. On a synthetic benchmark, the new photo detector found the page in scenes where the previous version failed and cut the page-corner error on a clean photo from 9.2 to 1.4 pixels. Results export as PNG and JSON. Unity player builds and on-device camera tests are still pending.",
                "I designed and developed the package: the C++ image-processing pipeline, the C# Unity integration, the benchmark and the documentation."),
            new ProjectCopy(
                "PaperToWorld",
                "Unity-Werkzeug, das Zeichnungen auf Papier in Spielgrafiken verwandelt.",
                "PaperToWorld ist ein Unity-Paket, das ein weißes Blatt Papier in einem Foto oder Live-Kamerabild erkennt, die Perspektive korrigiert und die Zeichnungen darauf als transparente Sprites ausschneidet. Die Bildverarbeitung läuft in C++ mit C#-Fallbacks. Ein Universitätsprojekt, noch in Entwicklung.",
                "PaperToWorld (Repository-Name: PaperToUnity) macht Zeichnungen auf echtem Papier in einer Unity-Szene nutzbar. Man importiert ein Foto oder richtet die Kamera auf ein Blatt; das Paket erkennt die Seite, korrigiert die Perspektive, trennt Tinte vom Papier und liefert jede Zeichnung als transparentes Sprite in ihren Originalfarben. Ein eigener Fotodetektor schätzt die Papierfarbe an jedem Pixel, sodass Schatten und farbiges Licht nicht als Zeichnung gelten. Die Pixelverarbeitung ist in abhängigkeitsfreiem C++17 geschrieben, mit gleichwertigen C#-Fallbacks; das Paket ist in die Schichten Core, Application, Processing und Unity gegliedert. In einem synthetischen Benchmark fand der neue Fotodetektor die Seite auch dort, wo die Vorversion scheiterte, und senkte den Eckfehler bei einem sauberen Foto von 9,2 auf 1,4 Pixel. Ergebnisse lassen sich als PNG und JSON exportieren. Unity-Player-Builds und Kameratests auf Geräten stehen noch aus.",
                "Ich habe das Paket entworfen und entwickelt: die C++-Bildverarbeitung, die C#-Integration in Unity, den Benchmark und die Dokumentation."),
            new ProjectCopy(
                "PaperToWorld",
                "ابزار Unity برای تبدیل نقاشی روی کاغذ به اسپرایت بازی.",
                "PaperToWorld یک پکیج Unity است که برگهٔ کاغذ سفید را در عکس یا تصویر زندهٔ دوربین پیدا می‌کند، پرسپکتیو آن را اصلاح می‌کند و نقاشی‌های روی آن را به‌صورت اسپرایت شفاف جدا می‌کند. پردازش تصویر با C++ و جایگزین C# انجام می‌شود. پروژهٔ دانشگاهی، در حال توسعه.",
                "PaperToWorld (نام مخزن: PaperToUnity) نقاشی‌های روی کاغذ واقعی را در صحنهٔ Unity قابل‌استفاده می‌کند. کاربر عکسی وارد می‌کند یا دوربین را رو به برگه می‌گیرد؛ پکیج صفحه را تشخیص می‌دهد، پرسپکتیو را اصلاح می‌کند، جوهر را از کاغذ جدا می‌کند و هر نقاشی را به‌صورت اسپرایت شفاف با رنگ‌های اصلی برمی‌گرداند. یک آشکارساز ویژهٔ عکس، رنگ کاغذ را در هر پیکسل تخمین می‌زند تا سایه و نور رنگی با نقاشی اشتباه گرفته نشوند. پردازش پیکسل‌ها با C++17 بدون وابستگی نوشته شده و معادل مدیریت‌شدهٔ C# هم دارد؛ پکیج به لایه‌های Core، Application، Processing و Unity تقسیم شده است. در یک آزمون مصنوعی، آشکارساز جدید صفحه را در صحنه‌هایی که نسخهٔ قبلی شکست می‌خورد پیدا کرد و خطای گوشهٔ صفحه را در عکس تمیز از ۹٫۲ به ۱٫۴ پیکسل رساند. خروجی به‌صورت PNG و JSON ذخیره می‌شود. ساخت نسخهٔ اجرایی Unity و آزمون دوربین روی دستگاه‌ها هنوز انجام نشده است.",
                "این پکیج را طراحی و توسعه دادم: خط پردازش تصویر با C++، یکپارچه‌سازی C# با Unity، آزمون سنجش و مستندات.")),
    };

    public static Project Lernbox(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) => new()
    {
        // Described by the owner (online; link to be added later). Unconfirmed features are left out on purpose.
        Type = ProjectType.Personal,
        Status = ProjectStatus.Completed,
        DisplayOrder = 6,
        CoverImageUrl = Cover("lernbox"),
        TechnologySkills = [skills["flutter"], skills["dart"], skills["dotnet"], skills["mongodb"]],
        Translations = Translate(languages,
            new ProjectCopy(
                "Lernbox",
                "Anki-style flashcard app with Flutter, .NET and MongoDB.",
                "Lernbox – German for \"learning box\" – is an Anki-style flashcard app. Learners turn what they want to remember into question-and-answer cards and review them to build lasting knowledge. It combines a Flutter app with a .NET backend that stores the data in MongoDB.",
                "Lernbox helps learners remember what they study by turning it into flashcards, following the approach made popular by Anki. Each card holds a question or term on one side and the answer on the other, and learners review their cards instead of rereading long notes. This active recall makes knowledge easier to retain, whether for languages, exams or any other subject. The application consists of three parts: a Flutter app that learners use, a .NET backend with the application logic, and a MongoDB database, a document store that suits the flexible content of flashcards."),
            new ProjectCopy(
                "Lernbox",
                "Karteikarten-App nach dem Vorbild von Anki mit Flutter, .NET und MongoDB.",
                "Lernbox ist eine Karteikarten-App nach dem Vorbild von Anki. Lernende verwandeln, was sie sich merken wollen, in Frage-Antwort-Karten und wiederholen sie, um dauerhaftes Wissen aufzubauen. Eine Flutter-App arbeitet mit einem .NET-Backend zusammen, das die Daten in MongoDB speichert.",
                "Lernbox hilft dabei, Gelerntes zu behalten, indem es in Karteikarten verwandelt wird – nach dem Prinzip, das Anki bekannt gemacht hat. Jede Karte trägt auf der einen Seite eine Frage oder einen Begriff und auf der anderen die Antwort; statt lange Notizen erneut zu lesen, wiederholen Lernende ihre Karten. Dieses aktive Abrufen macht Wissen leichter merkbar, ob für Sprachen, Prüfungen oder jedes andere Fach. Die Anwendung besteht aus drei Teilen: einer Flutter-App für die Lernenden, einem .NET-Backend mit der Anwendungslogik und einer MongoDB-Datenbank, einem Dokumentenspeicher, der gut zu flexiblen Karteninhalten passt."),
            new ProjectCopy(
                "Lernbox",
                "اپلیکیشن فلش‌کارت به سبک Anki با Flutter، ‎.NET و MongoDB.",
                "Lernbox (به آلمانی یعنی «جعبهٔ یادگیری») اپلیکیشن فلش‌کارت به سبک Anki است. کاربر آنچه را می‌خواهد به خاطر بسپارد به کارت‌های پرسش و پاسخ تبدیل می‌کند و با مرور آن‌ها دانشی ماندگار می‌سازد. این برنامه از یک اپ Flutter و بک‌اند ‎.NET تشکیل شده که داده‌ها را در MongoDB ذخیره می‌کند.",
                "Lernbox کمک می‌کند آنچه یاد می‌گیرید ماندگار شود، با تبدیل آن به فلش‌کارت؛ همان روشی که Anki آن را شناخته‌شده کرد. هر کارت در یک رو پرسش یا واژه و در روی دیگر پاسخ را دارد و کاربر به‌جای خواندن دوبارهٔ یادداشت‌های طولانی، کارت‌هایش را مرور می‌کند. این یادآوری فعال، به خاطر سپردن را آسان‌تر می‌کند؛ برای زبان، آزمون یا هر موضوع دیگر. برنامه سه بخش دارد: اپ Flutter برای کاربران، بک‌اند ‎.NET برای منطق برنامه و پایگاه‌دادهٔ MongoDB، یک پایگاه‌دادهٔ سندمحور که برای محتوای انعطاف‌پذیر کارت‌ها مناسب است.")),
    };

    public static Project AtomicPlanner(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) => new()
    {
        // Described by the owner (online; link to be added later). Unconfirmed features are left out on purpose.
        Type = ProjectType.Personal,
        Status = ProjectStatus.Completed,
        DisplayOrder = 7,
        CoverImageUrl = Cover("atomicplanner"),
        TechnologySkills = [skills["flutter"], skills["dart"]],
        Translations = Translate(languages,
            new ProjectCopy(
                "AtomicPlanner",
                "Personal planner and advanced to-do app built with Flutter.",
                "AtomicPlanner is a personal planner and advanced to-do app built with Flutter. It is designed for people who need more than a simple checklist and want their tasks and plans organised in one place.",
                "AtomicPlanner is a personal planning app for people who have outgrown a simple to-do list. A basic checklist quickly becomes hard to manage once tasks pile up and plans change. AtomicPlanner brings planning and task management together in one place, so it stays clear what needs to be done next. The app is built with Flutter, Google's UI toolkit for building applications from a single codebase, with a focus on a clear and well-structured user experience."),
            new ProjectCopy(
                "AtomicPlanner",
                "Persönliche Planer- und Profi-To-do-App mit Flutter.",
                "AtomicPlanner ist eine persönliche Planer- und Profi-To-do-App, entwickelt mit Flutter. Sie richtet sich an alle, denen eine einfache Checkliste nicht reicht und die Aufgaben und Pläne an einem Ort organisieren möchten.",
                "AtomicPlanner ist eine persönliche Planungs-App für alle, denen eine einfache To-do-Liste nicht mehr genügt. Eine schlichte Checkliste wird schnell unübersichtlich, wenn sich Aufgaben stapeln und Pläne ändern. AtomicPlanner bringt Planung und Aufgabenverwaltung an einem Ort zusammen, damit immer klar ist, was als Nächstes zu tun ist. Die App ist mit Flutter entwickelt, Googles UI-Toolkit für Anwendungen aus einer gemeinsamen Codebasis, mit Fokus auf eine klare und gut strukturierte Bedienung."),
            new ProjectCopy(
                "AtomicPlanner",
                "اپلیکیشن شخصی برنامه‌ریزی و فهرست کارهای حرفه‌ای با Flutter.",
                "AtomicPlanner اپلیکیشن شخصی برنامه‌ریزی و فهرست کارهای حرفه‌ای است که با Flutter ساخته شده است. برای کسانی طراحی شده که یک چک‌لیست ساده برایشان کافی نیست و می‌خواهند کارها و برنامه‌هایشان را یکجا سازمان دهند.",
                "AtomicPlanner اپلیکیشن شخصی برنامه‌ریزی برای کسانی است که دیگر یک فهرست کار ساده برایشان کافی نیست. وقتی کارها انباشته می‌شوند و برنامه‌ها تغییر می‌کنند، یک چک‌لیست ساده به‌سرعت نامنظم می‌شود. AtomicPlanner برنامه‌ریزی و مدیریت کارها را یکجا جمع می‌کند تا همیشه روشن باشد قدم بعدی چیست. این اپ با Flutter، ابزار گوگل برای ساخت برنامه از یک کد واحد، ساخته شده و تمرکزش بر تجربهٔ کاربری روشن و ساختاریافته است.")),
    };
}
