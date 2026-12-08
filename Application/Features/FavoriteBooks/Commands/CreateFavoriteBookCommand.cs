using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.FavoriteBooks;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.FavoriteBooks.Commands;

/// <summary>Creates a favorite book. Returns the new id.</summary>
public sealed record CreateFavoriteBookCommand(SaveFavoriteBookRequest Request) : ICommand<int>;

internal sealed class CreateFavoriteBookCommandHandler(
    IFavoriteBookRepository repository,
    IEntityWriter<FavoriteBook, SaveFavoriteBookRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateFavoriteBookCommand, int>
{
    public async Task<int> HandleAsync(CreateFavoriteBookCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new FavoriteBook();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
