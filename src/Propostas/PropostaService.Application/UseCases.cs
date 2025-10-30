using PropostaService.Domain;
using Shared.Abstractions;

namespace PropostaService.Application;

public class ProposalService
{
    private readonly IProposalRepository _repo;

    public ProposalService(IProposalRepository repo) => _repo = repo;

    public async Task<Result<Proposal>> CreateAsync(string customerName, string productCode, decimal premium, CancellationToken ct = default)
    {
        try
        {
            var p = Proposal.Create(customerName, productCode, premium);
            await _repo.AddAsync(p, ct);
            return Result<Proposal>.Ok(p);
        }
        catch (Exception ex)
        {
            return Result<Proposal>.Fail(ex.Message);
        }
    }

    public Task<Proposal?> GetAsync(Guid id, CancellationToken ct = default) => _repo.GetByIdAsync(id, ct);

    public Task<IReadOnlyList<Proposal>> ListAsync(CancellationToken ct = default) => _repo.ListAsync(ct);

    public async Task<Result> ChangeStatusAsync(Guid id, ProposalStatus status, CancellationToken ct = default)
    {
        var p = await _repo.GetByIdAsync(id, ct);
        if (p is null) return Result.Fail("Proposal not found.");
        p.ChangeStatus(status);
        await _repo.UpdateAsync(p, ct);
        return Result.Ok();
    }
}
