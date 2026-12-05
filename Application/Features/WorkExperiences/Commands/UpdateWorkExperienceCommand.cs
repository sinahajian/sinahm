using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.WorkExperiences;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.WorkExperiences.Commands;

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
