using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.CustomSections;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.CustomSections.Commands;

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
