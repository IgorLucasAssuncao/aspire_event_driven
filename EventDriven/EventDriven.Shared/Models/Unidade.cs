using System.ComponentModel.DataAnnotations;
using EventDrive.UnidadesService.Models;

namespace EventDrive.UnidadesService.Models;

public class Unidade
{
    [Key]
    public Guid IdUnidade { get; set; }
    public string? Nome { get; set; }
    public UnidadeStatus Status { get; set; }
}

public class UnidadePreco : Unidade
{
    public decimal Preco { get; set; }

}