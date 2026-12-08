using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Profiles;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Profiles.Commands;

/// <summary>Creates the site owner's profile. Returns the new id. There is only one profile: update it instead of creating a second.</summary>
public sealed record CreateProfileCommand(SaveProfileRequest Request) : ICommand<int>;

internal sealed class CreateProfileCommandHandler(
    IProfileRepository repository,
    IEntityWriter<Profile, SaveProfileRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateProfileCommand, int>
{
    public async Task<int> HandleAsync(CreateProfileCommand command, CancellationToken cancellationToken = default)
    {
        if (await repository.AnyAsync(cancellationToken))
            throw new ConflictException("A profile already exists. Update it with PUT /api/admin/profiles/{id}.");

        var entity = new Profile();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
