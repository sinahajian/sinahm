using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Validation;
using sinahm.Application.Interfaces;
using sinahm.Contracts.Users;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Users.Commands;

/// <summary>Changes a user's password after checking the current one.</summary>
public sealed record ChangePasswordCommand(int UserId, ChangePasswordRequest Request) : ICommand;

internal sealed class ChangePasswordCommandHandler(IUserRepository users, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork)
    : ICommandHandler<ChangePasswordCommand>
{
    public async Task HandleAsync(ChangePasswordCommand command, CancellationToken cancellationToken = default)
    {
        var request = command.Request;
        var user = await users.GetByIdAsync(command.UserId, cancellationToken)
                   ?? throw new NotFoundException(nameof(User), command.UserId);

        var v = new ValidationBuilder();
        if (!passwordHasher.Verify(request.CurrentPassword, user.HashedPassword))
            v.Add(nameof(request.CurrentPassword), "The current password is wrong.");
        PasswordRules.Validate(request.NewPassword, nameof(request.NewPassword), v);
        v.ThrowIfInvalid();

        user.HashedPassword = passwordHasher.Hash(request.NewPassword);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
