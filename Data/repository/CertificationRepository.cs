using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Data.Repositories;

public class CertificationRepository : TranslatableRepository<Certification, CertificationTranslation>, ICertificationRepository
{
    public CertificationRepository(SinahmDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Certification>> GetValidAsync(string langCode, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await Ordered(LocalizedQuery(langCode).Where(c => c.ExpirationDate == null || c.ExpirationDate >= today))
            .ToListAsync(cancellationToken);
    }
}
