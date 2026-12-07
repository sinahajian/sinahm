using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.WorkExperiences;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.WorkExperiences.Commands;

/// <summary>Creates a work experience. Returns the new id.</summary>
public sealed record CreateWorkExperienceCommand(SaveWorkExperienceRequest Request) : ICommand<int>;

internal sealed class CreateWorkExperienceCommandHandler(
    IWorkExperienceRepository repository,
    IEntityWriter<WorkExperience, SaveWorkExperienceRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateWorkExperienceCommand, int>
{
    public async Task<int> HandleAsync(CreateWorkExperienceCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new WorkExperience();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
