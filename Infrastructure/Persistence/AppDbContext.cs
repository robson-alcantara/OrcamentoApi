using Microsoft.EntityFrameworkCore;
using OrcamentoApi.Domain.Entities;
using OrcamentoApi.Infrastructure.Persistence.Configurations;

namespace OrcamentoApi.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<BudgetItem> BudgetItems => Set<BudgetItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new BudgetConfiguration());
        modelBuilder.ApplyConfiguration(new BudgetItemConfiguration());
    }
}
