using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.CustomSections.Commands;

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
