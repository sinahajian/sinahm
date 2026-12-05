using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Researches;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Researches.Commands;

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
