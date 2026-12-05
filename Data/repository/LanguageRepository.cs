using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Data.Repositories;

public class LanguageRepository : OrderRepository<Language>, ILanguageRepository
{
    public LanguageRepository(SinahmDbContext context) : base(context)
    {
    }
}
