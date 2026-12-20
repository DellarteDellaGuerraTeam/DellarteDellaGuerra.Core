using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

/// <summary>
/// The by-lord lists are kept between changes and dropped only for the lords a change touches, so
/// each must still read as a fresh pass over all the indentures would, in the same order.
/// </summary>
public class IndentureRegistryByLordTests
{
    private readonly IndentureRegistry _registry = new(new SaveLine());

    private IEnumerable<string> RetainersOf(string lordClanId) =>
        _registry.GetByLord(lordClanId).Select(indenture => indenture.RetainerClanId);

    private IEnumerable<string> RetainersFromAll(string lordClanId) =>
        _registry.GetAll().Where(indenture => indenture.LordClanId == lordClanId)
            .Select(indenture => indenture.RetainerClanId);

    [Fact]
    public void GetByLord_TakesInANewRetainer_AfterTheLordsListWasRead()
    {
        _registry.Save(new Indenture("r1", "lord", 1000, 1f));
        _ = _registry.GetByLord("lord");

        _registry.Save(new Indenture("r2", "lord", 1000, 1f));

        Assert.Equal(new[] { "r1", "r2" }, RetainersOf("lord"));
    }

    [Fact]
    public void GetByLord_TakesInTheFirstRetainer_OfALordReadWhenHeHadNone()
    {
        Assert.Empty(_registry.GetByLord("lord"));

        _registry.Save(new Indenture("r1", "lord", 1000, 1f));

        Assert.Equal("r1", Assert.Single(_registry.GetByLord("lord")).RetainerClanId);
    }

    [Fact]
    public void GetByLord_MovesTheRetainer_WhenHeChangesLords()
    {
        _registry.Save(new Indenture("r1", "old-lord", 1000, 1f));
        _ = _registry.GetByLord("old-lord");
        _ = _registry.GetByLord("new-lord");

        _registry.Save(new Indenture("r1", "new-lord", 1000, 2f));

        Assert.Empty(_registry.GetByLord("old-lord"));
        Assert.Equal("r1", Assert.Single(_registry.GetByLord("new-lord")).RetainerClanId);
    }

    [Fact]
    public void GetByLord_GivesTheNewFee_WhenTheSameLordReRatesHisRetainer()
    {
        _registry.Save(new Indenture("r1", "lord", 1000, 1f));
        _ = _registry.GetByLord("lord");

        _registry.Save(new Indenture("r1", "lord", 2000, 1f));

        Assert.Equal(2000, Assert.Single(_registry.GetByLord("lord")).AnnualFee);
    }

    [Fact]
    public void GetByLord_DropsTheRetainer_WhenHisIndentureIsRemovedAfterTheListWasRead()
    {
        _registry.Save(new Indenture("r1", "lord", 1000, 1f));
        _registry.Save(new Indenture("r2", "lord", 1000, 1f));
        _ = _registry.GetByLord("lord");

        _registry.Remove("r1");

        Assert.Equal(new[] { "r2" }, RetainersOf("lord"));
    }

    [Fact]
    public void GetByLord_KeepsAListAlreadyHandedOut_Unchanged()
    {
        _registry.Save(new Indenture("r1", "lord", 1000, 1f));
        IReadOnlyList<Indenture> handedOut = _registry.GetByLord("lord");

        _registry.Save(new Indenture("r2", "lord", 1000, 1f));
        _registry.Remove("r1");

        Assert.Equal("r1", Assert.Single(handedOut).RetainerClanId);
    }

    [Fact]
    public void GetByLord_ForgetsTheOldIndentures_WhenASaveIsRead()
    {
        _registry.Save(new Indenture("r1", "lord", 1000, 1f));
        _ = _registry.GetByLord("lord");

        _registry.Read(new List<string> { "r9|lord|1000|1" });

        Assert.Equal(new[] { "r9" }, RetainersOf("lord"));
    }

    [Fact]
    public void GetByLord_ReadsAsAPassOverAllIndentures_InTheSameOrder_AfterManyChanges()
    {
        var random = new Random(7);
        string[] lords = { "lord1", "lord2", "lord3", "lord4" };

        for (int step = 0; step < 500; step++)
        {
            string retainerClanId = "r" + random.Next(40);

            if (random.Next(4) == 0)
            {
                _registry.Remove(retainerClanId);
            }
            else
            {
                _registry.Save(new Indenture(retainerClanId, lords[random.Next(lords.Length)], random.Next(5000), step));
            }

            string lordClanId = lords[random.Next(lords.Length)];

            Assert.Equal(RetainersFromAll(lordClanId), RetainersOf(lordClanId));
        }
    }

    [Fact]
    public void Revision_StillChanges_OnEverySaveAndRemove()
    {
        long start = _registry.Revision;

        _registry.Save(new Indenture("r1", "lord", 1000, 1f));
        _registry.Remove("r1");

        Assert.Equal(start + 2, _registry.Revision);
    }
}
