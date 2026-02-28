using System.Text;
using System.Text.Json;
using EventDriven.Shared;
using EventDrive.UnidadesService.Data;
using EventDrive.UnidadesService.DTOs;
using EventDrive.UnidadesService.Models;
using RabbitMQ.Client;
using Microsoft.EntityFrameworkCore;

namespace EventDrive.UnidadesService.Endpoints;

public static class InserirUnidadesEndpoint
{
    public static void MapInserirUnidadeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", InserirUnidade).WithName("InserirUnidade");
    }

    private static async Task<IResult> InserirUnidade(
        AppDbContext db,
        IRabbitMqPublisher rabbitMqPublisher,
        InserirUnidadeDTO unidade)
    {
        var unidadeInserir = new Unidade
        {
            IdUnidade = Guid.NewGuid(),
            Nome = unidade.Nome,
            Status = UnidadeStatus.Disponivel
        };

        db.Unidades.Add(unidadeInserir);
        await db.SaveChangesAsync();

        await rabbitMqPublisher.PublicarEvento(TipoEvento.Insert, unidade.IdUnidade.ToString(), "Unidades", unidadeInserir);

        return Results.Created($"/unidades/{unidadeInserir.IdUnidade}", unidadeInserir);
    }
}
