using Dapper;
using DeskFlow.Domain.Tenancy;
using DeskFlow.Domain.Tenancy.Errors;
using DeskFlow.Domain.Tenancy.ValueObjects;
using DeskFlow.Infrastructure.Persistence;

namespace DeskFlow.Infrastructure.Tenancy;

public sealed class TenantRepository(DbConnectionFactory dbConnectionFactory) : ITenantRepository
{
	public async Task<AddTenantResult> AddAsync(Tenant tenant, CancellationToken cancellationToken = default)
	{
		await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

		const string sql = """
			INSERT INTO tenants
				(id, name,  subdomain, is_active, created_at)
			VALUES 
				(@Id, @Name, @Subdomain, @IsActive, @CreatedAt)
			ON CONFLICT (subdomain) DO NOTHING;
			""";

		var command = new CommandDefinition(
			commandText: sql,
			parameters: new
			{
				tenant.Id,
				Name = tenant.Name.Value,
				Subdomain = tenant.Subdomain.Value,
				tenant.IsActive,
				tenant.CreatedAt
			}, cancellationToken: cancellationToken);

		var affected = await connection.ExecuteAsync(command);

		return affected switch
		{
			1 => new TenantAdded(tenant.Id),
			0 => new SubdomainAlreadyTaken(tenant.Subdomain.Value),
			_ => throw new InvalidOperationException($"Unexpected number of affected rows: {affected}")
		};
	}

	public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
	{
		throw new NotImplementedException();
	}

	public Task<Tenant?> GetBySubdomainAsync(Subdomain subdomain, CancellationToken cancellationToken = default)
	{
		throw new NotImplementedException();
	}
}
