using Microsoft.EntityFrameworkCore;
using EventDrive.UnidadesService.Models;

namespace EventDrive.UnidadesService.Data;

public class AppDbContext : DbContext
{
    public DbSet<Unidade> Unidades { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Unidade>().HasData(
            new Unidade { IdUnidade = Guid.NewGuid(), Nome = "Primeira Unidade", Status = UnidadeStatus.Disponivel },
            new Unidade { IdUnidade = Guid.NewGuid(), Nome = "Segunda Unidade", Status = UnidadeStatus.Vendida },
            new Unidade { IdUnidade = Guid.NewGuid(), Nome = "Terceira Unidade", Status = UnidadeStatus.Disponivel }
        );
    }
}
