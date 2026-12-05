namespace sinahm.Application.Common.Writing;

/// <summary>
/// Validates a save request and copies it onto an entity. Shared by the Create and
/// Update handlers of one entity, so both use exactly the same rules.
/// Throws <see cref="Exceptions.ValidationException"/> before changing anything.
/// </summary>
internal interface IEntityWriter<in TEntity, in TRequest>
{
    Task ApplyAsync(TEntity entity, TRequest request, CancellationToken cancellationToken);
}
