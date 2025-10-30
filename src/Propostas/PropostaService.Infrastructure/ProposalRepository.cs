using Microsoft.EntityFrameworkCore;
using PropostaService.Domain;

namespace PropostaService.Infrastructure;

public class ProposalRepository : IProposalRepository
{
    private readonly ProposalDbContext _ctx;
    public ProposalRepository(ProposalDbContext ctx) => _ctx = ctx;

    public async Task AddAsync(Proposal proposal, CancellationToken ct = default)
    {
        _ctx.Proposals.Add(proposal);
        await _ctx.SaveChangesAsync(ct);
    }

    public Task<Proposal?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _ctx.Proposals.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Proposal>> ListAsync(CancellationToken ct = default) =>
        await _ctx.Proposals.OrderByDescending(p => p.CreatedAt).ToListAsync(ct);

    public async Task UpdateAsync(Proposal proposal, CancellationToken ct = default)
    {
        _ctx.Proposals.Update(proposal);
        await _ctx.SaveChangesAsync(ct);
    }
}
