using EventDrive.UnidadesService.Data;
using EventDrive.UnidadesService.DTOs;
using EventDrive.UnidadesService.Models;
using EventDriven.Shared;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace EventDriven.UnidadesService.Endpoints
{
    public static class AtualizarUnidadeEndpoint
    {
        public static void MapAtualizarUnidadeEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/{id}/update", AtualizarUnidade).WithName("AtualizarUnidade");
        }

        private static async Task<IResult> AtualizarUnidade(
            AppDbContext db,
            IRabbitMqPublisher rabbitMqPublisher,
            Guid id,
            EditarUnidadeDTO unidadeDto)
        {
            var unidade = await db.Unidades.FindAsync(id);
            if (unidade == null)
                return Results.NotFound();

            if (unidade.Status == UnidadeStatus.Vendida)
                return Results.BadRequest("Unidade já vendida, não pode ser editada.");

            unidade.Nome = unidadeDto.Nome;
            await db.SaveChangesAsync();

            await rabbitMqPublisher.PublicarEvento(TipoEvento.Update, unidade.IdUnidade.ToString(), "Unidades",unidade);

            return Results.NoContent();
        }
    }
}
