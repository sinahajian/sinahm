using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Contacts.Commands;

/// <summary>Deletes a contact.</summary>
public sealed record DeleteContactCommand(int Id) : ICommand;

internal sealed class DeleteContactCommandHandler(IContactRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteContactCommand>
{
    public async Task HandleAsync(DeleteContactCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Contact), command.Id);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
