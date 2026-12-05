using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.Certifications;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.Certifications.Queries;

/// <summary>Visible certifications. Set <paramref name="ValidOnly"/> to hide expired ones.</summary>
public sealed record GetCertificationQuery(string LangCode, bool ValidOnly = false) : IQuery<IReadOnlyList<CertificationDto>>;

internal sealed class GetCertificationQueryHandler(ICertificationRepository certifications, TimeProvider timeProvider)
    : IQueryHandler<GetCertificationQuery, IReadOnlyList<CertificationDto>>
{
    public async Task<IReadOnlyList<CertificationDto>> HandleAsync(GetCertificationQuery query, CancellationToken cancellationToken = default)
    {
        var result = query.ValidOnly
            ? await certifications.GetValidAsync(query.LangCode, cancellationToken)
            : await certifications.GetAllLocalizedAsync(query.LangCode, cancellationToken: cancellationToken);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        return result.Select(c => c.ToCertificationDto(query.LangCode, today)).ToList();
    }
}
