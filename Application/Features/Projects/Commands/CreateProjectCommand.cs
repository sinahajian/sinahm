using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Projects;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Projects.Commands;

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
