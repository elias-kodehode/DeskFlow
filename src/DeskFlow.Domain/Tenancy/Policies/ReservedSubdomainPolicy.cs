using System.Collections.Frozen;
using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Domain.Tenancy.Policies;

public static class ReservedSubdomainPolicy
{
	private static readonly FrozenSet<string> ReservedSubdomains =
	[
		"admin",
		"administrator",
		"admin-portal",
		"api",
		"auth",
		"login",
		"support",
		"www"
	];

	public static bool IsReserved(Subdomain subdomain) => ReservedSubdomains.Contains(subdomain.Value);
}
