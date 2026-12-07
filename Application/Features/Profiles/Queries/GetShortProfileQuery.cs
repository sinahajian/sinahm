using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Profiles;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Profiles.Queries;

/// <summary>Name, title, photo – for the header / hero. Null if no profile exists.</summary>
public sealed record GetShortProfileQuery(string LangCode) : IQuery<ShortProfileDto?>;

internal sealed class GetShortProfileQueryHandler(IProfileRepository profiles)
    : IQueryHandler<GetShortProfileQuery, ShortProfileDto?>
{
    public async Task<ShortProfileDto?> HandleAsync(GetShortProfileQuery query, CancellationToken cancellationToken = default)
    {
        var profile = await profiles.GetMainAsync(query.LangCode, cancellationToken);
        return profile?.ToShortProfileDto(query.LangCode);
    }
}
