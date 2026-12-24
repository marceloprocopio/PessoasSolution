using Microsoft.EntityFrameworkCore;
using Pessoas.Domain.Entities;
using Pessoas.Infrastructure.Persistence.Configurations;

namespace Pessoas.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Pessoa> Pessoas => Set<Pessoa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new PessoaConfiguration());
    }
}
