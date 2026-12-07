using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Skills;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Skills.Commands;

/// <summary>Replaces all fields of a skill (translations not in the request are removed).</summary>
public sealed record UpdateSkillCommand(int Id, SaveSkillRequest Request) : ICommand;

internal sealed class UpdateSkillCommandHandler(
    ISkillRepository repository,
    IEntityWriter<Skill, SaveSkillRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateSkillCommand>
{
    public async Task HandleAsync(UpdateSkillCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetWithAllTranslationsAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Skill), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
