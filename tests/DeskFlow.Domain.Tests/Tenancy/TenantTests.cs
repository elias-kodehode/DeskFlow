using DeskFlow.Domain.Tenancy;
using DeskFlow.Domain.Tenancy.Errors;

namespace DeskFlow.Domain.Tests.Tenancy;

public class TenantTests
{

	private const string ValidName = "Test tenant";
	private const string ValidSubdomain = "test-tenant";

	[Fact]
	public void Create_WithValidArguments_ReturnsTenant()
	{
		//ACT
		var result = Tenant.Create(ValidName, ValidSubdomain);

		var tenant = result switch
		{
			Tenant t => t,
			InvalidTenantName or InvalidSubdomain => null
		};

		//ASSERT
		Assert.NotNull(tenant);
		Assert.NotEqual(Guid.Empty, tenant.Id);
		Assert.Equal(ValidName, tenant.Name);
		Assert.Equal(ValidSubdomain, tenant.Subdomain);
		Assert.True(tenant.IsActive);
	}


	[Theory]
	[InlineData("")]
	[InlineData(" ")]
	[InlineData("   ")]
	[InlineData("A")]
	public void Create_WithInvalidName_ReturnsInvalidTenantName(string name)
	{
		//ACT
		var result = Tenant.Create(name, ValidSubdomain);

		//ASSERT
		Assert.True(result is InvalidTenantName);
	}

	[Theory]
	[InlineData("")]
	[InlineData(" ")]
	[InlineData("   ")]
	[InlineData("A")]
	[InlineData("AB")]
	public void Create_WithInvalidSubdomain_ReturnsInvalidSubdomain(string subdomain)
	{
		//ACT
		var result = Tenant.Create(ValidName, subdomain);

		//ASSERT
		Assert.True(result is InvalidSubdomain);
	}

	[Theory]
	[InlineData(2)]
	[InlineData(100)]
	public void Create_WithValidNameLength_ReturnsTenant(int length)
	{
		//ARRANGE
		string name = new string('a', length);

		//ACT
		var result = Tenant.Create(name, ValidSubdomain);

		//ASSERT
		Assert.True(result is Tenant);
	}

	[Theory]
	[InlineData(1)]
	[InlineData(101)]
	public void Create_WithInvalidNameLength_ReturnsInvalidTenantName(int length)
	{
		//ARRANGE
		string name = new string('a', length);

		//ACT
		var result = Tenant.Create(name, ValidSubdomain);

		//ASSERT
		Assert.True(result is InvalidTenantName);
	}

	[Theory]
	[InlineData(3)]
	[InlineData(63)]
	public void Create_WithValidSubdomainLength_ReturnsTenant(int length)
	{
		//ARRANGE
		string subdomain = new string('a', length);

		//ACT
		var result = Tenant.Create(ValidName, subdomain);

		//ASSERT
		Assert.True(result is Tenant);
	}

	[Theory]
	[InlineData(2)]
	[InlineData(64)]
	public void Create_WithInvalidSubdomainLength_ReturnsInvalidSubdomain(int length)
	{
		//ARRANGE
		string subdomain = new string('a', length);

		//ACT
		var result = Tenant.Create(ValidName, subdomain);

		//ASSERT
		Assert.True(result is InvalidSubdomain);
	}

	[Fact]
	public void Deactivate_WhenTenantIsActive_SetsIsActiveToFalse()
	{
		//ARRANGE
		var tenant = CreateValidTenant();

		//ACT
		tenant.Deactivate();

		//ASSERT
		Assert.False(tenant.IsActive);
	}

	[Fact]
	public void Deactivate_WhenTenantIsAlreadyInactive_RemainsInactive()
	{
		//ARRANGE
		var tenant = CreateValidTenant();
		tenant.Deactivate();

		//ACT
		tenant.Deactivate();

		//ASSERT
		Assert.False(tenant.IsActive);
	}

	private static Tenant CreateValidTenant()
	{
		var result = Tenant.Create(ValidName, ValidSubdomain);
		return result switch
		{
			Tenant t => t,
			InvalidSubdomain or InvalidTenantName => throw new InvalidOperationException("Unexpected result.")
		};
	}
}
