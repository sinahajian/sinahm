namespace SinaHM.Contracts.Apps;
public record SaveAppRequest
{
    public string Name { get; init; } = "";
    public string Platform { get; init; } = "";
    public string AppIdentifier { get; init; } = "";
    public long LatestVersionCode { get; init; } = 1;
    public long MinimumSupportedVersionCode { get; init; } = 1;
    public string UpdateMessage { get; init; } = "";
    public string StoreUrl { get; init; } = "";
}
public sealed record AppDto : SaveAppRequest
{
    public int Id { get; init; }
}
public sealed record AppUpdateDto(long LatestVersionCode, long MinimumSupportedVersionCode, string UpdateMessage, string StoreUrl);
