using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Contacts;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Contacts.Commands;

/// <summary>Creates a contact. Returns the new id.</summary>
public sealed record CreateContactCommand(SaveContactRequest Request) : ICommand<int>;

internal sealed class CreateContactCommandHandler(
    IContactRepository repository,
    IEntityWriter<Contact, SaveContactRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateContactCommand, int>
{
    public async Task<int> HandleAsync(CreateContactCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new Contact();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
