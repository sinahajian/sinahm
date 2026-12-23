using SinaHM.Domain.Common;
using SinaHM.Domain.Enums;

namespace SinaHM.Domain.Entities;

public class App : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public AppPlatform Platform { get; set; }
    public string AppIdentifier { get; set; } = string.Empty;
    public long LatestVersionCode { get; set; } = 1;
    public long MinimumSupportedVersionCode { get; set; } = 1;
    public string UpdateMessage { get; set; } = string.Empty;
    public string StoreUrl { get; set; } = string.Empty;
}
