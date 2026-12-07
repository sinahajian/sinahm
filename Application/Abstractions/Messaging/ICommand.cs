namespace SinaHM.Application.Abstractions.Messaging;

/// <summary>A request that changes data and returns nothing.</summary>
public interface ICommand
{
}

/// <summary>A request that changes data and returns a result (e.g. the new id).</summary>
public interface ICommand<TResult>
{
}

public interface ICommandHandler<in TCommand> where TCommand : ICommand
{
    Task HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}

public interface ICommandHandler<in TCommand, TResult> where TCommand : ICommand<TResult>
{
    Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
