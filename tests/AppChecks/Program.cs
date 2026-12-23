using SinaHM.Application.Features.Apps;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Contracts.Apps;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

var repo = new MemoryApps();
var service = new AppService(repo, new MemoryWork());
var request = new SaveAppRequest { Name = "DeutschRoom", Platform = "Android", AppIdentifier = "example.deutschroom", LatestVersionCode = 12, MinimumSupportedVersionCode = 8, StoreUrl = "https://play.google.com/store/apps/details?id=example.deutschroom" };
var app = await service.SaveAsync(null, request, default);
var result = await service.CheckUpdateAsync(request.AppIdentifier, null, default);
if (result.LatestVersionCode != 12 || result.MinimumSupportedVersionCode != 8 || result.StoreUrl != request.StoreUrl)
    throw new Exception("Incorrect update metadata");
try { await service.SaveAsync(null, request, default); throw new Exception("Duplicate accepted"); } catch (ConflictException) { }
foreach (var invalid in new[] { request with { Platform = "Windows" }, request with { MinimumSupportedVersionCode = 13 }, request with { StoreUrl = "https://evil.example/" } })
{
    try { await service.SaveAsync(app.Id, invalid, default); throw new Exception("Invalid input accepted"); } catch (ValidationException) { }
}
await service.SaveAsync(null, request with { Platform = "iOS", StoreUrl = "https://apps.apple.com/app/example/id123" }, default);
if ((await service.ListAsync(default)).Count != 2) throw new Exception("Platform isolation failed");
try { await service.CheckUpdateAsync(request.AppIdentifier, null, default); throw new Exception("Ambiguous identifier accepted"); } catch (ConflictException) { }
if ((await service.CheckUpdateAsync(request.AppIdentifier, "ios", default)).StoreUrl != "https://apps.apple.com/app/example/id123")
    throw new Exception("Platform-specific check returned the wrong app");
if ((await service.CheckUpdateAsync(request.AppIdentifier, "Android", default)).LatestVersionCode != 12)
    throw new Exception("Platform-specific check returned the wrong app");
try { await service.CheckUpdateAsync(request.AppIdentifier, "Windows", default); throw new Exception("Unknown platform accepted"); } catch (ValidationException) { }
await service.DeleteAsync(app.Id, default);
try { await service.GetAsync(app.Id, default); throw new Exception("Deleted app found"); } catch (NotFoundException) { }
Console.WriteLine("PASS: update metadata, ambiguous identifiers, platform-specific checks, duplicates, validation, platform isolation and deletion.");

sealed class MemoryApps : IAppRepository
{
    readonly List<App> apps = [];
    int nextId;
    public Task<List<App>> FindByIdentifierAsync(string identifier, CancellationToken ct = default) => Task.FromResult(apps.Where(x => x.AppIdentifier == identifier).ToList());
    public Task<List<App>> ListAsync(CancellationToken ct = default) => Task.FromResult(apps.ToList());
    public Task<App?> FindAsync(string identifier, AppPlatform platform, CancellationToken ct = default) => Task.FromResult(apps.FirstOrDefault(x => x.AppIdentifier == identifier && x.Platform == platform));
    public Task<App?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult(apps.FirstOrDefault(x => x.Id == id));
    public Task AddAsync(App entity, CancellationToken cancellationToken = default) { entity.Id = ++nextId; apps.Add(entity); return Task.CompletedTask; }
    public void Remove(App entity) => apps.Remove(entity);
}
sealed class MemoryWork : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);
    public Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken = default) => operation(cancellationToken);
}
