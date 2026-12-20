using DeskFlow.Domain.Tenancy.Errors;

namespace DeskFlow.Domain.Tenancy.ValueObjects;

public sealed record TenantName
{
	private const int MaxLength = 100;
	private const int MinLength = 2;

	public string Value { get; }

	private TenantName(string value)
	{
		this.Value = value;
	}

	public static CreateTenantNameResult Create(string? value)
	{
		if(string.IsNullOrWhiteSpace(value))
			return new InvalidTenantName("Tenant name is required");

		var normalized = value.Trim();

		if(ValidateTenantName(normalized) is { } tenantNameError)
			return tenantNameError;

		return new TenantName(normalized);
	}

	private static InvalidTenantName? ValidateTenantName(string tenantName) => tenantName switch
	{
		_ when !tenantName.Any(char.IsLetterOrDigit) => new InvalidTenantName("Tenant name must contain at least one letter or digit."),
		_ when tenantName.Any(char.IsControl) => new InvalidTenantName("Tenant name cannot contain control characters."),
		{ Length: < MinLength } => new InvalidTenantName($"Tenant name must contain atleast {MinLength} characters."),
		{ Length: > MaxLength } => new InvalidTenantName($"Tenant name cannot contain more than {MaxLength} characters."),
		_ => null
	};
}

public readonly union CreateTenantNameResult(
	TenantName,
	InvalidTenantName);