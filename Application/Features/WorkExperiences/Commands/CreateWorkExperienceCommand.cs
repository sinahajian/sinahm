using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.WorkExperiences;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.WorkExperiences.Commands;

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
