using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.WorkExperiences;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.WorkExperiences.Commands;

/// <summary>Replaces all fields of a work experience (translations not in the request are removed).</summary>
public sealed record UpdateWorkExperienceCommand(int Id, SaveWorkExperienceRequest Request) : ICommand;

internal sealed class UpdateWorkExperienceCommandHandler(
    IWorkExperienceRepository repository,
    IEntityWriter<WorkExperience, SaveWorkExperienceRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateWorkExperienceCommand>
{
    public async Task HandleAsync(UpdateWorkExperienceCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetWithAllTranslationsAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(WorkExperience), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
