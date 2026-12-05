using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Validation;
using sinahm.Application.Interfaces;
using sinahm.Contracts.Users;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Users.Commands;

/// <summary>Creates an admin user. Returns the new id.</summary>
public sealed record CreateUserCommand(CreateUserRequest Request) : ICommand<int>;

internal sealed class CreateUserCommandHandler(IUserRepository users, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork)
    : ICommandHandler<CreateUserCommand, int>
{
    public async Task<int> HandleAsync(CreateUserCommand command, CancellationToken cancellationToken = default)
    {
        var request = command.Request;
        var userName = User.NormalizeUserName(request.UserName ?? string.Empty);

        var v = new ValidationBuilder();
        if (userName.Length is < 3 or > 50)
            v.Add(nameof(request.UserName), "Must be 3 to 50 characters.");
        PasswordRules.Validate(request.Password, nameof(request.Password), v);
        v.ThrowIfInvalid();

        if (await users.UserNameExistsAsync(userName, cancellationToken))
            throw new ConflictException($"User name '{userName}' is already taken.");

        var user = new User
        {
            UserName = userName,
            HashedPassword = passwordHasher.Hash(request.Password),
        };

        await users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return user.Id;
    }
}
