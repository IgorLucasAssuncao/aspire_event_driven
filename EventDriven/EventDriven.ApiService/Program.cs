using Microsoft.Extensions.Hosting;
using EventDriven.ApiService.Clients;
using EventDriven.ApiService.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

#region HttpClients

builder.Services.AddHttpClient<UnidadesServiceClient>(client =>
    client.BaseAddress = new Uri("https+http://unidades-service"));

builder.Services.AddHttpClient<ProdutosServiceClient>(client =>
    client.BaseAddress = new Uri("https+http://produtos-service"));

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});

#endregion

var app = builder.Build();

#region Middleware

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

#endregion

#region Endpoints

app.MapApiEndpoints();
app.MapDefaultEndpoints();

#endregion

app.Run();
