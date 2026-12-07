using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Contacts;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Contacts.Queries;

public sealed record GetContactQuery : IQuery<IReadOnlyList<ContactDto>>;

internal sealed class GetContactQueryHandler(IContactRepository contacts)
    : IQueryHandler<GetContactQuery, IReadOnlyList<ContactDto>>
{
    public async Task<IReadOnlyList<ContactDto>> HandleAsync(GetContactQuery query, CancellationToken cancellationToken = default)
    {
        var result = await contacts.GetAllAsync(cancellationToken: cancellationToken);
        return result.Select(c => c.ToContactDto()).ToList();
    }
}
