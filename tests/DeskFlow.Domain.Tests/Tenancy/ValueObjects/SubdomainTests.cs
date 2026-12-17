using DeskFlow.Domain.Tenancy.Errors;
using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Domain.Tests.Tenancy.ValueObjects;

public class SubdomainTests
{
	[Theory]
	[InlineData("acme_shop")]
	[InlineData("acme shop")]
	[InlineData("acme.shop")]
	[InlineData("acme!")]
	[InlineData("acme@shop")]
	[InlineData("acme/shop")]
	[InlineData("blåbær")]
	public void Create_WithInvalidCharacters_ReturnsInvalidSubdomain(string value)
	{
		var result = Subdomain.Create(value);
		Assert.True(result is InvalidSubdomain);
	}

	[Theory]
	[InlineData("acme")]
	[InlineData("123")]
	[InlineData("acme123")]
	[InlineData("acme-shop")]
	[InlineData("acme-123")]
	public void Create_WithValidCharacters_ReturnsSubdomain(string value)
	{
		var result = Subdomain.Create(value);

		Assert.True(result is Subdomain);
	}

	[Theory]
	[InlineData("-acme")]
	[InlineData("acme-")]
	[InlineData("acme--shop")]
	[InlineData("---")]
	[InlineData("acme---shop")]
	public void Create_WithInvalidHyphenPlacement_ReturnsInvalidSubdomain(string value)
	{
		var result = Subdomain.Create(value);
		Assert.True(result is InvalidSubdomain);
	}
}
