using DeskFlow.Application.Tenancy;
using DeskFlow.Domain.Tenancy;
using DeskFlow.Domain.Tenancy.ValueObjects;

namespace DeskFlow.Application.Tests.Tenancy;

public sealed class TenantContextTests
{
	[Fact]
	public void IsResolved_WhenTenantNotSet_ReturnsFalse()
	{
		TenantContext ctx = new();
		Assert.False(ctx.IsResolved);
	}

	[Fact]
	public void TenantId_WhenTenantNotSet_ThrowsInvalidOperationException()
	{
		TenantContext ctx = new();

		Assert.Throws<InvalidOperationException>(() => ctx.TenantId);
	}

	[Fact]
	public void SetTenant_WhenAlreadyResolved_ThrowsInvalidOperationException()
	{
		TenantContext ctx = new();

		var tenant = CreateValidTenant();
		ctx.SetTenant(tenant);

		Assert.Equal(tenant.Id, ctx.TenantId);
		Assert.True(ctx.IsResolved);
		Assert.Throws<InvalidOperationException>(() => ctx.SetTenant(tenant));
	}

	[Fact]
	public void SetTenant_WithDifferentTenant_PreservesOriginalTenant()
	{
		//ARRANGE
		var firstTenant = CreateValidTenant("Acme AS", "acme");
		var secondTenant = CreateValidTenant("Nordic AS", "nordic");
		var ctx = new TenantContext();

		ctx.SetTenant(firstTenant);

		//ACT
		Assert.Throws<InvalidOperationException>(() => ctx.SetTenant(secondTenant));

		//ASSERT
		Assert.True(ctx.IsResolved);
		Assert.Equal(firstTenant.Id, ctx.TenantId);
		Assert.Equal(firstTenant.Name, ctx.Name);
		Assert.Equal(firstTenant.Subdomain, ctx.Subdomain);
	}

	[Fact]
	public void SetTenant_ToNull_ThrowsArgumentNullException()
	{
		var ctx = new TenantContext();
		Assert.Throws<ArgumentNullException>(() => ctx.SetTenant(null!));
	}

	[Fact]
	public void Name_WhenTenantNotSet_ThrowsInvalidOperationException()
	{
		var ctx = new TenantContext();

		Assert.Throws<InvalidOperationException>(() => ctx.Name);
	}

	[Fact]
	public void Subdomain_WhenTenantNotSet_ThrowsInvalidOperationException()
	{
		var ctx = new TenantContext();

		Assert.Throws<InvalidOperationException>(() => ctx.Subdomain);
	}

	[Fact]
	public void SetTenant_WithValidTenant_ExposesTenantProperties()
	{
		var ctx = new TenantContext();
		var tenant = CreateValidTenant();

		ctx.SetTenant(tenant);

		Assert.True(ctx.IsResolved);
		Assert.Equal(tenant.Id, ctx.TenantId);
		Assert.Equal(tenant.Name, ctx.Name);
		Assert.Equal(tenant.Subdomain, ctx.Subdomain);
	}

	private static Tenant CreateValidTenant(string name = "Test Tenant", string subdomain = "test-tenant")
	{
		var tenantName = Assert.IsType<TenantName>(TenantName.Create(name).Value);
		var tenantSubdomain = Assert.IsType<Subdomain>(Subdomain.Create(subdomain).Value);

		return new Tenant(tenantName, tenantSubdomain);
	}
}
