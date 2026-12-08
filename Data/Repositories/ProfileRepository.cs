using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Repositories;

public class ProfileRepository(SinaHMDbContext context)
    : TranslatableRepository<Profile, ProfileTranslation>(context), IProfileRepository
{
    public async Task<Profile?> GetMainAsync(string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode)).FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> AnyAsync(CancellationToken cancellationToken = default)
        => await DbSet.AnyAsync(cancellationToken);
}
