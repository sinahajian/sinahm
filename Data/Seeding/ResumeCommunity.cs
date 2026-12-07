using SinaHM.Domain.Entities;
using SinaHM.Domain.Translations;
using static SinaHM.Data.Seeding.ResumeTranslations;

namespace SinaHM.Data.Seeding;

internal static class ResumeCommunity
{
    public static CustomSection Volunteering(IReadOnlyList<SupportedLanguage> languages) => new()
    {
        Slug = "community",
        ShowInDock = true,
        DisplayOrder = 0,
        Translations = Create(languages, code => new CustomSectionTranslation
        {
            Name = Text(code, "Community & volunteering", "Soziales Engagement", "فعالیت‌های اجتماعی و داوطلبانه"),
            ShortDescription = Text(code, "Supporting children through education, care and software.", "Unterstützung von Kindern durch Bildung, Betreuung und Software.", "حمایت از کودکان از طریق آموزش، مراقبت و نرم‌افزار."),
            Description = Text(code, "Volunteer work with the Aliasghar charity in Iran, 2015–2023, alongside voluntary teaching and software contributions described in the resume.", "Ehrenamtliche Mitarbeit bei der Wohltätigkeitsorganisation Aliasghar im Iran, 2015–2023, sowie die im Lebenslauf beschriebenen ehrenamtlichen Lehr- und Softwaretätigkeiten.", "همکاری داوطلبانه با خیریه علی‌اصغر در ایران از ۲۰۱۵ تا ۲۰۲۳، همراه با فعالیت‌های آموزشی و نرم‌افزاری داوطلبانه ذکرشده در رزومه."),
        }),
        Items =
        [
            new()
            {
                DisplayOrder = 0,
                Translations = Create(languages, code => new CustomSectionItemTranslation
                {
                    Title = Text(code, "Care and educational support", "Betreuung und Bildungsbegleitung", "مراقبت و حمایت آموزشی"),
                    Description = Text(code, "Supported children aged 2–14 in everyday life and learning. Took on responsibilities according to the charity's needs, with varying involvement reaching up to 20 hours per week in some periods.", "Betreuung und Alltagsbegleitung von Kindern im Alter von 2 bis 14 Jahren sowie Unterstützung beim Lernen. Übernahme von Aufgaben nach Bedarf; zeitlich wechselnder Einsatz, in einzelnen Phasen bis zu 20 Stunden pro Woche.", "همراهی و حمایت از کودکان ۲ تا ۱۴ سال در زندگی روزمره و یادگیری. انجام مسئولیت‌ها متناسب با نیاز خیریه، با زمان همکاری متغیر و در برخی دوره‌ها تا ۲۰ ساعت در هفته."),
                }),
            },
            new()
            {
                DisplayOrder = 1,
                Translations = Create(languages, code => new CustomSectionItemTranslation
                {
                    Title = Text(code, "Software and teaching contributions", "Software und Lehrtätigkeit", "همکاری نرم‌افزاری و آموزشی"),
                    Description = Text(code, "Contributed to the design and development of a website and mobile application for a charity supporting orphaned and abused children. Also volunteered as a teacher to support children's learning.", "Ehrenamtliche Mitarbeit bei der Konzeption und Entwicklung einer Website und mobilen Anwendung für eine Wohltätigkeitsorganisation zur Unterstützung von Waisen und misshandelten Kindern. Außerdem ehrenamtliche Lehrtätigkeit zur pädagogischen Förderung.", "همکاری داوطلبانه در طراحی و توسعه وب‌سایت و برنامه موبایل برای خیریه‌ای در حمایت از کودکان بی‌سرپرست و آسیب‌دیده. همچنین فعالیت داوطلبانه آموزشی برای حمایت از یادگیری کودکان."),
                }),
            },
        ],
    };

    public static CustomSection AdditionalExperience(IReadOnlyList<SupportedLanguage> languages) => new()
    {
        // A separate section keeps the software-experience metric specific to engineering roles.
        Slug = "additional-experience",
        DisplayOrder = 1,
        Translations = Create(languages, code => new CustomSectionTranslation
        {
            Name = Text(code, "Additional professional experience", "Sonstige Berufserfahrung", "سایر تجربه‌های حرفه‌ای"),
            ShortDescription = Text(code, "Customer service, teamwork and everyday operations.", "Kundenservice, Teamarbeit und tägliche Betriebsabläufe.", "خدمات مشتریان، کار تیمی و عملیات روزانه."),
        }),
        Items =
        [
            new()
            {
                Translations = Create(languages, code => new CustomSectionItemTranslation
                {
                    Title = "Starbucks",
                    Description = Text(code,
                        "Cologne, Germany. January 2025 – present, as stated in the supplied resume. Customer service in a busy international environment, teamwork, time management and reliable handling of daily operations.",
                        "Köln, Deutschland. Januar 2025 – heute, laut bereitgestelltem Lebenslauf. Kundenservice in einem dynamischen, internationalen Umfeld mit hohem Kundenaufkommen; Teamarbeit, Zeitmanagement und zuverlässige Abwicklung täglicher Betriebsabläufe.",
                        "کلن، آلمان. ژانویه ۲۰۲۵ تا اکنون، مطابق رزومه ارائه‌شده. خدمات مشتریان در محیط بین‌المللی پرتردد، کار تیمی، مدیریت زمان و انجام قابل‌اعتماد عملیات روزانه."),
                }),
            },
        ],
    };
}
