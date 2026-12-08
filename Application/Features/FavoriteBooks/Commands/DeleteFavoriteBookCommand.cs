using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.FavoriteBooks.Commands;

/// <summary>Deletes a favorite book.</summary>
public sealed record DeleteFavoriteBookCommand(int Id) : ICommand;

internal sealed class DeleteFavoriteBookCommandHandler(IFavoriteBookRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteFavoriteBookCommand>
{
    public async Task HandleAsync(DeleteFavoriteBookCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(FavoriteBook), command.Id);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
