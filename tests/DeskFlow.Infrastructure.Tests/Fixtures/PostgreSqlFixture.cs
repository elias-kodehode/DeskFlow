using DeskFlow.Migrations;
using Npgsql;
using Testcontainers.PostgreSql;

namespace DeskFlow.Infrastructure.Tests.Fixtures;

public sealed class PostgreSqlFixture : IAsyncLifetime
{
	private readonly PostgreSqlContainer _container =
		new PostgreSqlBuilder("postgres:18")
		.WithDatabase("deskflow_tests")
		.WithUsername("postgres")
		.WithPassword("postgres")
		.Build();

	public string ConnectionString => _container.GetConnectionString();

	public NpgsqlDataSource DataSource { get; private set; } = null!;

	public async ValueTask InitializeAsync()
	{
		await _container.StartAsync();
		var result = MigrationRunner.Run(ConnectionString);

		if(!result.Successful)
		{
			throw new InvalidOperationException("Failed to initialize the test database", result.Error);
		}

		this.DataSource = NpgsqlDataSource.Create(ConnectionString);
	}

	public async ValueTask DisposeAsync()
	{
		if(DataSource is not null)
			await DataSource.DisposeAsync();
		await _container.DisposeAsync();
	}
}
