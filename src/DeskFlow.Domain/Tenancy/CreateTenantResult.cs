using DeskFlow.Domain.Tenancy.Errors;

namespace DeskFlow.Domain.Tenancy;

public readonly union CreateTenantResult(
	Tenant,
	InvalidTenantName,
	InvalidSubdomain);