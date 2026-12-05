using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Profiles;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Profiles.Commands;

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
