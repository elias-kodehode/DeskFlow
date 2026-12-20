var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
	.WithImageTag("18")
	.WithDataVolume();

var database = postgres.AddDatabase("deskflow");

var migrations = builder
	.AddDotnetProject(
		"migrations",
		"../DeskFlow.Migrations/DeskFlow.Migrations.csproj")
	.WithReference(database)
	.WaitFor(database);


var web = builder
	.AddDotnetProject(
	"web",
	"../DeskFlow.Web/DeskFlow.Web.csproj")
	.WithReference(database)
	.WaitForCompletion(migrations);

builder.Build().Run();
