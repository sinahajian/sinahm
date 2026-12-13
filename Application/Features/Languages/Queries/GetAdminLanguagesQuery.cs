using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Languages;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Languages.Queries;

/// <summary>Admin: every spoken language, hidden ones too.</summary>
public sealed record GetAdminLanguagesQuery : IQuery<IReadOnlyList<LanguageAdminDto>>;

/// <summary>Admin: one spoken language, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminLanguageByIdQuery(int Id) : IQuery<LanguageAdminDto>;

internal sealed class AdminLanguageQueryHandler(ILanguageRepository languages)
    : IQueryHandler<GetAdminLanguagesQuery, IReadOnlyList<LanguageAdminDto>>,
      IQueryHandler<GetAdminLanguageByIdQuery, LanguageAdminDto>
{
    public async Task<IReadOnlyList<LanguageAdminDto>> HandleAsync(GetAdminLanguagesQuery query, CancellationToken cancellationToken = default)
    {
        var result = await languages.GetAllAsync(includeHidden: true, cancellationToken);
        return result.Select(l => l.ToAdminDto()).ToList();
    }

    public async Task<LanguageAdminDto> HandleAsync(GetAdminLanguageByIdQuery query, CancellationToken cancellationToken = default)
    {
        var language = await languages.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Language), query.Id);
        return language.ToAdminDto();
    }
}
