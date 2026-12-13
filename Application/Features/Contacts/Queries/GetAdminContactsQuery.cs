using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Contacts;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Contacts.Queries;

/// <summary>Admin: every contact, hidden ones too.</summary>
public sealed record GetAdminContactsQuery : IQuery<IReadOnlyList<ContactAdminDto>>;

/// <summary>Admin: one contact, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminContactByIdQuery(int Id) : IQuery<ContactAdminDto>;

internal sealed class AdminContactQueryHandler(IContactRepository contacts)
    : IQueryHandler<GetAdminContactsQuery, IReadOnlyList<ContactAdminDto>>,
      IQueryHandler<GetAdminContactByIdQuery, ContactAdminDto>
{
    public async Task<IReadOnlyList<ContactAdminDto>> HandleAsync(GetAdminContactsQuery query, CancellationToken cancellationToken = default)
    {
        var result = await contacts.GetAllAsync(includeHidden: true, cancellationToken);
        return result.Select(c => c.ToAdminDto()).ToList();
    }

    public async Task<ContactAdminDto> HandleAsync(GetAdminContactByIdQuery query, CancellationToken cancellationToken = default)
    {
        var contact = await contacts.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Contact), query.Id);
        return contact.ToAdminDto();
    }
}
