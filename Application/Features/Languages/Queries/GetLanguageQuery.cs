using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.Languages;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.Languages.Queries;

/// <summary>Languages the profile owner speaks (not the site's UI languages).</summary>
public sealed record GetLanguageQuery : IQuery<IReadOnlyList<LanguageDto>>;

internal sealed class GetLanguageQueryHandler(ILanguageRepository languages)
    : IQueryHandler<GetLanguageQuery, IReadOnlyList<LanguageDto>>
{
    public async Task<IReadOnlyList<LanguageDto>> HandleAsync(GetLanguageQuery query, CancellationToken cancellationToken = default)
    {
        var result = await languages.GetAllAsync(cancellationToken: cancellationToken);
        return result.Select(l => l.ToLanguageDto()).ToList();
    }
}
