using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Certifications;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Certifications.Commands;

/// <summary>Creates a certification. Returns the new id.</summary>
public sealed record CreateCertificationCommand(SaveCertificationRequest Request) : ICommand<int>;

internal sealed class CreateCertificationCommandHandler(
    ICertificationRepository repository,
    IEntityWriter<Certification, SaveCertificationRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateCertificationCommand, int>
{
    public async Task<int> HandleAsync(CreateCertificationCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new Certification();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
