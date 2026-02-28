using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using EventDriven.ProdutosService.Data;
using EventDriven.ProdutosService.Endpoints;
using EventDriven.ProdutosService.Consumers;

var builder = WebApplication.CreateBuilder(args);

#region Services

builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.AddRabbitMQClient(connectionName: "message-broker");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("UnidadesDb"));
builder.Services.AddHostedService<UnidadesEventConsumer>();

#endregion

var app = builder.Build();

#region Middleware

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

#endregion

#region RabbitMQ Setup

var rabbitConn = app.Services.GetRequiredService<IConnection>();
using var channel = await rabbitConn.CreateChannelAsync();

await channel.QueueDeclareAsync(
    "Unidades",
    durable: true,
    exclusive: false,
    autoDelete: false);

#endregion

#region Endpoints

app.MapProdutosEndpoints();

#endregion

app.Run();
