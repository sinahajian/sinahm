using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Profiles;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Profiles.Commands;

/// <summary>Creates a profile. Returns the new id.</summary>
public sealed record CreateProfileCommand(SaveProfileRequest Request) : ICommand<int>;

internal sealed class CreateProfileCommandHandler(
    IProfileRepository repository,
    IEntityWriter<Profile, SaveProfileRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateProfileCommand, int>
{
    public async Task<int> HandleAsync(CreateProfileCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new Profile();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
