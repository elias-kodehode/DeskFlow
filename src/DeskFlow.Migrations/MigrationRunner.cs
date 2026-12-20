using DbUp;
using DbUp.Engine;

namespace DeskFlow.Migrations;

public static class MigrationRunner
{
	public static DatabaseUpgradeResult Run(string connectionString)
	{
		var upgrader = DeployChanges.To
			.PostgresqlDatabase(connectionString)
			.WithScriptsEmbeddedInAssembly(typeof(MigrationRunner).Assembly)
			.WithTransactionPerScript()
			.LogToConsole()
			.Build();


		return upgrader.PerformUpgrade();

	}
}
