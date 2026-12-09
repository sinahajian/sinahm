using SinaHM.Domain.Entities;
using SinaHM.Domain.Translations;
using static SinaHM.Data.Seeding.ResumeTranslations;

namespace SinaHM.Data.Seeding;

/// <summary>Degrees and the language certificate.</summary>
internal static class ResumeEducation
{
    public static Education ComputerEngineeringDegree(IReadOnlyList<SupportedLanguage> languages) => new()
    {
        // Field of study as in ORCID and the manuscript affiliation; graduation February 2027 (owner).
        StartDate = 2023,
        EndDate = 2027,
        DisplayOrder = 0,
        Translations = Create(languages, code => new EducationTranslation
        {
            InstituteName = "Shiraz University",
            DegreeName = "Bachelor of Engineering (B.Eng.)",
            FieldOfStudy = Text(code, "Computer Engineering", "Technische Informatik", "مهندسی کامپیوتر"),
            Description = Text(code, "Shiraz, Iran.", "Shiraz, Iran.", "شیراز، ایران."),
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
