using DeskFlow.Migrations;

var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__deskflow");



if(string.IsNullOrWhiteSpace(connectionString))
{
	Console.Error.WriteLine("ConnectionStrings__deskflow is missing.");
	return 2;
}

var result = MigrationRunner.Run(connectionString);

if(!result.Successful)
{
	Console.Error.WriteLine(result.Error);
	return 1;
}

Console.WriteLine("Database migration completed successfully.");
return 0;
