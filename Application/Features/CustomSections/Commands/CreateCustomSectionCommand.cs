using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.CustomSections;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.CustomSections.Commands;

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
