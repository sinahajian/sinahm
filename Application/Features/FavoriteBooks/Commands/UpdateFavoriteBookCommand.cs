using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.FavoriteBooks;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.FavoriteBooks.Commands;

/// <summary>Replaces all fields of a favorite book (translations not in the request are removed).</summary>
public sealed record UpdateFavoriteBookCommand(int Id, SaveFavoriteBookRequest Request) : ICommand;

internal sealed class UpdateFavoriteBookCommandHandler(
    IFavoriteBookRepository repository,
    IEntityWriter<FavoriteBook, SaveFavoriteBookRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateFavoriteBookCommand>
{
    public async Task HandleAsync(UpdateFavoriteBookCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetWithAllTranslationsAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(FavoriteBook), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
