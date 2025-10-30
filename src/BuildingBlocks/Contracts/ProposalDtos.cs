using System.Text.Json.Serialization;

namespace Contracts;

public enum ProposalStatusDto
{
    EmAnalise = 0,
    Aprovada = 1,
    Rejeitada = 2
}

public record CreateProposalRequest(string CustomerName, string ProductCode, decimal Premium);
public record ProposalDto(Guid Id, string CustomerName, string ProductCode, decimal Premium,
    ProposalStatusDto Status, DateTime CreatedAt, DateTime UpdatedAt);
public record ChangeStatusRequest(ProposalStatusDto Status);
public record ProposalStatusResponse(Guid ProposalId, ProposalStatusDto Status);

public record CreateContractRequest(Guid ProposalId);
public record ContractDto(Guid Id, Guid ProposalId, DateTime ContractedAt);
