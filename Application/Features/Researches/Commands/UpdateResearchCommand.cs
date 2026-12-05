using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Researches;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Researches.Commands;

/// <summary>Replaces all fields of a research (translations not in the request are removed).</summary>
public sealed record UpdateResearchCommand(int Id, SaveResearchRequest Request) : ICommand;

internal sealed class UpdateResearchCommandHandler(
    IResearchRepository repository,
    IEntityWriter<Research, SaveResearchRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateResearchCommand>
{
    public async Task HandleAsync(UpdateResearchCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetWithAllTranslationsAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Research), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
