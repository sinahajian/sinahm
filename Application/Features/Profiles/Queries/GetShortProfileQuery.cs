using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.Profiles;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.Profiles.Queries;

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
