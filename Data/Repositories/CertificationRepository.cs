using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Repositories;

public class CertificationRepository(SinaHMDbContext context)
    : TranslatableRepository<Certification, CertificationTranslation>(context), ICertificationRepository
{
    public async Task<IReadOnlyList<Certification>> GetValidAsync(DateOnly today, string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode).Where(c => c.ExpirationDate == null || c.ExpirationDate >= today))
            .ToListAsync(cancellationToken);
}
