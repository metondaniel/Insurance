using Microsoft.VisualStudio.TestTools.UnitTesting;
using PropostaService.Application;
using PropostaService.Domain;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using System;
using System.Linq;

class InMemoryRepo : IProposalRepository
{
    private readonly Dictionary<Guid, Proposal> _db = new();
    public Task AddAsync(Proposal proposal, CancellationToken ct = default)
    { _db[proposal.Id] = proposal; return Task.CompletedTask; }
    public Task<Proposal?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(_db.TryGetValue(id, out var p) ? p : null);
    public Task<IReadOnlyList<Proposal>> ListAsync(CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<Proposal>)_db.Values.ToList());
    public Task UpdateAsync(Proposal proposal, CancellationToken ct = default)
    { _db[proposal.Id] = proposal; return Task.CompletedTask; }
}

[TestClass]
public class ProposalServiceTests
{
    [TestMethod]
    public async Task Create_Should_Start_As_EmAnalise()
    {
        var svc = new ProposalService(new InMemoryRepo());
        var res = await svc.CreateAsync("Alice", "AUTO-123", 100m);
        Assert.IsTrue(res.IsSuccess);
        Assert.AreEqual(ProposalStatus.EmAnalise, res.Value!.Status);
    }

    [TestMethod]
    public async Task ChangeStatus_Should_Update_Status()
    {
        var repo = new InMemoryRepo();
        var svc = new ProposalService(repo);
        var created = await svc.CreateAsync("Bob", "VIDA-321", 200m);
        var id = created.Value!.Id;
        var change = await svc.ChangeStatusAsync(id, ProposalStatus.Aprovada);
        Assert.IsTrue(change.IsSuccess);
        var fetched = await svc.GetAsync(id);
        Assert.AreEqual(ProposalStatus.Aprovada, fetched!.Status);
    }
}
