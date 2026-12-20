using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Domain.Tenancy;

public interface ITenantRepository
{
	Task<AddTenantResult> AddAsync(Tenant tenant, CancellationToken cancellationToken = default);
	Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Tenant?> GetBySubdomainAsync(Subdomain subdomain, CancellationToken cancellationToken = default);
}
