using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Certifications;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Certifications.Queries;

/// <summary>Admin: every certification, expired and hidden ones too, with all translations.</summary>
public sealed record GetAdminCertificationsQuery : IQuery<IReadOnlyList<CertificationAdminDto>>;

/// <summary>Admin: one certification, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminCertificationByIdQuery(int Id) : IQuery<CertificationAdminDto>;

internal sealed class AdminCertificationQueryHandler(ICertificationRepository certifications)
    : IQueryHandler<GetAdminCertificationsQuery, IReadOnlyList<CertificationAdminDto>>,
      IQueryHandler<GetAdminCertificationByIdQuery, CertificationAdminDto>
{
    public async Task<IReadOnlyList<CertificationAdminDto>> HandleAsync(GetAdminCertificationsQuery query, CancellationToken cancellationToken = default)
    {
        var result = await certifications.GetAllWithAllTranslationsAsync(cancellationToken);
        return result.Select(c => c.ToAdminDto()).ToList();
    }

    public async Task<CertificationAdminDto> HandleAsync(GetAdminCertificationByIdQuery query, CancellationToken cancellationToken = default)
    {
        var certification = await certifications.GetWithAllTranslationsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Certification), query.Id);
        return certification.ToAdminDto();
    }
}
