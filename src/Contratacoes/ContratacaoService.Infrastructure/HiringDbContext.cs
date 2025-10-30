using Microsoft.EntityFrameworkCore;
using ContratacaoService.Domain;

namespace ContratacaoService.Infrastructure;

public class HiringDbContext : DbContext
{
    public DbSet<Contract> Contracts => Set<Contract>();

    public HiringDbContext(DbContextOptions<HiringDbContext> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Contract>();
        e.HasKey(c => c.Id);
        e.HasIndex(c => c.ProposalId).IsUnique();
    }
}
