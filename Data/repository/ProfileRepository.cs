using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Data.Repositories;

public class ProfileRepository : TranslatableRepository<Profile, ProfileTranslation>, IProfileRepository
{
    public ProfileRepository(SinahmDbContext context) : base(context)
    {
    }

    public async Task<Profile?> GetMainAsync(string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode)).FirstOrDefaultAsync(cancellationToken);
}
