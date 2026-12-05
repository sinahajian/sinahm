using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.CustomSections;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.CustomSections.Commands;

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
