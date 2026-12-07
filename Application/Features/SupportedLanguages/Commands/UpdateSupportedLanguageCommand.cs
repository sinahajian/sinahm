using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.SupportedLanguages;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.SupportedLanguages.Commands;

/// <summary>Replaces all fields of a site language.</summary>
public sealed record UpdateSupportedLanguageCommand(int Id, SaveSupportedLanguageRequest Request) : ICommand;

internal sealed class UpdateSupportedLanguageCommandHandler(
    ISupportedLanguageRepository repository,
    IEntityWriter<SupportedLanguage, SaveSupportedLanguageRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateSupportedLanguageCommand>
{
    public async Task HandleAsync(UpdateSupportedLanguageCommand command, CancellationToken cancellationToken = default)
    {
        await unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var entity = await repository.GetByIdAsync(command.Id, ct)
                         ?? throw new NotFoundException(nameof(SupportedLanguage), command.Id);

            await writer.ApplyAsync(entity, command.Request, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, cancellationToken);
    }
}
