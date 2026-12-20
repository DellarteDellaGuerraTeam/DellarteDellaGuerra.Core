using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

/// <summary>
/// The by-holder lists are kept between changes and dropped only for the holders a change
/// touches, so each must still read as a fresh pass over all the offices would, in the same order.
/// </summary>
public class OfficeRegistryByHolderTests
{
    private readonly OfficeRegistry _registry = new(new SaveLine());

    private IEnumerable<string> HeldBy(string clanId) => _registry.HeldBy(clanId).Select(office => office.Id);

    private IEnumerable<string> HeldFromAll(string clanId) =>
        _registry.GetAll().Where(office => office.HolderClanId == clanId).Select(office => office.Id);

    [Fact]
    public void HeldBy_TakesInAnAppointment_AfterTheHoldersListWasRead()
    {
        _registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "a"));
        _ = _registry.HeldBy("a");

        _registry.Save(new Office("o2", OfficeKind.Bailiff, "v1", "york", "a"));

        Assert.Equal(new[] { "o1", "o2" }, HeldBy("a"));
    }

    [Fact]
    public void HeldBy_MovesTheOffice_WhenItChangesHands()
    {
        _registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "a"));
        _ = _registry.HeldBy("a");
        _ = _registry.HeldBy("b");

        _registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "b"));

        Assert.Empty(_registry.HeldBy("a"));
        Assert.Equal(new[] { "o1" }, HeldBy("b"));
    }

    [Fact]
    public void HeldBy_DropsTheOffice_WhenItIsVacated()
    {
        _registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "a"));
        _ = _registry.HeldBy("a");

        _registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york"));

        Assert.Empty(_registry.HeldBy("a"));
    }

    [Fact]
    public void HeldBy_GivesTheOfficeAsLastSaved_WhenItIsSavedAgainWithTheSameHolder()
    {
        _registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "a", "crown", 1f, 10f));
        _ = _registry.HeldBy("a");

        _registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "a", "crown", 1f, 99f));

        Assert.Equal(99f, Assert.Single(_registry.HeldBy("a")).TermEndsDay);
    }

    [Fact]
    public void HeldBy_DropsTheOffice_WhenItIsRemoved()
    {
        _registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "a"));
        _ = _registry.HeldBy("a");

        _registry.Remove("o1");

        Assert.Empty(_registry.HeldBy("a"));
    }

    [Fact]
    public void HeldBy_ForgetsTheOldOffices_WhenASaveIsRead()
    {
        _registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "a"));
        _ = _registry.HeldBy("a");
        var restored = new OfficeRegistry(new SaveLine());
        restored.Save(new Office("o9", OfficeKind.Bailiff, "v1", "kent", "a"));

        _registry.Read(restored.Write());

        Assert.Equal(new[] { "o9" }, HeldBy("a"));
    }

    [Fact]
    public void HeldBy_HandsOutAFreshList_SoThatChangingItLeavesTheRegistryAlone()
    {
        _registry.Save(new Office("o1", OfficeKind.Sheriff, "s1", "york", "a"));
        var handedOut = (List<Office>)_registry.HeldBy("a");

        handedOut.Clear();

        Assert.Equal(new[] { "o1" }, HeldBy("a"));
    }

    [Fact]
    public void HeldBy_ReadsAsAPassOverAllOffices_InTheSameOrder_AfterManyChanges()
    {
        var random = new Random(11);
        string?[] holders = { "a", "b", "c", null };

        for (int step = 0; step < 500; step++)
        {
            string officeId = "o" + random.Next(30);

            if (random.Next(5) == 0)
            {
                _registry.Remove(officeId);
            }
            else
            {
                _registry.Save(new Office(
                    officeId, OfficeKind.Bailiff, "v1", "york", holders[random.Next(holders.Length)], null, step));
            }

            string clanId = holders[random.Next(holders.Length - 1)]!;

            Assert.Equal(HeldFromAll(clanId), HeldBy(clanId));
        }
    }
}
