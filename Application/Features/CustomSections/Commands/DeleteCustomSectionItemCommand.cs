using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.CustomSections.Commands;

/// <summary>Deletes a custom section item.</summary>
public sealed record DeleteCustomSectionItemCommand(int Id) : ICommand;

internal sealed class DeleteCustomSectionItemCommandHandler(ICustomSectionItemRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteCustomSectionItemCommand>
{
    public async Task HandleAsync(DeleteCustomSectionItemCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(CustomSectionItem), command.Id);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
