namespace SinaHM.Application.Abstractions.Messaging;

/// <summary>A read-only request. Must not change any data.</summary>
public interface IQuery<TResult>
{
}

public interface IQueryHandler<in TQuery, TResult> where TQuery : IQuery<TResult>
{
    Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}
