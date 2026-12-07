using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Data.Repositories;

public class LanguageRepository(SinaHMDbContext context) : SortableRepository<Language>(context), ILanguageRepository;
