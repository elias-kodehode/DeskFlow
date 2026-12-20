using DeskFlow.Domain.Tenancy.Errors;

namespace DeskFlow.Domain.Tenancy;

public sealed record TenantAdded(Guid TenantId);

public readonly union AddTenantResult(
	TenantAdded,
	SubdomainAlreadyTaken);