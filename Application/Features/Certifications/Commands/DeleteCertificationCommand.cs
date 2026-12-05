using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Certifications.Commands;

/// <summary>Deletes a certification.</summary>
public sealed record DeleteCertificationCommand(int Id) : ICommand;

internal sealed class DeleteCertificationCommandHandler(ICertificationRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteCertificationCommand>
{
    public async Task HandleAsync(DeleteCertificationCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Certification), command.Id);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
