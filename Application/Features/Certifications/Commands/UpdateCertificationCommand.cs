using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Certifications;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Certifications.Commands;

/// <summary>Replaces all fields of a certification (translations not in the request are removed).</summary>
public sealed record UpdateCertificationCommand(int Id, SaveCertificationRequest Request) : ICommand;

internal sealed class UpdateCertificationCommandHandler(
    ICertificationRepository repository,
    IEntityWriter<Certification, SaveCertificationRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateCertificationCommand>
{
    public async Task HandleAsync(UpdateCertificationCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetWithAllTranslationsAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Certification), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
