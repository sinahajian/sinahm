using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Educations.Commands;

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
