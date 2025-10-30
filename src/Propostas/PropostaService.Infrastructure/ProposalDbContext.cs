using Microsoft.EntityFrameworkCore;
using PropostaService.Domain;

namespace PropostaService.Infrastructure;

public class ProposalDbContext : DbContext
{
    public DbSet<Proposal> Proposals => Set<Proposal>();

    public ProposalDbContext(DbContextOptions<ProposalDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Proposal>();
        e.HasKey(p => p.Id);
        e.Property(p => p.CustomerName).HasMaxLength(200).IsRequired();
        e.Property(p => p.ProductCode).HasMaxLength(50).IsRequired();
        e.Property(p => p.Premium).HasPrecision(18,2);
        e.Property(p => p.Status).HasConversion<int>();
        e.HasIndex(p => p.Status);
    }
}
