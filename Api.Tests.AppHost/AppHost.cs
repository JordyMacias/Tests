var builder = DistributedApplication.CreateBuilder(args);

builder
    .AddSqlServer("bdserver-tests")
    .WithLifetime(ContainerLifetime.Persistent)
    .AddDatabase("bd-tests");

await builder.Build().RunAsync();
