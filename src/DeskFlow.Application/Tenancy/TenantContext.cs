using DeskFlow.Domain.Tenancy;
using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Application.Tenancy;

public sealed class TenantContext : ITenantContext, ITenantContextSetter
{
	private Tenant? _resolvedTenant;
	public Guid TenantId => CurrentTenant.Id;
	public TenantName Name => CurrentTenant.Name;
	public Subdomain Subdomain => CurrentTenant.Subdomain;
	public bool IsResolved => _resolvedTenant is not null;


	private Tenant CurrentTenant => _resolvedTenant ?? throw new InvalidOperationException("No tenant has been resolved.");

	public void SetTenant(Tenant tenant)
	{
		ArgumentNullException.ThrowIfNull(tenant);

		if(IsResolved)
			throw new InvalidOperationException("A tenant has already been resolved.");

		this._resolvedTenant = tenant;
	}
}
