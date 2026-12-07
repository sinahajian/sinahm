using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Repositories;

public class EducationRepository(SinaHMDbContext context) : TranslatableRepository<Education, EducationTranslation>(context), IEducationRepository;
