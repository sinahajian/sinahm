using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Users.Commands;

/// <summary>Deletes a user. The last user cannot be deleted, so you can't lock yourself out.</summary>
public sealed record DeleteUserCommand(int Id) : ICommand;

internal sealed class DeleteUserCommandHandler(IUserRepository users, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteUserCommand>
{
    public async Task HandleAsync(DeleteUserCommand command, CancellationToken cancellationToken = default)
    {
        var user = await users.GetByIdAsync(command.Id, cancellationToken)
                   ?? throw new NotFoundException(nameof(User), command.Id);

        if (await users.CountAsync(cancellationToken) <= 1)
            throw new ConflictException("The last user cannot be deleted.");

        users.Remove(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
