using System.Net.Http.Json;
using ContratacaoService.Domain;

namespace ContratacaoService.Infrastructure;

public class ProposalStatusHttpGateway : IProposalStatusGateway
{
    private readonly HttpClient _http;

    private record StatusResponse(Guid ProposalId, string Status);

    public ProposalStatusHttpGateway(HttpClient http) => _http = http;

    public async Task<ExternalProposalStatus?> GetStatusAsync(Guid proposalId, CancellationToken ct = default)
    {
        try
        {
            var resp = await _http.GetFromJsonAsync<StatusResponse>($"/propostas/{proposalId}/status", cancellationToken: ct);
            if (resp is null) return null;
            if (Enum.TryParse<ExternalProposalStatus>(resp.Status, ignoreCase: true, out var parsed))
                return parsed;
            return null;
        }
        catch
        {
            return null;
        }
    }
}
