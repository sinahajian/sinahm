using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.CustomSections;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.CustomSections.Commands;

/// <summary>Creates a custom section item. Returns the new id.</summary>
public sealed record CreateCustomSectionItemCommand(SaveCustomSectionItemRequest Request) : ICommand<int>;

internal sealed class CreateCustomSectionItemCommandHandler(
    ICustomSectionItemRepository repository,
    IEntityWriter<CustomSectionItem, SaveCustomSectionItemRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateCustomSectionItemCommand, int>
{
    public async Task<int> HandleAsync(CreateCustomSectionItemCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new CustomSectionItem();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
