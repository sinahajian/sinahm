using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Certifications;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Certifications.Queries;

/// <summary>Visible certifications. Set <paramref name="ValidOnly"/> to hide expired ones.</summary>
public sealed record GetCertificationQuery(string LangCode, bool ValidOnly = false) : IQuery<IReadOnlyList<CertificationDto>>;

internal sealed class GetCertificationQueryHandler(ICertificationRepository certifications, TimeProvider timeProvider)
    : IQueryHandler<GetCertificationQuery, IReadOnlyList<CertificationDto>>
{
    public async Task<IReadOnlyList<CertificationDto>> HandleAsync(GetCertificationQuery query, CancellationToken cancellationToken = default)
    {
        // One clock for both the filter and IsExpired, so they always agree.
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var result = query.ValidOnly
            ? await certifications.GetValidAsync(today, query.LangCode, cancellationToken)
            : await certifications.GetAllLocalizedAsync(query.LangCode, cancellationToken: cancellationToken);

        return result.Select(c => c.ToCertificationDto(query.LangCode, today)).ToList();
    }
}
