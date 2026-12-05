using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.Enums;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Data.Repositories;

public class ResearchRepository : TranslatableRepository<Research, ResearchTranslation>, IResearchRepository
{
    public ResearchRepository(SinahmDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Research>> GetByStatusAsync(ResearchStatus status, string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode).Where(r => r.Status == status))
            .ToListAsync(cancellationToken);
}
