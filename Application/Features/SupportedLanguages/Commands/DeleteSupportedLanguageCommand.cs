using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.SupportedLanguages.Commands;

/// <summary>Deletes a site language (fails if it is the default or still has translations).</summary>
public sealed record DeleteSupportedLanguageCommand(int Id) : ICommand;

internal sealed class DeleteSupportedLanguageCommandHandler(ISupportedLanguageRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteSupportedLanguageCommand>
{
    public async Task HandleAsync(DeleteSupportedLanguageCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(SupportedLanguage), command.Id);

        if (entity.IsDefault)
            throw new ConflictException("The default language cannot be deleted. Make another language the default first.");

        if (await repository.HasTranslationsAsync(entity.Id, cancellationToken))
            throw new ConflictException("This language still has translations. Disable it (IsEnabled = false) or delete its translations first.");

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
