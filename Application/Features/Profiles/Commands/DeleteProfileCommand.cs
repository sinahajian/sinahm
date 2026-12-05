using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Profiles.Commands;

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
