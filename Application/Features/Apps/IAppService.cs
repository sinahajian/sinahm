using SinaHM.Contracts.Apps;
namespace SinaHM.Application.Features.Apps;
public interface IAppService
{
    Task<IReadOnlyList<AppDto>> ListAsync(CancellationToken ct);
    Task<AppDto> GetAsync(int id, CancellationToken ct);
    Task<AppDto> SaveAsync(int? id, SaveAppRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
    Task<AppUpdateDto> CheckUpdateAsync(string identifier, string? platform, CancellationToken ct);
}
