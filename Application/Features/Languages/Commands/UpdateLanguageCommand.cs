using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Languages;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Languages.Commands;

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
