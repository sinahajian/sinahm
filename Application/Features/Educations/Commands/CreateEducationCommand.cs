using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Educations;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Educations.Commands;

/// <summary>Creates a education entry. Returns the new id.</summary>
public sealed record CreateEducationCommand(SaveEducationRequest Request) : ICommand<int>;

internal sealed class CreateEducationCommandHandler(
    IEducationRepository repository,
    IEntityWriter<Education, SaveEducationRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateEducationCommand, int>
{
    public async Task<int> HandleAsync(CreateEducationCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new Education();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
