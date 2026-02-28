var builder = DistributedApplication.CreateBuilder(args);

var rabbitmq = builder.AddRabbitMQ("message-broker")
    .WithDataVolume(isReadOnly: false)
    .WithManagementPlugin();

var unidades = builder.AddProject<Projects.EventDriven_UnidadesService>("unidades-service")
    .WithReference(rabbitmq)
    .WaitFor(rabbitmq);

var produtos = builder.AddProject<Projects.EventDriven_ProdutosService>("produtos-service")
    .WithReference(rabbitmq)
    .WaitFor(rabbitmq);

var apiService = builder.AddProject<Projects.EventDriven_BFF>("apiservice")
    .WithReference(unidades)
    .WithReference(produtos)
    .WaitFor(unidades)
    .WaitFor(produtos);

builder.AddProject<Projects.EventDriven_Client>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
