using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Contracts.Common;

namespace SinaHM.Presentation.Api.Endpoints;

internal static class CrudEndpoints
{
    /// <summary>
    /// POST {path}            → Create command, 201 + { id }
    /// PUT {path}/{id}        → Update command, 204
    /// DELETE {path}/{id}     → Delete command, 204
    /// </summary>
    public static RouteGroupBuilder MapCrud<TRequest, TCreate, TUpdate, TDelete>(
        this IEndpointRouteBuilder app,
        string path,
        string tag,
        Func<TRequest, TCreate> create,
        Func<int, TRequest, TUpdate> update,
        Func<int, TDelete> delete)
        where TRequest : notnull
        where TCreate : ICommand<int>
        where TUpdate : ICommand
        where TDelete : ICommand
    {
        var group = app.MapGroup(path).WithTags(tag);

        group.MapPost("/", async (TRequest request, ICommandHandler<TCreate, int> handler, CancellationToken ct) =>
        {
            var id = await handler.HandleAsync(create(request), ct);
            return Results.Created((string?)null, new CreatedResponse(id));
        });

        group.MapPut("/{id:int}", async (int id, TRequest request, ICommandHandler<TUpdate> handler, CancellationToken ct) =>
        {
            await handler.HandleAsync(update(id, request), ct);
            return Results.NoContent();
        });

        group.MapDelete("/{id:int}", async (int id, ICommandHandler<TDelete> handler, CancellationToken ct) =>
        {
            await handler.HandleAsync(delete(id), ct);
            return Results.NoContent();
        });

        return group;
    }
}
