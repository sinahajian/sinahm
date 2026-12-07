using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.CustomSections.Commands;

/// <summary>Deletes a custom section together with its items.</summary>
public sealed record DeleteCustomSectionCommand(int Id) : ICommand;

internal sealed class DeleteCustomSectionCommandHandler(ICustomSectionRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteCustomSectionCommand>
{
    public async Task HandleAsync(DeleteCustomSectionCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(CustomSection), command.Id);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
