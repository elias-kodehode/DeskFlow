using DeskFlow.Domain.Tenancy;
using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Domain.Tests.Tenancy;

public class TenantTests
{

	private static readonly TenantName ValidTenantName = Assert.IsType<TenantName>(TenantName.Create("test").Value);
	private static readonly Subdomain ValidSubdomain = Assert.IsType<Subdomain>(Subdomain.Create("test-tenant").Value);

	[Fact]
	public void Constructor_WithValidArguments_InitializesTenant()
	{
		//Act
		var tenant = new Tenant(ValidTenantName, ValidSubdomain);

		//ASSERT
		Assert.NotEqual(Guid.Empty, tenant.Id);
		Assert.Equal(ValidTenantName, tenant.Name);
		Assert.Equal(ValidSubdomain, tenant.Subdomain);
		Assert.True(tenant.IsActive);
		Assert.NotEqual(default(DateTimeOffset), tenant.CreatedAt);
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


	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void Rehydrate_WithExistingTenant_RestoresPersistedState(bool isActive)
	{
		//ARRANGE
		Guid id = Guid.CreateVersion7();
		TenantName name = ValidTenantName;
		Subdomain subdomain = ValidSubdomain;
		var createdAt = new DateTimeOffset(2024, 1, 1, 12, 0, 0, TimeSpan.Zero);
		var tenant = Tenant.Rehydrate(id, name, subdomain, isActive, createdAt);

		Assert.Equal(id, tenant.Id);
		Assert.Equal(name, tenant.Name);
		Assert.Equal(subdomain, tenant.Subdomain);
		Assert.Equal(isActive, tenant.IsActive);
		Assert.Equal(createdAt, tenant.CreatedAt);

	}


	[Fact]
	public void Rehydrate_WithEmptyId_ThrowsArgumentException()
	{
		var createdAt = new DateTimeOffset(2024, 1, 1, 12, 0, 0, TimeSpan.Zero);
		Assert.Throws<ArgumentException>("id", () =>
		{
			Tenant.Rehydrate(Guid.Empty, ValidTenantName, ValidSubdomain, true, createdAt);
		});
	}




	private static Tenant CreateValidTenant()
	{
		return new Tenant(ValidTenantName, ValidSubdomain);
	}
}
