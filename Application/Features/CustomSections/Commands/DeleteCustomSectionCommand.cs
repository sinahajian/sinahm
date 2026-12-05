using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.CustomSections.Commands;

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
