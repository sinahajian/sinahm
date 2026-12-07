using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Data.Repositories;

public class ContactRepository(SinaHMDbContext context) : SortableRepository<Contact>(context), IContactRepository;
