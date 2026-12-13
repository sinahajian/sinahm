using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.SupportedLanguages;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.SupportedLanguages.Queries;

/// <summary>Admin: every site language, disabled and hidden ones too.</summary>
public sealed record GetAdminSupportedLanguagesQuery : IQuery<IReadOnlyList<SupportedLanguageAdminDto>>;

/// <summary>Admin: one site language, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminSupportedLanguageByIdQuery(int Id) : IQuery<SupportedLanguageAdminDto>;

internal sealed class AdminSupportedLanguageQueryHandler(ISupportedLanguageRepository supportedLanguages)
    : IQueryHandler<GetAdminSupportedLanguagesQuery, IReadOnlyList<SupportedLanguageAdminDto>>,
      IQueryHandler<GetAdminSupportedLanguageByIdQuery, SupportedLanguageAdminDto>
{
    public async Task<IReadOnlyList<SupportedLanguageAdminDto>> HandleAsync(GetAdminSupportedLanguagesQuery query, CancellationToken cancellationToken = default)
    {
        var result = await supportedLanguages.GetAllAsync(includeHidden: true, cancellationToken);
        return result.Select(l => l.ToAdminDto()).ToList();
    }

    public async Task<SupportedLanguageAdminDto> HandleAsync(GetAdminSupportedLanguageByIdQuery query, CancellationToken cancellationToken = default)
    {
        var supportedLanguage = await supportedLanguages.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SupportedLanguage), query.Id);
        return supportedLanguage.ToAdminDto();
    }
}
