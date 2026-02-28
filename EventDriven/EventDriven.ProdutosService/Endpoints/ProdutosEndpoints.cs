using EventDrive.UnidadesService.Models;
using EventDriven.ProdutosService.Data;
using EventDriven.Shared;
using EventDriven.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace EventDriven.ProdutosService.Endpoints;

public static class ProdutosEndpoints
{
    public static void MapProdutosEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/produtos").WithName("Produtos");

        group.MapGet("/", ObterProdutos).WithName("ObterProdutos");
        group.MapPost("/{id}/precificar", Precificar).WithName("Precificar");
        group.MapPost("/{id}/comprar", Comprar).WithName("Comprar");
    }

    private static async Task<IResult> ObterProdutos(AppDbContext dbContext)
    {
        var unidades = await dbContext.Unidades.ToListAsync();
        return Results.Ok(unidades);
    }

    private static IResult Precificar(Guid id, PrecificarUnidadeDTO request,AppDbContext dbContext)
    {
        var unidade = dbContext.Unidades.Find(id);
        if (unidade == null)
            return Results.NotFound("Unidade não encontrada!");

        if (unidade.Status is not UnidadeStatus.NaoPrecificada and not UnidadeStatus.Disponivel)
            return Results.BadRequest("Unidade não está disponível para precificação.");

        unidade.Status = UnidadeStatus.Disponivel;
        unidade.Preco = request.Preco;
        dbContext.SaveChanges();
        return Results.Ok(unidade);
    }

    private static async Task<IResult> Comprar(
        Guid id,
        AppDbContext dbContext,
        IConnection rabbitConn)
    {
        var unidade = dbContext.Unidades.Find(id);
        if (unidade == null)
            return Results.NotFound();

        if (unidade.Status != UnidadeStatus.Disponivel)
            return Results.BadRequest("Unidade não está disponível para compra.");

        unidade.Status = UnidadeStatus.Vendida;
        dbContext.SaveChanges();

        await PublicarEventoVenda(rabbitConn, unidade);

        return Results.Ok(unidade);
    }

    private static async Task PublicarEventoVenda(IConnection rabbitConn, UnidadePreco unidade)
    {
        using var channel = await rabbitConn.CreateChannelAsync();

        var @event = new EventModel<Guid>
        {
            TipoEvento = TipoEvento.Update,
            CorrelationId = unidade.IdUnidade.ToString(),
            Data = unidade.IdUnidade
        };

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(@event));

        await channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: "Produtos",
            mandatory: true,
            body: body);
    }
}
