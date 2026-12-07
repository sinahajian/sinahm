using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Contacts;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Contacts.Commands;

/// <summary>Replaces all fields of a contact.</summary>
public sealed record UpdateContactCommand(int Id, SaveContactRequest Request) : ICommand;

internal sealed class UpdateContactCommandHandler(
    IContactRepository repository,
    IEntityWriter<Contact, SaveContactRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateContactCommand>
{
    public async Task HandleAsync(UpdateContactCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Contact), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
