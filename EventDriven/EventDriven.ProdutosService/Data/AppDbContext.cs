using EventDrive.UnidadesService.Models;
using Microsoft.EntityFrameworkCore;

namespace EventDriven.ProdutosService.Data;

public class AppDbContext : DbContext
{
    public DbSet<UnidadePreco> Unidades { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
}
