using EventDrive.UnidadesService.DTOs;
using EventDrive.UnidadesService.Models;
using System.Text.Json;
using static EventDriven.Shared.GlobalJsonOptions;

namespace EventDriven.ApiService.Clients;

public class UnidadesServiceClient
{
    private readonly HttpClient _httpClient;

    public UnidadesServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Unidade>> ObterUnidadesAsync()
    {
        var response = await _httpClient.GetAsync("/api/unidades");
        var conteudo = "";
        if (!response.IsSuccessStatusCode)
        {
            conteudo = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erro ao obter unidades: {conteudo.Trim("\"")}");
        }
        conteudo = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<Unidade>?>(conteudo, GlobalOptions) ?? new List<Unidade>();
    }

    public async Task<Unidade?> InserirUnidadeAsync(InserirUnidadeDTO dto)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/unidades", dto);
        var conteudo = "";
        if (!response.IsSuccessStatusCode)
        {
            conteudo = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erro ao inserir unidade: {conteudo.Trim("\"")}");
        }
        conteudo = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<Unidade>(conteudo, GlobalOptions);
    }

    public async Task AtualizarUnidadeAsync(Guid id, EditarUnidadeDTO dto)
    {
        var response = await _httpClient.PostAsJsonAsync($"/api/unidades/{id}/update", dto);

        if(!response.IsSuccessStatusCode)
        {
            var conteudo = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erro ao atualizar unidade: {conteudo.Trim("\"")}");
        }
    }
}
