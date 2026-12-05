using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.CustomSections;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.CustomSections.Commands;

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
