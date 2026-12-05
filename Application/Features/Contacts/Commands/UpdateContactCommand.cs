using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Contacts;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Contacts.Commands;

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
