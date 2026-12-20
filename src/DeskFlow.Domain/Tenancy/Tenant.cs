using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Domain.Tenancy;

public sealed class Tenant(TenantName name, Subdomain subdomain)
{

	public Guid Id { get; } = Guid.CreateVersion7();
	public TenantName Name { get; private set; } = name ?? throw new ArgumentNullException(nameof(name));
	public Subdomain Subdomain { get; private set; } = subdomain ?? throw new ArgumentNullException(nameof(subdomain));
	public bool IsActive { get; private set; } = true;
	public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;

	public void Deactivate() => this.IsActive = false;



}
