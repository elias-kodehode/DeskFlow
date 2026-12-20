using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Application.Tenancy;

public interface ITenantContext
{
	Guid TenantId { get; }
	TenantName Name { get; }
	Subdomain Subdomain { get; }
	bool IsResolved { get; }
}
