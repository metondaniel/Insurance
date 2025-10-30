using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ContratacaoService.Application;
using ContratacaoService.Domain;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using System.Linq;

class InMemoryContractRepo : IContractRepository
{
    private readonly Dictionary<Guid, Contract> _db = new();
    public Task AddAsync(Contract contract, CancellationToken ct = default)
    { _db[contract.Id] = contract; return Task.CompletedTask; }
    public Task<Contract?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(_db.TryGetValue(id, out var c) ? c : null);
    public Task<Contract?> GetByProposalIdAsync(Guid proposalId, CancellationToken ct = default)
        => Task.FromResult(_db.Values.FirstOrDefault(x => x.ProposalId == proposalId));
    public Task<IReadOnlyList<Contract>> ListAsync(CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<Contract>)_db.Values.ToList());
}

[TestClass]
public class HiringServiceTests
{
    [TestMethod]
    public async Task Hire_Should_Fail_When_Not_Approved()
    {
        var repo = new InMemoryContractRepo();
        var gw = new Mock<IProposalStatusGateway>();
        gw.Setup(g => g.GetStatusAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync(ExternalProposalStatus.EmAnalise);

        var svc = new HiringService(repo, gw.Object);
        var res = await svc.HireAsync(Guid.NewGuid());
        Assert.IsFalse(res.IsSuccess);
    }

    [TestMethod]
    public async Task Hire_Should_Create_When_Approved()
    {
        var repo = new InMemoryContractRepo();
        var gw = new Mock<IProposalStatusGateway>();
        gw.Setup(g => g.GetStatusAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync(ExternalProposalStatus.Aprovada);

        var svc = new HiringService(repo, gw.Object);
        var res = await svc.HireAsync(Guid.NewGuid());
        Assert.IsTrue(res.IsSuccess);
        Assert.IsNotNull(res.Value);
    }
}
