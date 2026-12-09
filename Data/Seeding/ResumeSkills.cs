using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Translations;
using static SinaHM.Data.Seeding.ResumeTranslations;

namespace SinaHM.Data.Seeding;

internal static class ResumeSkills
{
    public static Dictionary<string, Skill> Create(IReadOnlyList<SupportedLanguage> languages)
    {
        var skills = new Dictionary<string, Skill>();

        AddCategory("backend", "Backend Development", "Backend-Entwicklung", "توسعه بک‌اند");
        AddCategory("frontend", "Frontend Development", "Frontend-Entwicklung", "توسعه فرانت‌اند");
        AddCategory("databases", "Databases", "Datenbanken", "پایگاه داده");
        AddCategory("architecture", "Software Architecture", "Softwarearchitektur", "معماری نرم‌افزار");
        AddCategory("devops", "DevOps", "DevOps", "دواپس");
        AddCategory("languages", "Additional programming languages", "Weitere Programmiersprachen", "زبان‌های برنامه‌نویسی دیگر");
        AddCategory("tools", "Development tools", "Entwicklungswerkzeuge", "ابزارهای توسعه");
        AddCategory("mobile", "Mobile development", "Mobile Entwicklung", "توسعه موبایل");
        AddCategory("games", "Game development", "Spieleentwicklung", "توسعه بازی");

        Add("csharp", "backend", "C#");
        Add("dotnet", "backend", ".NET");
        Add("aspnet-core", "backend", "ASP.NET Core");
        Add("mvc", "backend", "ASP.NET Core MVC");
        Add("web-api", "backend", "Web API");
        Add("winforms", "backend", "WinForms");
        Add("wcf", "backend", "WCF");
        Add("windows-services", "backend", "Windows Services");
        Add("entity-framework", "backend", "Entity Framework");
        Add("ef-core", "backend", "EF Core");
        Add("dapper", "backend", "Dapper");
        Add("rabbitmq", "backend", "RabbitMQ / AMQP");
        Add("automapper", "backend", "AutoMapper");
        Add("mediatr", "backend", "MediatR");
        Add("bootstrap", "frontend", "Bootstrap", SkillLevel.Beginner);
        Add("blazor", "frontend", "Blazor");
        Add("sql-server", "databases", "SQL Server");
        Add("postgresql", "databases", "PostgreSQL");
        Add("mongodb", "databases", "MongoDB");
        Add("redis", "databases", "Redis");
        Add("microservices", "architecture", "Microservices");
        Add("design-patterns", "architecture", "Design Patterns");
        Add("solid", "architecture", "SOLID");
        Add("ddd", "architecture", "Domain-Driven Design (DDD)");
        Add("clean-code", "architecture", "Clean Code");
        Add("onion-architecture", "architecture", "Onion Architecture");
        Add("docker", "devops", "Docker");
        Add("iis", "devops", "IIS");
        Add("git", "devops", "Git");
        Add("tfs", "devops", "TFS");
        Add("java", "languages", "Java", SkillLevel.Beginner);
        Add("kotlin", "languages", "Kotlin", SkillLevel.Beginner);
        Add("swift", "languages", "Swift", SkillLevel.Beginner);
        Add("python", "languages", "Python", SkillLevel.Beginner);
        Add("cpp", "languages", "C++");
        Add("visual-studio", "tools", "Visual Studio");
        Add("vscode", "tools", "Visual Studio Code");
        Add("swagger", "tools", "Swagger");
        Add("flutter", "mobile", "Flutter");
        Add("dart", "mobile", "Dart");
        Add("unity", "games", "Unity");
        return skills;

        void AddCategory(string key, string english, string german, string persian)
        {
            skills.Add(key, new Skill
            {
                DisplayOrder = skills.Count,
                Translations = ResumeTranslations.Create(languages, code => new SkillTranslation
                {
                    Name = Text(code, english, german, persian),
                }),
            });
        }

        void Add(string key, string parentKey, string name, SkillLevel? level = null)
        {
            var skill = new Skill
            {
                Parent = skills[parentKey],
                Level = level,
                DisplayOrder = skills.Count,
                Translations = ResumeTranslations.Create(languages, code => new SkillTranslation
                {
                    Name = name,
                    Description = level is null ? string.Empty : Text(code,
                        "Basic knowledge.",
                        "Grundkenntnisse.",
                        "دانش مقدماتی."),
                }),
            };
            skills[parentKey].Children.Add(skill);
            skills.Add(key, skill);
        }
    }
}
