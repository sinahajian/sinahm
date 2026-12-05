using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Data.Repositories;

public class CustomSectionItemRepository : TranslatableRepository<CustomSectionItem, CustomSectionItemTranslation>, ICustomSectionItemRepository
{
    public CustomSectionItemRepository(SinahmDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<CustomSectionItem>> GetBySectionIdAsync(int sectionId, string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode).Where(i => i.CustomSectionId == sectionId))
            .ToListAsync(cancellationToken);
}
