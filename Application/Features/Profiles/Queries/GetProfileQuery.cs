using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Profiles;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Profiles.Queries;

/// <summary>The full profile. Null if no profile exists.</summary>
public sealed record GetProfileQuery(string LangCode) : IQuery<ProfileDto?>;

internal sealed class GetProfileQueryHandler(IProfileRepository profiles)
    : IQueryHandler<GetProfileQuery, ProfileDto?>
{
    public async Task<ProfileDto?> HandleAsync(GetProfileQuery query, CancellationToken cancellationToken = default)
    {
        var profile = await profiles.GetMainAsync(query.LangCode, cancellationToken);
        return profile?.ToProfileDto(query.LangCode);
    }
}
