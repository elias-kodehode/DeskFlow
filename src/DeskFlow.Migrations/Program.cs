using System.Reflection;
using DbUp;
using Npgsql;

var password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");

if(string.IsNullOrWhiteSpace(password))
{
	Console.Error.WriteLine("POSTGRES_PASSWORD is missing.");
	return 2;
}
var connectionStringBuilder = new NpgsqlConnectionStringBuilder
{
	Host = "localhost",
	Port = 5432,
	Database = "deskflow",
	Username = "deskflow",
	Password = password
};

var connectionString = connectionStringBuilder.ConnectionString;

var upgrader = DeployChanges.To
	.PostgresqlDatabase(connectionString)
	.WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
	.WithTransactionPerScript()
	.LogToConsole()
	.Build();


var result = upgrader.PerformUpgrade();

if(!result.Successful)
{
	Console.Error.WriteLine(result.Error);
	return 1;
}

Console.WriteLine("Database migration completed successfully.");
return 0;
