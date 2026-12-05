using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.SupportedLanguages;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.SupportedLanguages.Commands;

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
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(SupportedLanguage), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
