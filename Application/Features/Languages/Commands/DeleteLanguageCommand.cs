using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Languages.Commands;

/// <summary>Deletes a spoken language.</summary>
public sealed record DeleteLanguageCommand(int Id) : ICommand;

internal sealed class DeleteLanguageCommandHandler(ILanguageRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteLanguageCommand>
{
    public async Task HandleAsync(DeleteLanguageCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Language), command.Id);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
