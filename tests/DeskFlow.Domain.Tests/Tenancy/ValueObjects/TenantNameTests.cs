using DeskFlow.Domain.Tenancy.Errors;
using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Domain.Tests.Tenancy.ValueObjects;

public class TenantNameTests
{
	[Theory]
	[InlineData("test")]
	[InlineData("Acme AS")]
	[InlineData("H&M")]
	[InlineData("3M")]
	[InlineData("Ålesund Eiendom")]
	[InlineData("Smith & Partners")]
	[InlineData("O'Reilly")]
	public void Create_WithValidName_ReturnsTenantName(string value)
	{
		var result = TenantName.Create(value);
		Assert.IsType<TenantName>(result.Value);
	}

	[Theory]
	[InlineData("!!!")]
	[InlineData("---")]
	[InlineData("Acme\nSolutions")]
	[InlineData("Acme\tSolutions")]
	[InlineData("🚀🚀")]
	[InlineData("")]
	[InlineData(" ")]
	[InlineData("   ")]
	[InlineData("A")]
	[InlineData(null)]
	public void Create_WithInvalidName_ReturnsInvalidTenantName(string? value)
	{
		var result = TenantName.Create(value);
		Assert.IsType<InvalidTenantName>(result.Value);
	}

	[Theory]
	[InlineData("   Nordic Solutions AS   ", "Nordic Solutions AS")]
	[InlineData("  Acme", "Acme")]
	[InlineData("Acme  ", "Acme")]
	[InlineData("  ACME  ", "ACME")]
	[InlineData("  Ålesund AS  ", "Ålesund AS")]
	public void Create_WithSurroundingWhitespace_TrimsValue(string value, string expected)
	{
		var result = TenantName.Create(value);
		var tenantName = Assert.IsType<TenantName>(result.Value);
		Assert.Equal(expected, tenantName.Value);
	}

	[Fact]
	public void Create_WithIdenticalValues_ReturnsEqualTenantNames()
	{
		var tenant1 = Assert.IsType<TenantName>(TenantName.Create("acme").Value);
		var tenant2 = Assert.IsType<TenantName>(TenantName.Create("acme").Value);

		Assert.Equal(tenant1, tenant2);
		Assert.NotSame(tenant1, tenant2);
	}

	[Fact]
	public void Create_WithDifferentValues_ReturnsUnequalTenantNames()
	{
		var tenant1 = Assert.IsType<TenantName>(TenantName.Create("acme").Value);
		var tenant2 = Assert.IsType<TenantName>(TenantName.Create("Acme").Value);

		Assert.NotEqual(tenant1, tenant2);
	}

	[Theory]
	[InlineData(1)]
	[InlineData(101)]

	public void Create_WithInvalidTenantNameLength_ReturnsInvalidTenantName(int length)
	{
		//ARRANGE
		string name = new string('a', length);

		Assert.IsType<InvalidTenantName>(TenantName.Create(name).Value);
	}


	[Theory]
	[InlineData(2)]
	[InlineData(100)]
	public void Create_WithValidLength_ReturnsTenantName(int length)
	{
		string name = new string('a', length);
		Assert.IsType<TenantName>(TenantName.Create(name).Value);
	}
}
