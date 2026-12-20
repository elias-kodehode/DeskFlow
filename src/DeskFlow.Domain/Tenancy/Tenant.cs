using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Domain.Tenancy;

public sealed class Tenant
{

	public Guid Id { get; }
	public TenantName Name { get; private set; }
	public Subdomain Subdomain { get; private set; }
	public bool IsActive { get; private set; }
	public DateTimeOffset CreatedAt { get; }

	public Tenant(TenantName name, Subdomain subdomain) : this(Guid.CreateVersion7(), name, subdomain, true, DateTimeOffset.UtcNow) { }

	private Tenant(Guid id, TenantName name, Subdomain subdomain, bool isActive, DateTimeOffset createdAt)
	{
		if(id == Guid.Empty)
			throw new ArgumentException("Tenant ID cannot be empty.", nameof(id));

		this.Id = id;
		this.Name = name ?? throw new ArgumentNullException(nameof(name));
		this.Subdomain = subdomain ?? throw new ArgumentNullException(nameof(subdomain));
		this.IsActive = isActive;
		this.CreatedAt = createdAt;
	}

	public void Deactivate() => this.IsActive = false;


	public static Tenant Rehydrate(
		Guid id,
		TenantName name,
		Subdomain subdomain,
		bool isActive,
		DateTimeOffset createdAt)
	{
		return new Tenant(id, name, subdomain, isActive, createdAt);
	}

}
