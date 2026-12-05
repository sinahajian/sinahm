using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Skills;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Skills.Commands;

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
