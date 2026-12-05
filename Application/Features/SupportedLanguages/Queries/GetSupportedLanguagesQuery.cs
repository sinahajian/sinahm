using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.SupportedLanguages;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.SupportedLanguages.Queries;

/// <summary>Enabled site languages, for the language switcher.</summary>
public sealed record GetSupportedLanguagesQuery : IQuery<IReadOnlyList<SupportedLanguageDto>>;

internal sealed class GetSupportedLanguagesQueryHandler(ISupportedLanguageRepository languages)
    : IQueryHandler<GetSupportedLanguagesQuery, IReadOnlyList<SupportedLanguageDto>>
{
    public async Task<IReadOnlyList<SupportedLanguageDto>> HandleAsync(GetSupportedLanguagesQuery query, CancellationToken cancellationToken = default)
    {
        var result = await languages.GetEnabledAsync(cancellationToken);
        return result.Select(l => l.ToSupportedLanguageDto()).ToList();
    }
}
