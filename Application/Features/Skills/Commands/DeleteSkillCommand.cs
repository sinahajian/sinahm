using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Skills.Commands;

/// <summary>Deletes a skill (fails if it has child skills; it is removed from projects and jobs).</summary>
public sealed record DeleteSkillCommand(int Id) : ICommand;

internal sealed class DeleteSkillCommandHandler(ISkillRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteSkillCommand>
{
    public async Task HandleAsync(DeleteSkillCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Skill), command.Id);

        if (await repository.HasChildrenAsync(entity.Id, cancellationToken))
            throw new ConflictException("This skill has child skills. Move or delete them first.");

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
