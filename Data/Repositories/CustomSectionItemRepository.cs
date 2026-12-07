using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Repositories;

public class CustomSectionItemRepository(SinaHMDbContext context) : TranslatableRepository<CustomSectionItem, CustomSectionItemTranslation>(context), ICustomSectionItemRepository;
