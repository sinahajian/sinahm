using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Projects;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Projects.Commands;

/// <summary>Creates a project. Returns the new id.</summary>
public sealed record CreateProjectCommand(SaveProjectRequest Request) : ICommand<int>;

internal sealed class CreateProjectCommandHandler(
    IProjectRepository repository,
    IEntityWriter<Project, SaveProjectRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateProjectCommand, int>
{
    public async Task<int> HandleAsync(CreateProjectCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new Project();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
