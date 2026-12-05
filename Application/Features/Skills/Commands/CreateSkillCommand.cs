using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Skills;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Skills.Commands;

/// <summary>Creates a skill. Returns the new id.</summary>
public sealed record CreateSkillCommand(SaveSkillRequest Request) : ICommand<int>;

internal sealed class CreateSkillCommandHandler(
    ISkillRepository repository,
    IEntityWriter<Skill, SaveSkillRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateSkillCommand, int>
{
    public async Task<int> HandleAsync(CreateSkillCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new Skill();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
