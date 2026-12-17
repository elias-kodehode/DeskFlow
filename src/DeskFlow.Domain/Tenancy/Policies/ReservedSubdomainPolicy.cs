using System.Collections.Frozen;
using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Domain.Tenancy.Policies;

public static class ReservedSubdomainPolicy
{
	private static readonly FrozenSet<string> RestrictedSubdomains = ["admin", "login"];

	public static bool IsRestricted(Subdomain subdomain) => RestrictedSubdomains.Contains(subdomain.Value);
}
