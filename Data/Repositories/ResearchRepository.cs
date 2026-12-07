using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Repositories;

public class ResearchRepository(SinaHMDbContext context) : TranslatableRepository<Research, ResearchTranslation>(context), IResearchRepository;
