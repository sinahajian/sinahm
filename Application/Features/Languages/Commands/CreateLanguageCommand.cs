using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Languages;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Languages.Commands;

/// <summary>Creates a spoken language. Returns the new id.</summary>
public sealed record CreateLanguageCommand(SaveLanguageRequest Request) : ICommand<int>;

internal sealed class CreateLanguageCommandHandler(
    ILanguageRepository repository,
    IEntityWriter<Language, SaveLanguageRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateLanguageCommand, int>
{
    public async Task<int> HandleAsync(CreateLanguageCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new Language();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
