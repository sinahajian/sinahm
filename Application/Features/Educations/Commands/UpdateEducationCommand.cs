using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Educations;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Educations.Commands;

/// <summary>Replaces all fields of a education entry (translations not in the request are removed).</summary>
public sealed record UpdateEducationCommand(int Id, SaveEducationRequest Request) : ICommand;

internal sealed class UpdateEducationCommandHandler(
    IEducationRepository repository,
    IEntityWriter<Education, SaveEducationRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateEducationCommand>
{
    public async Task HandleAsync(UpdateEducationCommand command, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetWithAllTranslationsAsync(command.Id, cancellationToken)
                     ?? throw new NotFoundException(nameof(Education), command.Id);

        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
