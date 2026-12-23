using SinaHM.Application.Features.Apps;
using SinaHM.Contracts.Apps;
namespace SinaHM.Presentation.Api.Endpoints;
internal static class AppEndpoints
{
    public static IEndpointRouteBuilder MapAppEndpoints(this IEndpointRouteBuilder app)
    {
        var admin = app.MapGroup("/api/admin/apps").RequireAuthorization().WithTags("Admin: Apps");
        admin.MapGet("/", async (IAppService service, CancellationToken ct) => Results.Ok(await service.ListAsync(ct)));
        admin.MapGet("/{id:int}", async (int id, IAppService service, CancellationToken ct) => Results.Ok(await service.GetAsync(id, ct)));
        admin.MapPost("/", async (SaveAppRequest request, IAppService service, CancellationToken ct) =>
        {
            var result = await service.SaveAsync(null, request, ct);
            return Results.Created($"/api/admin/apps/{result.Id}", result);
        });
        admin.MapPut("/{id:int}", async (int id, SaveAppRequest request, IAppService service, CancellationToken ct)
            => Results.Ok(await service.SaveAsync(id, request, ct)));
        admin.MapDelete("/{id:int}", async (int id, IAppService service, CancellationToken ct) =>
        {
            await service.DeleteAsync(id, ct);
            return Results.NoContent();
        });
        app.MapGet("/api/apps/check-update", async (string appIdentifier, string? platform,
            IAppService service, CancellationToken ct)
            => Results.Ok(await service.CheckUpdateAsync(appIdentifier, platform, ct)))
            .AllowAnonymous().WithTags("Apps");
        return app;
    }
}
