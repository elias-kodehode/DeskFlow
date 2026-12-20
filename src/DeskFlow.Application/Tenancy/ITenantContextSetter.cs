using DeskFlow.Domain.Tenancy;

namespace DeskFlow.Application.Tenancy;

public interface ITenantContextSetter
{
	void SetTenant(Tenant tenant);
}
