using Dapper;
using DeskFlow.Domain.Tenancy;
using DeskFlow.Domain.Tenancy.Errors;
using DeskFlow.Domain.Tenancy.ValueObjects;
using DeskFlow.Infrastructure.Persistence;
using DeskFlow.Infrastructure.Tenancy;
using DeskFlow.Infrastructure.Tests.Fixtures;

namespace DeskFlow.Infrastructure.Tests.Tenancy;

public sealed class TenantRepositoryTests : IClassFixture<PostgreSqlFixture>
{
	private readonly TenantRepository _repository;
	private readonly DbConnectionFactory _connectionFactory;

	public TenantRepositoryTests(PostgreSqlFixture fixture)
	{
		_connectionFactory = new DbConnectionFactory(fixture.DataSource);
		_repository = new TenantRepository(_connectionFactory);
	}

	[Fact]
	public async Task Database_CanOpen()
	{
		await using var connection = await _connectionFactory.OpenConnectionAsync(TestContext.Current.CancellationToken);
		Assert.Equal(System.Data.ConnectionState.Open, connection.State);
	}

	[Fact]
	public async Task AddAsync_WithValidTenant_ReturnsTenantAdded()
	{

		var tenant = CreateValidTenant();


		var result = await _repository.AddAsync(tenant, TestContext.Current.CancellationToken);

		var added = Assert.IsType<TenantAdded>(result.Value);
		Assert.Equal(tenant.Id, added.TenantId);
	}

	[Fact]
	public async Task AddAsync_WithValidTenant_PersistsTenant()
	{
		//ARRANGE
		var tenant = CreateValidTenant();
		var ct = TestContext.Current.CancellationToken;

		//ACT
		var result = await _repository.AddAsync(tenant, ct);

		//ASSERT
		await using var connection = await _connectionFactory.OpenConnectionAsync(ct);

		var count = await connection.ExecuteScalarAsync<long>(
			new CommandDefinition("SELECT COUNT(*) FROM tenants WHERE id = @Id",
			new { tenant.Id },
			cancellationToken: ct));

		Assert.Equal(1L, count);
	}

	[Fact]
	public async Task AddAsync_WithExistingSubdomain_ReturnsSubdomainAlreadyTaken()
	{
		//ARRANGE
		var ct = TestContext.Current.CancellationToken;
		var subdomain = $"tenant-{Guid.NewGuid():N}";
		var first = CreateValidTenant(subdomain);
		var second = CreateValidTenant(subdomain);
		var firstResult = await _repository.AddAsync(first, ct);
		Assert.IsType<TenantAdded>(firstResult.Value);

		//ACT
		var secondResult = await _repository.AddAsync(second, ct);

		//ASSERT
		var error = Assert.IsType<SubdomainAlreadyTaken>(secondResult.Value);
		Assert.Equal(subdomain, error.Subdomain);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task GetByIdAsync_WithExistingTenant_ReturnsTenant(bool isActive)
	{
		//ARRANGE
		var ct = TestContext.Current.CancellationToken;
		var tenant = CreateValidTenant();

		if(!isActive)
			tenant.Deactivate();

		var addResult = await _repository.AddAsync(tenant, ct);
		Assert.IsType<TenantAdded>(addResult.Value);

		//ACT
		var retrievedTenant = await _repository.GetByIdAsync(tenant.Id, ct);

		Assert.NotNull(retrievedTenant);
		Assert.Equal(tenant.Id, retrievedTenant.Id);
		Assert.Equal(tenant.Name, retrievedTenant.Name);
		Assert.Equal(tenant.Subdomain, retrievedTenant.Subdomain);
		Assert.Equal(isActive, retrievedTenant.IsActive);
	}

	[Fact]
	public async Task GetBySubdomainAsync_WithExistingTenant_ReturnsTenant()
	{
		var ct = TestContext.Current.CancellationToken;
		var tenant = CreateValidTenant();

		var addResult = await _repository.AddAsync(tenant, ct);
		Assert.IsType<TenantAdded>(addResult.Value);

		var retrievedTenant = await _repository.GetBySubdomainAsync(tenant.Subdomain, ct);

		Assert.NotNull(retrievedTenant);
		Assert.Equal(tenant.Id, retrievedTenant.Id);
		Assert.Equal(tenant.Name, retrievedTenant.Name);
		Assert.Equal(tenant.Subdomain, retrievedTenant.Subdomain);
		Assert.Equal(tenant.IsActive, retrievedTenant.IsActive);
	}

	[Fact]
	public async Task GetBySubdomainAsync_WithNonExistingTenant_ReturnsNull()
	{
		var ct = TestContext.Current.CancellationToken;

		var subdomain = Assert.IsType<Subdomain>(Subdomain.Create("non-existing").Value);
		var result = await _repository.GetBySubdomainAsync(subdomain, ct);
		Assert.Null(result);
	}

	[Fact]
	public async Task GetBySubdomainAsync_WithMultipleTenants_ReturnsCorrectTenant()
	{
		var ct = TestContext.Current.CancellationToken;

		var firstTenant = CreateValidTenant();
		var secondTenant = CreateValidTenant();


		var firstResult = await _repository.AddAsync(firstTenant, ct);
		var secondResult = await _repository.AddAsync(secondTenant, ct);
		Assert.IsType<TenantAdded>(firstResult.Value);
		Assert.IsType<TenantAdded>(secondResult.Value);

		var tenant = Assert.IsType<Tenant>(await _repository.GetBySubdomainAsync(secondTenant.Subdomain, ct));

		Assert.Equal(secondTenant.Id, tenant.Id);
		Assert.Equal(secondTenant.Subdomain, tenant.Subdomain);
		Assert.NotEqual(firstTenant.Id, tenant.Id);

	}

	[Fact]
	public async Task GetByIdAsync_WithNonExistingTenant_ReturnsNull()
	{

		var tenant = await _repository.GetByIdAsync(Guid.CreateVersion7(), TestContext.Current.CancellationToken);
		Assert.Null(tenant);
	}

	private static Tenant CreateValidTenant(string? subdomain = null)
	{
		var name = Assert.IsType<TenantName>(TenantName.Create("Test Tenant").Value);
		var value = subdomain ?? $"tenant-{Guid.NewGuid():N}";
		var validSubdomain = Assert.IsType<Subdomain>(Subdomain.Create(value).Value);

		return new Tenant(name, validSubdomain);
	}
}
