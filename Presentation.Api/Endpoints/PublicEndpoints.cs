using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Features.Certifications.Queries;
using SinaHM.Application.Features.Contacts.Queries;
using SinaHM.Application.Features.CustomSections.Queries;
using SinaHM.Application.Features.Educations.Queries;
using SinaHM.Application.Features.Languages.Queries;
using SinaHM.Application.Features.Profiles.Queries;
using SinaHM.Application.Features.Projects.Queries;
using SinaHM.Application.Features.Researches.Queries;
using SinaHM.Application.Features.Skills.Queries;
using SinaHM.Application.Features.SupportedLanguages.Queries;
using SinaHM.Application.Features.WorkExperiences.Queries;
using SinaHM.Contracts.Certifications;
using SinaHM.Contracts.Contacts;
using SinaHM.Contracts.CustomSections;
using SinaHM.Contracts.Educations;
using SinaHM.Contracts.Languages;
using SinaHM.Contracts.Profiles;
using SinaHM.Contracts.Projects;
using SinaHM.Contracts.Researches;
using SinaHM.Contracts.FavoriteBooks;
using SinaHM.Application.Features.FavoriteBooks.Queries;
using SinaHM.Contracts.Skills;
using SinaHM.Contracts.SupportedLanguages;
using SinaHM.Contracts.WorkExperiences;

namespace SinaHM.Presentation.Api.Endpoints;

/// <summary>
/// All queries: public, no login needed.
/// "?lang=fa" picks the language; without it (or for a missing translation) the default language is used.
/// </summary>
internal static class PublicEndpoints
{
    public static IEndpointRouteBuilder MapPublicEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api").AllowAnonymous();

        var profile = api.MapGroup("/profile").WithTags("Profile");
        profile.MapGet("/", async (string? lang, IQueryHandler<GetProfileQuery, ProfileDto?> handler, CancellationToken ct)
            => OkOrNotFound(await handler.HandleAsync(new(Lang(lang)), ct)));
        profile.MapGet("/short", async (string? lang, IQueryHandler<GetShortProfileQuery, ShortProfileDto?> handler, CancellationToken ct)
            => OkOrNotFound(await handler.HandleAsync(new(Lang(lang)), ct)));
        profile.MapGet("/about-me", async (string? lang, IQueryHandler<GetAboutMeQuery, AboutMeDto?> handler, CancellationToken ct)
            => OkOrNotFound(await handler.HandleAsync(new(Lang(lang)), ct)));

        api.MapGet("/skills", async (string? lang, IQueryHandler<GetSkillsQuery, IReadOnlyList<SkillDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(Lang(lang)), ct))).WithTags("Skills");

        var projects = api.MapGroup("/projects").WithTags("Projects");
        projects.MapGet("/", async (string? lang, bool? featuredOnly, IQueryHandler<GetProjectNamesQuery, IReadOnlyList<ProjectNameDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(Lang(lang), featuredOnly ?? false), ct)));
        projects.MapGet("/{id:int}", async (int id, string? lang, IQueryHandler<GetProjectDetailsQuery, ProjectDetailsDto?> handler, CancellationToken ct)
            => OkOrNotFound(await handler.HandleAsync(new(id, Lang(lang)), ct)));

        api.MapGet("/educations", async (string? lang, IQueryHandler<GetEducationQuery, IReadOnlyList<EducationDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(Lang(lang)), ct))).WithTags("Educations");

        api.MapGet("/certifications", async (string? lang, bool? validOnly, IQueryHandler<GetCertificationQuery, IReadOnlyList<CertificationDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(Lang(lang), validOnly ?? false), ct))).WithTags("Certifications");

        api.MapGet("/languages", async (IQueryHandler<GetLanguageQuery, IReadOnlyList<LanguageDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(), ct))).WithTags("Languages");

        api.MapGet("/favorite-books", async (string? lang, IQueryHandler<GetFavoriteBookQuery, IReadOnlyList<FavoriteBookDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(Lang(lang)), ct))).WithTags("FavoriteBooks");

        api.MapGet("/researches", async (string? lang, IQueryHandler<GetResearchQuery, IReadOnlyList<ResearchDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(Lang(lang)), ct))).WithTags("Researches");

        api.MapGet("/work-experiences", async (string? lang, IQueryHandler<GetWorkExperienceQuery, IReadOnlyList<WorkExperienceDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(Lang(lang)), ct))).WithTags("WorkExperiences");

        api.MapGet("/contacts", async (IQueryHandler<GetContactQuery, IReadOnlyList<ContactDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(), ct))).WithTags("Contacts");

        var sections = api.MapGroup("/custom-sections").WithTags("CustomSections");
        sections.MapGet("/", async (string? lang, bool? dockOnly, IQueryHandler<GetCustomSectionQuery, IReadOnlyList<CustomSectionDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(Lang(lang), dockOnly ?? false), ct)));
        sections.MapGet("/{slug}", async (string slug, string? lang, IQueryHandler<GetCustomSectionDetailsQuery, CustomSectionDetailsDto?> handler, CancellationToken ct)
            => OkOrNotFound(await handler.HandleAsync(new(slug, Lang(lang)), ct)));

        api.MapGet("/supported-languages", async (IQueryHandler<GetSupportedLanguagesQuery, IReadOnlyList<SupportedLanguageDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(), ct))).WithTags("SupportedLanguages");

        return app;
    }

    // An empty code matches no language, so the default language's translation is used.
    private static string Lang(string? lang) => lang ?? string.Empty;

    private static IResult OkOrNotFound<T>(T? value) where T : class
        => value is null ? Results.NotFound() : Results.Ok(value);
}
