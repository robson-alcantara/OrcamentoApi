using Microsoft.EntityFrameworkCore;
using OrcamentoApi.Domain.Entities;
using OrcamentoApi.Infrastructure.Persistence.Configurations;

namespace OrcamentoApi.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Orcamento> Orcamentos => Set<Orcamento>();
    public DbSet<OrcamentoItem> OrcamentoItens => Set<OrcamentoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new OrcamentoConfiguration());
        modelBuilder.ApplyConfiguration(new OrcamentoItemConfiguration());
    }
}
