using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.SupportedLanguages;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.SupportedLanguages.Commands;

/// <summary>Creates a site language. Returns the new id.</summary>
public sealed record CreateSupportedLanguageCommand(SaveSupportedLanguageRequest Request) : ICommand<int>;

internal sealed class CreateSupportedLanguageCommandHandler(
    ISupportedLanguageRepository repository,
    IEntityWriter<SupportedLanguage, SaveSupportedLanguageRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateSupportedLanguageCommand, int>
{
    public async Task<int> HandleAsync(CreateSupportedLanguageCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new SupportedLanguage();
        await unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            await writer.ApplyAsync(entity, command.Request, ct);
            await repository.AddAsync(entity, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, cancellationToken);
        return entity.Id;
    }
}
