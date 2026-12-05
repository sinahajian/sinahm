using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Data.Repositories;

public class EducationRepository : TranslatableRepository<Education, EducationTranslation>, IEducationRepository
{
    public EducationRepository(SinahmDbContext context) : base(context)
    {
    }
}
