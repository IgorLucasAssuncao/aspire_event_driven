using EventDrive.UnidadesService.Models;
using EventDriven.Shared;
using EventDriven.Shared.DTOs;
using System.Text.Json;
using static EventDriven.Shared.GlobalJsonOptions;
namespace EventDriven.ApiService.Clients;

public class ProdutosServiceClient
{
    private readonly HttpClient _httpClient;

    public ProdutosServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<UnidadePreco>> ObterProdutosAsync()
    {
        var response = await _httpClient.GetAsync("/api/produtos");
        var conteudo = "";
        if (!response.IsSuccessStatusCode)
        {
            conteudo = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erro ao obter produtos: {conteudo.Trim("\"")}");
        }
        conteudo = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<UnidadePreco>?>(conteudo, GlobalOptions) ?? new List<UnidadePreco>();
    }

    public async Task<UnidadePreco?> PrecificarAsync(Guid id, PrecificarUnidadeDTO Preco)
    {
        var response = await _httpClient.PostAsJsonAsync($"/api/produtos/{id}/precificar", Preco);
        var conteudo = "";
        if (!response.IsSuccessStatusCode)
        {
            conteudo = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erro ao precificar produto: {conteudo.Trim("\"")}");
        }
        conteudo = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<UnidadePreco>(conteudo, GlobalOptions);
    }

    public async Task<UnidadePreco?> ComprarAsync(Guid id)
    {
        var response = await _httpClient.PostAsJsonAsync($"/api/produtos/{id}/comprar", (object?)null);
        var conteudo = "";
        if (!response.IsSuccessStatusCode)
        {
            conteudo = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erro ao comprar produto: {conteudo.Trim("\"")}");
        }
        conteudo = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<UnidadePreco>(conteudo, GlobalOptions);
    }
}
