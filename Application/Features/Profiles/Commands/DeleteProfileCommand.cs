using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Profiles.Commands;

/// <summary>Deletes a profile.</summary>
public sealed record DeleteProfileCommand(int Id) : ICommand;

internal sealed class DeleteProfileCommandHandler(IProfileRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteProfileCommand>
{
    public async Task HandleAsync(DeleteProfileCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Profile), command.Id);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
