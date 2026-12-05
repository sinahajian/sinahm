using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.WorkExperiences.Commands;

/// <summary>Deletes a work experience.</summary>
public sealed record DeleteWorkExperienceCommand(int Id) : ICommand;

internal sealed class DeleteWorkExperienceCommandHandler(IWorkExperienceRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteWorkExperienceCommand>
{
    public async Task HandleAsync(DeleteWorkExperienceCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(WorkExperience), command.Id);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
