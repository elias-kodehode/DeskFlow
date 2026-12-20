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

	public async Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
	{
		await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);
		const string sql = """
			SELECT 
				id AS "Id",
				name AS "Name",
				subdomain AS "Subdomain",
				is_active AS "IsActive",
				created_at AS "CreatedAt"
			FROM tenants
			WHERE Id = @Id;
			""";

		var command = new CommandDefinition(
			commandText: sql,
			parameters: new { Id = id },
			cancellationToken: cancellationToken);

		var row = await connection.QuerySingleOrDefaultAsync<TenantRow>(command);

		return row is null ? null : MapToTenant(row);

	}

	public async Task<Tenant?> GetBySubdomainAsync(Subdomain subdomain, CancellationToken cancellationToken = default)
	{
		await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);
		const string sql = """
			SELECT 
				id AS "Id",
				name AS "Name",
				subdomain AS "Subdomain",
				is_active AS "IsActive",
				created_at AS "CreatedAt"
			FROM tenants
			WHERE subdomain = @Subdomain;
			""";

		var command = new CommandDefinition(
			commandText: sql,
			parameters: new { Subdomain = subdomain.Value },
			cancellationToken: cancellationToken);

		var row = await connection.QuerySingleOrDefaultAsync<TenantRow>(command);

		return row is null ? null : MapToTenant(row);

	}


	private static Tenant MapToTenant(TenantRow row)
	{
		var nameResult = TenantName.Create(row.Name);
		var subdomainResult = Subdomain.Create(row.Subdomain);
		return (nameResult, subdomainResult) switch
		{
			(TenantName name, Subdomain subdomain) => Tenant.Rehydrate(row.Id, name, subdomain, row.IsActive, row.CreatedAt),
			(InvalidTenantName error, _) => throw new InvalidOperationException($"Tenant {row.Id} has an invalid name: {error.Message}"),
			(_, InvalidSubdomain error) => throw new InvalidOperationException($"Tenant {row.Id} has an invalid subdomain: {error.Message}")
		};
	}
}
