namespace PropostaService.Domain;

public enum ProposalStatus
{
    EmAnalise = 0,
    Aprovada = 1,
    Rejeitada = 2
}

public class Proposal
{
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; }
    public string ProductCode { get; private set; }
    public decimal Premium { get; private set; }
    public ProposalStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Proposal() { }

    private Proposal(Guid id, string customerName, string productCode, decimal premium)
    {
        Id = id;
        CustomerName = customerName;
        ProductCode = productCode;
        Premium = premium;
        Status = ProposalStatus.EmAnalise;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public static Proposal Create(string customerName, string productCode, decimal premium)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("CustomerName is required.");
        if (string.IsNullOrWhiteSpace(productCode))
            throw new ArgumentException("ProductCode is required.");
        if (premium <= 0)
            throw new ArgumentException("Premium must be greater than zero.");

        return new Proposal(Guid.NewGuid(), customerName, productCode, premium);
    }

    public void ChangeStatus(ProposalStatus newStatus)
    {
        if (Status == newStatus) return;
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }
}
