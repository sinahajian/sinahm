using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Researches;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Researches.Commands;

/// <summary>Creates a research. Returns the new id.</summary>
public sealed record CreateResearchCommand(SaveResearchRequest Request) : ICommand<int>;

internal sealed class CreateResearchCommandHandler(
    IResearchRepository repository,
    IEntityWriter<Research, SaveResearchRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateResearchCommand, int>
{
    public async Task<int> HandleAsync(CreateResearchCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new Research();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
