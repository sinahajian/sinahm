using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Researches.Commands;

/// <summary>Deletes a research.</summary>
public sealed record DeleteResearchCommand(int Id) : ICommand;

internal sealed class DeleteResearchCommandHandler(IResearchRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteResearchCommand>
{
    public async Task HandleAsync(DeleteResearchCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Research), command.Id);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
