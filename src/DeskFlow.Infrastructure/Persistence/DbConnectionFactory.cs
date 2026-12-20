using Npgsql;

namespace DeskFlow.Infrastructure.Persistence;

public sealed class DbConnectionFactory(NpgsqlDataSource dataSource)
{
	public ValueTask<NpgsqlConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
	{
		return dataSource.OpenConnectionAsync(cancellationToken);
	}
}
