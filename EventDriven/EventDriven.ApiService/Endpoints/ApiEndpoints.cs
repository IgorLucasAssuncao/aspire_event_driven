using EventDrive.UnidadesService.DTOs;
using EventDriven.ApiService.Clients;
using EventDriven.Shared.DTOs;

namespace EventDriven.ApiService.Endpoints;

public static class ApiEndpoints
{
    public static void MapApiEndpoints(this WebApplication app)
    {
        var unidadesGroup = app.MapGroup("/api/unidades").WithName("Unidades");
        var produtosGroup = app.MapGroup("/api/produtos").WithName("Produtos");

        #region Unidades

        unidadesGroup.MapGet("/", ObterUnidades).WithName("ObterUnidades");
        unidadesGroup.MapPost("/", InserirUnidade).WithName("InserirUnidade");
        unidadesGroup.MapPost("/{id}/update", AtualizarUnidade).WithName("AtualizarUnidade");

        #endregion

        #region Produtos

        produtosGroup.MapGet("/", ObterProdutos).WithName("ObterProdutos");
        produtosGroup.MapPost("/{id}/precificar", Precificar).WithName("Precificar");
        produtosGroup.MapPost("/{id}/comprar", Comprar).WithName("Comprar");

        #endregion
    }

    #region Unidades Handlers

    private static async Task<IResult> ObterUnidades(UnidadesServiceClient client)
    {
        try
        {
            var unidades = await client.ObterUnidadesAsync();
            return Results.Ok(unidades);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }

    private static async Task<IResult> InserirUnidade(UnidadesServiceClient client, InserirUnidadeDTO dto)
    {
        try
        {
            var unidade = await client.InserirUnidadeAsync(dto);
            return Results.Created($"/api/unidades/{unidade.IdUnidade}", unidade);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }

    private static async Task<IResult> AtualizarUnidade(UnidadesServiceClient client, Guid id, EditarUnidadeDTO dto)
    {
        try
        {
            await client.AtualizarUnidadeAsync(id, dto);
            return Results.Ok();
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }

    #endregion

    #region Produtos Handlers

    private static async Task<IResult> ObterProdutos(ProdutosServiceClient client)
    {
        try
        {
            var produtos = await client.ObterProdutosAsync();
            return Results.Ok(produtos);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }

    private static async Task<IResult> Precificar(ProdutosServiceClient client, Guid id, PrecificarUnidadeDTO preco)
    {
        try
        {
            var produto = await client.PrecificarAsync(id, preco);
            return Results.Ok(produto);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }

    private static async Task<IResult> Comprar(ProdutosServiceClient client, Guid id)
    {
        try
        {
            var produto = await client.ComprarAsync(id);
            return Results.Ok(produto);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }

    #endregion
}
