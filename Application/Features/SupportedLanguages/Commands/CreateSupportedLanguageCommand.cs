using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.SupportedLanguages;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.SupportedLanguages.Commands;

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
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
