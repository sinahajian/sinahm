using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.CustomSections;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.CustomSections.Commands;

/// <summary>Replaces all fields of a custom section (translations not in the request are removed).</summary>
public sealed record UpdateCustomSectionCommand(int Id, SaveCustomSectionRequest Request) : ICommand;

internal sealed class UpdateCustomSectionCommandHandler(
    ICustomSectionRepository repository,
    IEntityWriter<CustomSection, SaveCustomSectionRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateCustomSectionCommand>
{
    public async Task HandleAsync(UpdateCustomSectionCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetWithAllTranslationsAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(CustomSection), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
