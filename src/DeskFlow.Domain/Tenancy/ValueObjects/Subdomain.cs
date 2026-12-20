using DeskFlow.Domain.Tenancy.Errors;

namespace DeskFlow.Domain.Tenancy.ValueObjects;

public sealed record Subdomain
{
	private const int MaxLength = 63;
	private const int MinLength = 3;

	public string Value { get; }

	private Subdomain(string value)
	{
		this.Value = value;
	}


	public static CreateSubdomainResult Create(string? value)
	{
		if(string.IsNullOrWhiteSpace(value))
			return new InvalidSubdomain("Subdomain is required.");

		var normalized = value.Trim().ToLowerInvariant();

		if(ValidateSubdomain(normalized) is { } subdomainError)
			return subdomainError;

		return new Subdomain(normalized);
	}

	private static InvalidSubdomain? ValidateSubdomain(string subdomain) => subdomain switch
	{
		{ Length: < MinLength } => new InvalidSubdomain($"Subdomain must contain at least {MinLength} characters"),
		{ Length: > MaxLength } => new InvalidSubdomain($"Subdomain cannot contain more than {MaxLength} characters"),
		_ when subdomain.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-') => new InvalidSubdomain("Subdomain can only contain ASCII letters, digits and hyphens."),
		_ when subdomain.StartsWith('-') => new InvalidSubdomain("Subdomain cannot start with a hyphen"),
		_ when subdomain.EndsWith('-') => new InvalidSubdomain("Subdomain cannot end with a hyphen"),
		_ when subdomain.Contains("--") => new InvalidSubdomain("Subdomain cannot contain consecutive hyphens"),
		_ => null
	};
}

public readonly union CreateSubdomainResult(
	Subdomain,
	InvalidSubdomain);