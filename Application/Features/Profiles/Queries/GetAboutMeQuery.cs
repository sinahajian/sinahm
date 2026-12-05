using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.Profiles;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.Profiles.Queries;

/// <summary>The "About me" section. Null if no profile exists.</summary>
public sealed record GetAboutMeQuery(string LangCode) : IQuery<AboutMeDto?>;

internal sealed class GetAboutMeQueryHandler(IProfileRepository profiles)
    : IQueryHandler<GetAboutMeQuery, AboutMeDto?>
{
    public async Task<AboutMeDto?> HandleAsync(GetAboutMeQuery query, CancellationToken cancellationToken = default)
    {
        var profile = await profiles.GetMainAsync(query.LangCode, cancellationToken);
        return profile?.ToAboutMeDto(query.LangCode);
    }
}
