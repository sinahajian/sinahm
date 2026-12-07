using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Profiles;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Profiles.Commands;

/// <summary>Replaces all fields of a profile (translations not in the request are removed).</summary>
public sealed record UpdateProfileCommand(int Id, SaveProfileRequest Request) : ICommand;

internal sealed class UpdateProfileCommandHandler(
    IProfileRepository repository,
    IEntityWriter<Profile, SaveProfileRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateProfileCommand>
{
    public async Task HandleAsync(UpdateProfileCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetWithAllTranslationsAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Profile), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
