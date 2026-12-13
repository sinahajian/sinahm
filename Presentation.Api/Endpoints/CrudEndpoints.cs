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

    /// <summary>
    /// GET {path}             → list query, 200 + every item
    /// GET {path}/{id}        → detail query, 200 + the item (the query throws NotFoundException → 404)
    /// </summary>
    public static RouteGroupBuilder MapReads<TDto, TList, TDetail>(
        this RouteGroupBuilder group,
        TList list,
        Func<int, TDetail> detail)
        where TList : IQuery<IReadOnlyList<TDto>>
        where TDetail : IQuery<TDto>
    {
        group.MapGet("/", async (IQueryHandler<TList, IReadOnlyList<TDto>> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(list, ct)));

        group.MapGet("/{id:int}", async (int id, IQueryHandler<TDetail, TDto> handler, CancellationToken ct)
            => Results.Ok(await handler.HandleAsync(detail(id), ct)));

        return group;
    }
}
