namespace PropostaService.Domain;

public interface IProposalRepository
{
    Task AddAsync(Proposal proposal, CancellationToken ct = default);
    Task<Proposal?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Proposal>> ListAsync(CancellationToken ct = default);
    Task UpdateAsync(Proposal proposal, CancellationToken ct = default);
}
