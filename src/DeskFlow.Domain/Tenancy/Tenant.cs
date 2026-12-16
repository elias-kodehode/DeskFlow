using DeskFlow.Domain.Tenancy.Errors;

namespace DeskFlow.Domain.Tenancy;

public sealed class Tenant
{
	private const int MaxTenantNameLength = 100;
	private const int MinTenantNameLength = 2;
	private const int MaxSubdomainLength = 63;
	private const int MinSubdomainLength = 3;

	public Guid Id { get; }
	public string Name { get; private set; }
	public string Subdomain { get; private set; }
	public bool IsActive { get; private set; }
	public DateTimeOffset CreatedAt { get; }



	private Tenant(string name, string subdomain)
	{
		this.Id = Guid.CreateVersion7();
		this.Name = name;
		this.Subdomain = subdomain;
		this.IsActive = true;
		this.CreatedAt = DateTimeOffset.UtcNow;
	}

	public void Deactivate() => this.IsActive = false;

	public static CreateTenantResult Create(string name, string subdomain)
	{
		if(ValidateTenantName(name) is { } tenantNameError)
			return tenantNameError;

		if(ValidateSubdomain(subdomain) is { } subdomainError)
			return subdomainError;

		return new Tenant(name, subdomain);
	}

	private static InvalidTenantName? ValidateTenantName(string name) => name switch
	{
		_ when string.IsNullOrWhiteSpace(name) => new InvalidTenantName("Tenant name is required."),
		{ Length: < MinTenantNameLength } => new InvalidTenantName($"Tenant name must contain at least {MinTenantNameLength} characters"),
		{ Length: > MaxTenantNameLength } => new InvalidTenantName($"Tenant name cannot contain more than {MaxTenantNameLength} characters"),
		_ => null
	};


	private static InvalidSubdomain? ValidateSubdomain(string subdomain) => subdomain switch
	{
		_ when string.IsNullOrWhiteSpace(subdomain) => new InvalidSubdomain("Subdomain is required."),
		{ Length: < MinSubdomainLength } => new InvalidSubdomain($"Subdomain must contain at least {MinSubdomainLength} characters"),
		{ Length: > MaxSubdomainLength } => new InvalidSubdomain($"Subdomain cannot contain more than {MaxSubdomainLength} characters"),
		_ => null
	};
}
