using DeskFlow.Domain.Tenancy.Policies;
using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Domain.Tests.Tenancy.Policies;

public class ReservedSubdomainPolicyTests
{
	[Theory]
	[InlineData("admin")]
	[InlineData("login")]
	[InlineData("www")]
	[InlineData("api")]
	[InlineData("auth")]
	[InlineData("support")]
	[InlineData("ADMIN")]
	[InlineData("  Admin  ")]
	[InlineData("administrator")]
	[InlineData("admin-portal")]
	public void IsReserved_WithReservedSubdomain_ReturnsTrue(string value)
	{
		var subdomain = Assert.IsType<Subdomain>(Subdomain.Create(value).Value);
		Assert.True(ReservedSubdomainPolicy.IsReserved(subdomain));
	}

	[Theory]
	[InlineData("acme")]
	[InlineData("nordic")]
	[InlineData("my-company")]
	[InlineData("nordic-solutions")]
	[InlineData("acme-group")]
	[InlineData("capital-solutions")]
	public void IsReserved_WithNonReservedSubdomain_ReturnsFalse(string value)
	{
		var subdomain = Assert.IsType<Subdomain>(Subdomain.Create(value).Value);
		Assert.False(ReservedSubdomainPolicy.IsReserved(subdomain));
	}
}
