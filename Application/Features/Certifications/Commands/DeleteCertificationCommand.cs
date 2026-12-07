using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Certifications.Commands;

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
