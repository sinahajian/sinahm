using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Languages;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Languages.Commands;

/// <summary>Replaces all fields of a spoken language.</summary>
public sealed record UpdateLanguageCommand(int Id, SaveLanguageRequest Request) : ICommand;

internal sealed class UpdateLanguageCommandHandler(
    ILanguageRepository repository,
    IEntityWriter<Language, SaveLanguageRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateLanguageCommand>
{
    public async Task HandleAsync(UpdateLanguageCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Language), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
