using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Exceptions;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Educations;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Educations.Commands;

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
