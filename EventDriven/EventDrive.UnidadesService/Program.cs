using EventDrive.UnidadesService.Consumers;
using EventDrive.UnidadesService.Data;
using EventDrive.UnidadesService.Endpoints;
using EventDrive.UnidadesService.Models;
using EventDriven.Shared;
using EventDriven.UnidadesService.Endpoints;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

#region Services

builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.AddRabbitMQClient(connectionName: "message-broker");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("UnidadesDb"));
builder.Services.AddHostedService<ProdutosEventConsumer>();
builder.Services.AddScoped<IRabbitMqPublisher, RabbitMqPublisher>();

#endregion

var app = builder.Build();

#region Middleware

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

#endregion

#region Database Seed

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

#endregion

#region RabbitMQ Setup

var rabbitConn = app.Services.GetRequiredService<IConnection>();
using var channel = await rabbitConn.CreateChannelAsync();

await channel.QueueDeclareAsync(
    "Unidades",
    durable: true,
    exclusive: false,
    autoDelete: false);

await channel.QueueDeclareAsync(
    "Produtos",
    durable: true,
    exclusive: false,
    autoDelete: false);

#endregion

#region Endpoints

var group = app.MapGroup("/api/unidades").WithName("Unidades");

group.MapInserirUnidadeEndpoint();
group.MapAtualizarUnidadeEndpoint();
group.MapObterUnidadesEndpoint();

#endregion

app.Run();

