using EventDrive.UnidadesService.Models;

namespace EventDrive.UnidadesService.DTOs;

public struct InserirUnidadeDTO
{
    public Guid IdUnidade { get; set; }
    public string Nome { get; set; }
}
