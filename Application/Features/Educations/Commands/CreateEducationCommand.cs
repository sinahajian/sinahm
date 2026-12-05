using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Educations;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Educations.Commands;

/// <summary>Creates a education entry. Returns the new id.</summary>
public sealed record CreateEducationCommand(SaveEducationRequest Request) : ICommand<int>;

internal sealed class CreateEducationCommandHandler(
    IEducationRepository repository,
    IEntityWriter<Education, SaveEducationRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateEducationCommand, int>
{
    public async Task<int> HandleAsync(CreateEducationCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new Education();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
