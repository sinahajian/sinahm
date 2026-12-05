using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.CustomSections;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.CustomSections.Commands;

/// <summary>Creates a custom section. Returns the new id.</summary>
public sealed record CreateCustomSectionCommand(SaveCustomSectionRequest Request) : ICommand<int>;

internal sealed class CreateCustomSectionCommandHandler(
    ICustomSectionRepository repository,
    IEntityWriter<CustomSection, SaveCustomSectionRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateCustomSectionCommand, int>
{
    public async Task<int> HandleAsync(CreateCustomSectionCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new CustomSection();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
