using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Profiles;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Profiles.Commands;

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
