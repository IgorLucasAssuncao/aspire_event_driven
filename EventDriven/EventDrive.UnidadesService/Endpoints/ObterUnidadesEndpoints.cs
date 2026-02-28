using System.Text;
using System.Text.Json;
using EventDriven.Shared;
using EventDrive.UnidadesService.Data;
using EventDrive.UnidadesService.DTOs;
using EventDrive.UnidadesService.Models;
using RabbitMQ.Client;
using Microsoft.EntityFrameworkCore;

namespace EventDrive.UnidadesService.Endpoints;

public static class ObterUnidadesEndpoints
{
    public static void MapObterUnidadesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", ObterUnidades).WithName("ObterUnidades");
    }

    private static async Task<IResult> ObterUnidades(AppDbContext db)
    {
        var unidades = await db.Unidades.ToListAsync();
        return Results.Ok(unidades);
    }
}
