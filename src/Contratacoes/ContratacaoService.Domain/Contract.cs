namespace ContratacaoService.Domain;

public class Contract
{
    public Guid Id { get; private set; }
    public Guid ProposalId { get; private set; }
    public DateTime ContractedAt { get; private set; }

    private Contract() {}

    private Contract(Guid id, Guid proposalId, DateTime contractedAt)
    {
        Id = id;
        ProposalId = proposalId;
        ContractedAt = contractedAt;
    }

    public static Contract Create(Guid proposalId)
        => new Contract(Guid.NewGuid(), proposalId, DateTime.UtcNow);
}

public interface IContractRepository
{
    Task AddAsync(Contract contract, CancellationToken ct = default);
    Task<Contract?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Contract?> GetByProposalIdAsync(Guid proposalId, CancellationToken ct = default);
    Task<IReadOnlyList<Contract>> ListAsync(CancellationToken ct = default);
}

public enum ExternalProposalStatus { EmAnalise, Aprovada, Rejeitada }

public interface IProposalStatusGateway
{
    Task<ExternalProposalStatus?> GetStatusAsync(Guid proposalId, CancellationToken ct = default);
}
