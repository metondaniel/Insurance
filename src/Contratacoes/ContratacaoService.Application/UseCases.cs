using ContratacaoService.Domain;
using Shared.Abstractions;

namespace ContratacaoService.Application;

public class HiringService
{
    private readonly IContractRepository _repo;
    private readonly IProposalStatusGateway _gateway;

    public HiringService(IContractRepository repo, IProposalStatusGateway gateway)
    {
        _repo = repo;
        _gateway = gateway;
    }

    public async Task<Result<Contract>> HireAsync(Guid proposalId, CancellationToken ct = default)
    {
        // Idempotency: avoid duplicate contracts for same proposal
        var existing = await _repo.GetByProposalIdAsync(proposalId, ct);
        if (existing is not null)
            return Result<Contract>.Ok(existing);

        var status = await _gateway.GetStatusAsync(proposalId, ct);
        if (status is null) return Result<Contract>.Fail("Proposal not found.");
        if (status != ExternalProposalStatus.Aprovada)
            return Result<Contract>.Fail("Proposal is not approved.");

        var contract = Contract.Create(proposalId);
        await _repo.AddAsync(contract, ct);
        return Result<Contract>.Ok(contract);
    }

    public Task<Contract?> GetAsync(Guid id, CancellationToken ct = default) => _repo.GetByIdAsync(id, ct);
    public Task<IReadOnlyList<Contract>> ListAsync(CancellationToken ct = default) => _repo.ListAsync(ct);
}
