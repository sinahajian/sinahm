using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Repositories;

public class FavoriteBookRepository(SinaHMDbContext context) : TranslatableRepository<FavoriteBook, FavoriteBookTranslation>(context), IFavoriteBookRepository;
