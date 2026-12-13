using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Features.Certifications.Commands;
using SinaHM.Application.Features.Certifications.Queries;
using SinaHM.Application.Features.Contacts.Commands;
using SinaHM.Application.Features.Contacts.Queries;
using SinaHM.Application.Features.CustomSections.Commands;
using SinaHM.Application.Features.CustomSections.Queries;
using SinaHM.Application.Features.Educations.Commands;
using SinaHM.Application.Features.Educations.Queries;
using SinaHM.Application.Features.FavoriteBooks.Commands;
using SinaHM.Application.Features.FavoriteBooks.Queries;
using SinaHM.Application.Features.Languages.Commands;
using SinaHM.Application.Features.Languages.Queries;
using SinaHM.Application.Features.Profiles.Commands;
using SinaHM.Application.Features.Profiles.Queries;
using SinaHM.Application.Features.Projects.Commands;
using SinaHM.Application.Features.Projects.Queries;
using SinaHM.Application.Features.Researches.Commands;
using SinaHM.Application.Features.Researches.Queries;
using SinaHM.Application.Features.Skills.Commands;
using SinaHM.Application.Features.Skills.Queries;
using SinaHM.Application.Features.SupportedLanguages.Commands;
using SinaHM.Application.Features.SupportedLanguages.Queries;
using SinaHM.Application.Features.Users.Commands;
using SinaHM.Application.Features.Users.Queries;
using SinaHM.Application.Features.WorkExperiences.Commands;
using SinaHM.Application.Features.WorkExperiences.Queries;
using SinaHM.Contracts.Certifications;
using SinaHM.Contracts.Common;
using SinaHM.Contracts.Contacts;
using SinaHM.Contracts.CustomSections;
using SinaHM.Contracts.Educations;
using SinaHM.Contracts.FavoriteBooks;
using SinaHM.Contracts.Languages;
using SinaHM.Contracts.Profiles;
using SinaHM.Contracts.Projects;
using SinaHM.Contracts.Researches;
using SinaHM.Contracts.Skills;
using SinaHM.Contracts.SupportedLanguages;
using SinaHM.Contracts.Users;
using SinaHM.Contracts.WorkExperiences;

namespace SinaHM.Presentation.Api.Endpoints;

/// <summary>
/// Everything the owner edits, under /api/admin. Every endpoint here needs a valid JWT ("Authorization: Bearer ...").
/// The GETs return hidden items and every translation, in the shape of the save request plus the id:
/// a GET response sent back to PUT unchanged keeps everything as it is.
/// </summary>
internal static class AdminEndpoints
{
    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var admin = app.MapGroup("/api/admin").RequireAuthorization();

        admin.MapCrud<SaveProfileRequest, CreateProfileCommand, UpdateProfileCommand, DeleteProfileCommand>(
                "/profiles", "Admin: Profile", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<ProfileAdminDto, GetAdminProfilesQuery, GetAdminProfileByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveSkillRequest, CreateSkillCommand, UpdateSkillCommand, DeleteSkillCommand>(
                "/skills", "Admin: Skills", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<SkillAdminDto, GetAdminSkillsQuery, GetAdminSkillByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveProjectRequest, CreateProjectCommand, UpdateProjectCommand, DeleteProjectCommand>(
                "/projects", "Admin: Projects", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<ProjectAdminDto, GetAdminProjectsQuery, GetAdminProjectByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveEducationRequest, CreateEducationCommand, UpdateEducationCommand, DeleteEducationCommand>(
                "/educations", "Admin: Educations", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<EducationAdminDto, GetAdminEducationsQuery, GetAdminEducationByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveCertificationRequest, CreateCertificationCommand, UpdateCertificationCommand, DeleteCertificationCommand>(
                "/certifications", "Admin: Certifications", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<CertificationAdminDto, GetAdminCertificationsQuery, GetAdminCertificationByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveLanguageRequest, CreateLanguageCommand, UpdateLanguageCommand, DeleteLanguageCommand>(
                "/languages", "Admin: Languages", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<LanguageAdminDto, GetAdminLanguagesQuery, GetAdminLanguageByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveFavoriteBookRequest, CreateFavoriteBookCommand, UpdateFavoriteBookCommand, DeleteFavoriteBookCommand>(
                "/favorite-books", "Admin: FavoriteBooks", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<FavoriteBookAdminDto, GetAdminFavoriteBooksQuery, GetAdminFavoriteBookByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveResearchRequest, CreateResearchCommand, UpdateResearchCommand, DeleteResearchCommand>(
                "/researches", "Admin: Researches", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<ResearchAdminDto, GetAdminResearchesQuery, GetAdminResearchByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveWorkExperienceRequest, CreateWorkExperienceCommand, UpdateWorkExperienceCommand, DeleteWorkExperienceCommand>(
                "/work-experiences", "Admin: WorkExperiences", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<WorkExperienceAdminDto, GetAdminWorkExperiencesQuery, GetAdminWorkExperienceByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveContactRequest, CreateContactCommand, UpdateContactCommand, DeleteContactCommand>(
                "/contacts", "Admin: Contacts", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<ContactAdminDto, GetAdminContactsQuery, GetAdminContactByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveCustomSectionRequest, CreateCustomSectionCommand, UpdateCustomSectionCommand, DeleteCustomSectionCommand>(
                "/custom-sections", "Admin: CustomSections", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<CustomSectionAdminDto, GetAdminCustomSectionsQuery, GetAdminCustomSectionByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveCustomSectionItemRequest, CreateCustomSectionItemCommand, UpdateCustomSectionItemCommand, DeleteCustomSectionItemCommand>(
                "/custom-section-items", "Admin: CustomSectionItems", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<CustomSectionItemAdminDto, GetAdminCustomSectionItemsQuery, GetAdminCustomSectionItemByIdQuery>(new(), id => new(id));
        admin.MapCrud<SaveSupportedLanguageRequest, CreateSupportedLanguageCommand, UpdateSupportedLanguageCommand, DeleteSupportedLanguageCommand>(
                "/supported-languages", "Admin: SupportedLanguages", r => new(r), (id, r) => new(id, r), id => new(id))
            .MapReads<SupportedLanguageAdminDto, GetAdminSupportedLanguagesQuery, GetAdminSupportedLanguageByIdQuery>(new(), id => new(id));

        var users = admin.MapGroup("/users").WithTags("Admin: Users");
        users.MapGet("/", async (IQueryHandler<GetUsersQuery, IReadOnlyList<UserDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(new(), ct)));
        users.MapPost("/", async (CreateUserRequest request, ICommandHandler<CreateUserCommand, int> handler, CancellationToken ct)
            => Results.Created((string?)null, new CreatedResponse(await handler.HandleAsync(new(request), ct))));
        users.MapDelete("/{id:int}", async (int id, ICommandHandler<DeleteUserCommand> handler, CancellationToken ct) =>
        {
            await handler.HandleAsync(new(id), ct);
            return Results.NoContent();
        });
        users.MapPut("/me/password", async (ChangePasswordRequest request, ClaimsPrincipal user, ICommandHandler<ChangePasswordCommand> handler, CancellationToken ct) =>
        {
            if (!int.TryParse(user.FindFirstValue(JwtRegisteredClaimNames.Sub), out var userId))
                return Results.Unauthorized();

            await handler.HandleAsync(new(userId, request), ct);
            return Results.NoContent();
        });

        return app;
    }
}
