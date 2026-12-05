using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Data.Repositories;

public class ContactRepository : OrderRepository<Contact>, IContactRepository
{
    public ContactRepository(SinahmDbContext context) : base(context)
    {
    }
}
