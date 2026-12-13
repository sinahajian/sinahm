using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Profiles;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Profiles.Queries;

/// <summary>Admin: every profile, hidden ones too, with all translations.</summary>
public sealed record GetAdminProfilesQuery : IQuery<IReadOnlyList<ProfileAdminDto>>;

/// <summary>Admin: one profile, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminProfileByIdQuery(int Id) : IQuery<ProfileAdminDto>;

internal sealed class AdminProfileQueryHandler(IProfileRepository profiles)
    : IQueryHandler<GetAdminProfilesQuery, IReadOnlyList<ProfileAdminDto>>,
      IQueryHandler<GetAdminProfileByIdQuery, ProfileAdminDto>
{
    public async Task<IReadOnlyList<ProfileAdminDto>> HandleAsync(GetAdminProfilesQuery query, CancellationToken cancellationToken = default)
    {
        var result = await profiles.GetAllWithAllTranslationsAsync(cancellationToken);
        return result.Select(p => p.ToAdminDto()).ToList();
    }

    public async Task<ProfileAdminDto> HandleAsync(GetAdminProfileByIdQuery query, CancellationToken cancellationToken = default)
    {
        var profile = await profiles.GetWithAllTranslationsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Profile), query.Id);
        return profile.ToAdminDto();
    }
}
