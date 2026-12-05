using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.Profiles;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.Profiles.Queries;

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
