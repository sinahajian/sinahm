using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Researches;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Researches.Queries;

/// <summary>Admin: every research entry, hidden ones too, with all translations.</summary>
public sealed record GetAdminResearchesQuery : IQuery<IReadOnlyList<ResearchAdminDto>>;

/// <summary>Admin: one research entry, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminResearchByIdQuery(int Id) : IQuery<ResearchAdminDto>;

internal sealed class AdminResearchQueryHandler(IResearchRepository researches)
    : IQueryHandler<GetAdminResearchesQuery, IReadOnlyList<ResearchAdminDto>>,
      IQueryHandler<GetAdminResearchByIdQuery, ResearchAdminDto>
{
    public async Task<IReadOnlyList<ResearchAdminDto>> HandleAsync(GetAdminResearchesQuery query, CancellationToken cancellationToken = default)
    {
        var result = await researches.GetAllWithAllTranslationsAsync(cancellationToken);
        return result.Select(r => r.ToAdminDto()).ToList();
    }

    public async Task<ResearchAdminDto> HandleAsync(GetAdminResearchByIdQuery query, CancellationToken cancellationToken = default)
    {
        var research = await researches.GetWithAllTranslationsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Research), query.Id);
        return research.ToAdminDto();
    }
}
