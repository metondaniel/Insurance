using Microsoft.EntityFrameworkCore;
using ContratacaoService.Domain;

namespace ContratacaoService.Infrastructure;

public class ContractRepository : IContractRepository
{
    private readonly HiringDbContext _ctx;
    public ContractRepository(HiringDbContext ctx) => _ctx = ctx;

    public async Task AddAsync(Contract contract, CancellationToken ct = default)
    {
        _ctx.Contracts.Add(contract);
        await _ctx.SaveChangesAsync(ct);
    }

    public Task<Contract?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _ctx.Contracts.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<Contract?> GetByProposalIdAsync(Guid proposalId, CancellationToken ct = default) =>
        _ctx.Contracts.FirstOrDefaultAsync(c => c.ProposalId == proposalId, ct);

    public async Task<IReadOnlyList<Contract>> ListAsync(CancellationToken ct = default) =>
        await _ctx.Contracts.OrderByDescending(c => c.ContractedAt).ToListAsync(ct);
}
