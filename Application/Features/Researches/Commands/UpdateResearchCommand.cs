using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Researches;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Researches.Commands;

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
