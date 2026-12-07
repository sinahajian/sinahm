using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Educations.Commands;

/// <summary>Deletes a education entry.</summary>
public sealed record DeleteEducationCommand(int Id) : ICommand;

internal sealed class DeleteEducationCommandHandler(IEducationRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteEducationCommand>
{
    public async Task HandleAsync(DeleteEducationCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Education), command.Id);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
