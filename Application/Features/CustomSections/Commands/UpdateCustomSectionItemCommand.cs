using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.CustomSections;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.CustomSections.Commands;

/// <summary>Replaces all fields of a custom section item (translations not in the request are removed).</summary>
public sealed record UpdateCustomSectionItemCommand(int Id, SaveCustomSectionItemRequest Request) : ICommand;

internal sealed class UpdateCustomSectionItemCommandHandler(
    ICustomSectionItemRepository repository,
    IEntityWriter<CustomSectionItem, SaveCustomSectionItemRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateCustomSectionItemCommand>
{
    public async Task HandleAsync(UpdateCustomSectionItemCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetWithAllTranslationsAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(CustomSectionItem), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
