using SinaHM.Application.Common.Exceptions;
using SinaHM.Contracts.Apps;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;
namespace SinaHM.Application.Features.Apps;
public sealed class AppService(IAppRepository repository, IUnitOfWork unitOfWork) : IAppService
{
    private static ValidationException Invalid(string field, string message)
        => new(new Dictionary<string, string[]> { [field] = [message] });
    private static AppPlatform ParsePlatform(string value)
        => value?.ToLowerInvariant() switch
        {
            "android" => AppPlatform.Android,
            "ios" => AppPlatform.iOS,
            _ => throw Invalid("Platform", "Use Android or iOS.")
        };
    private static AppDto Map(App x) => new()
    {
        Id = x.Id, Name = x.Name, Platform = x.Platform.ToString(), AppIdentifier = x.AppIdentifier,
        LatestVersionCode = x.LatestVersionCode, MinimumSupportedVersionCode = x.MinimumSupportedVersionCode,
        UpdateMessage = x.UpdateMessage, StoreUrl = x.StoreUrl
    };
    public async Task<IReadOnlyList<AppDto>> ListAsync(CancellationToken ct)
        => (await repository.ListAsync(ct)).Select(Map).ToList();
    public async Task<AppDto> GetAsync(int id, CancellationToken ct)
        => Map(await repository.GetByIdAsync(id, ct) ?? throw new NotFoundException("App", id));
    public async Task<AppDto> SaveAsync(int? id, SaveAppRequest request, CancellationToken ct)
    {
        var platform = ParsePlatform(request.Platform);
        var name = request.Name?.Trim() ?? "";
        var identifier = request.AppIdentifier?.Trim() ?? "";
        if (name.Length is < 1 or > 200) throw Invalid("Name", "Use 1–200 characters.");
        if (identifier.Length is < 1 or > 255) throw Invalid("AppIdentifier", "Use 1–255 characters.");
        if (request.MinimumSupportedVersionCode < 1 || request.LatestVersionCode < request.MinimumSupportedVersionCode)
            throw Invalid("LatestVersionCode", "Versions must be positive and latest must be at least minimum supported.");
        if (request.UpdateMessage is null || request.UpdateMessage.Length > 2000)
            throw Invalid("UpdateMessage", "Maximum length is 2000 characters.");
        if (request.StoreUrl is null || request.StoreUrl.Length > 2048 ||
            !Uri.TryCreate(request.StoreUrl, UriKind.Absolute, out var url) || url.Scheme != "https" ||
            !string.IsNullOrEmpty(url.UserInfo) ||
            !string.Equals(url.Host, platform == AppPlatform.Android ? "play.google.com" : "apps.apple.com", StringComparison.OrdinalIgnoreCase))
            throw Invalid("StoreUrl", "Use an HTTPS Google Play or Apple App Store URL matching the platform.");
        var duplicate = await repository.FindAsync(identifier, platform, ct);
        if (duplicate is not null && duplicate.Id != id) throw new ConflictException("This app and platform already exist.");
        var entity = id.HasValue
            ? await repository.GetByIdAsync(id.Value, ct) ?? throw new NotFoundException("App", id.Value)
            : new App();
        entity.Name = name; entity.Platform = platform; entity.AppIdentifier = identifier;
        entity.LatestVersionCode = request.LatestVersionCode;
        entity.MinimumSupportedVersionCode = request.MinimumSupportedVersionCode;
        entity.UpdateMessage = request.UpdateMessage; entity.StoreUrl = request.StoreUrl;
        if (!id.HasValue) await repository.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Map(entity);
    }
    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await repository.GetByIdAsync(id, ct) ?? throw new NotFoundException("App", id);
        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(ct);
    }
    public async Task<AppUpdateDto> CheckUpdateAsync(string identifier, string? platform, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(identifier) || identifier.Length > 255)
            throw Invalid("AppIdentifier", "Use 1–255 characters.");
        App entity;
        if (!string.IsNullOrWhiteSpace(platform))
        {
            entity = await repository.FindAsync(identifier.Trim(), ParsePlatform(platform.Trim()), ct)
                ?? throw new NotFoundException("App", identifier);
        }
        else
        {
            var matches = await repository.FindByIdentifierAsync(identifier.Trim(), ct);
            if (matches.Count == 0) throw new NotFoundException("App", identifier);
            if (matches.Count > 1)
                throw new ConflictException("This identifier exists for Android and iOS. Add ?platform=Android or ?platform=iOS.");
            entity = matches[0];
        }
        return new(entity.LatestVersionCode, entity.MinimumSupportedVersionCode, entity.UpdateMessage, entity.StoreUrl);
    }
}
