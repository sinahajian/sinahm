using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Contracts.Users;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Users.Queries;

/// <summary>All admin accounts (id and user name), e.g. to find the id for DeleteUserCommand. Admin only.</summary>
public sealed record GetUsersQuery : IQuery<IReadOnlyList<UserDto>>;

internal sealed class GetUsersQueryHandler(IUserRepository users)
    : IQueryHandler<GetUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> HandleAsync(GetUsersQuery query, CancellationToken cancellationToken = default)
    {
        var all = await users.GetAllAsync(cancellationToken);
        return all.Select(u => new UserDto(u.Id, u.UserName)).ToList();
    }
}
