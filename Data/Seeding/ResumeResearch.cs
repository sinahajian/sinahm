using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Translations;
using static SinaHM.Data.Seeding.ResumeTranslations;

namespace SinaHM.Data.Seeding;

/// <summary>Research. ContinualETC is a single research record and is not duplicated as a project.</summary>
internal static class ResumeResearch
{
    public static Research ContinualEtc(IReadOnlyList<SupportedLanguage> languages) => new()
    {
        // Unpublished: early IEEE-format draft, no results yet. The co-author is not named publicly.
        Status = ResearchStatus.InProgress,
        GitHubUrl = "https://github.com/sinahajian/continual-etc-dataset-analysis",
        Translations = Create(languages, code => new ResearchTranslation
        {
            Title = Text(code,
                "ContinualETC: Continual Learning for Encrypted Traffic Classification",
                "ContinualETC: Kontinuierliches Lernen zur Klassifikation verschlüsselten Netzwerkverkehrs",
                "ContinualETC: یادگیری مستمر برای طبقه‌بندی ترافیک رمزگذاری‌شده شبکه"),
            Abstract = Text(code,
                "Encrypted traffic hides packet contents, so classifiers must rely on flow statistics, and new kinds of traffic keep appearing. ContinualETC studies continual learning for this problem: adding new traffic classes to a model without forgetting earlier ones. The working title of the manuscript, \"SHAP-Guided Replay for Continual Encrypted Traffic Classification\", names the planned approach. So far, the work uses the public BCCC-DarkNet-2025 dataset (7,921 labelled flows in five classes: ZeroNet, I2P, VPN, Tor and Freenet). An analysis in Python and pandas documented the strong class imbalance and checked the handshake fields: 53.55% of flows are marked as incomplete handshakes in both fields, and all remaining values are valid numbers. The IEEE-format manuscript is an early draft; no method results have been produced or published yet.",
                "Verschlüsselter Datenverkehr verbirgt die Paketinhalte, daher müssen Klassifikatoren mit Flussstatistiken arbeiten – und es entstehen laufend neue Verkehrsarten. ContinualETC untersucht kontinuierliches Lernen für dieses Problem: neue Verkehrsklassen in ein Modell aufnehmen, ohne frühere zu vergessen. Der Arbeitstitel des Manuskripts, „SHAP-Guided Replay for Continual Encrypted Traffic Classification“, benennt den geplanten Ansatz. Bisher nutzt die Arbeit den öffentlichen Datensatz BCCC-DarkNet-2025 (7.921 gelabelte Flüsse in fünf Klassen: ZeroNet, I2P, VPN, Tor und Freenet). Eine Analyse mit Python und pandas dokumentierte das starke Klassenungleichgewicht und prüfte die Handshake-Felder: 53,55 % der Flüsse sind in beiden Feldern als unvollständiger Handshake markiert, alle übrigen Werte sind gültige Zahlen. Das Manuskript im IEEE-Format ist ein früher Entwurf; Ergebnisse der Methode liegen noch nicht vor und wurden nicht veröffentlicht.",
                "ترافیک رمزگذاری‌شده محتوای بسته‌ها را پنهان می‌کند؛ بنابراین مدل‌های طبقه‌بندی باید به آمار جریان‌ها تکیه کنند و انواع تازهٔ ترافیک هم پیوسته پدید می‌آیند. ContinualETC یادگیری مستمر را برای این مسئله بررسی می‌کند: افزودن کلاس‌های جدید ترافیک به مدل بدون فراموش‌کردن کلاس‌های قبلی. عنوان کاری مقاله، «SHAP-Guided Replay for Continual Encrypted Traffic Classification»، رویکرد برنامه‌ریزی‌شده را نام می‌برد. تاکنون از مجموعه‌دادهٔ عمومی BCCC-DarkNet-2025 استفاده شده است (۷٬۹۲۱ جریان برچسب‌دار در پنج کلاس: ZeroNet، I2P، VPN، Tor و Freenet). تحلیلی با Python و pandas عدم توازن شدید کلاس‌ها را مستند کرد و فیلدهای دست‌دهی را بررسی کرد: ۵۳٫۵۵٪ جریان‌ها در هر دو فیلد با نشان «دست‌دهی ناقص» مشخص شده‌اند و همهٔ مقادیر دیگر عدد معتبرند. مقاله در قالب IEEE پیش‌نویسی اولیه است و هنوز نتیجه‌ای از روش تولید یا منتشر نشده است."),
            Keywords = code switch
            {
                "de" => ["Kontinuierliches Lernen", "Verschlüsselter Netzwerkverkehr", "Klassifikation", "Datenqualität"],
                "fa" => ["یادگیری مستمر", "ترافیک رمزگذاری‌شده شبکه", "طبقه‌بندی", "کیفیت داده"],
                _ => ["Continual learning", "Encrypted network traffic", "Classification", "Data quality"],
            },
        }),
    };
}
