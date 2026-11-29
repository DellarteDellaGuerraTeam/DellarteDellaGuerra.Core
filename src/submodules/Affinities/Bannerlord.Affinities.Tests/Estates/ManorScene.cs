using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.EstatesTests;

/// <summary>
/// The usual village for the estate tests: village "v1" is lorded over by the house "lord", and
/// the house "holder" is the one that holds land in it.
/// </summary>
public static class ManorScene
{
    public const string Lord = "lord";
    public const string LordHero = "lordH";
    public const string Holder = "holder";
    public const string HolderHero = "holderH";
    public const string Village = "v1";

    public static Rig Create(int holderGold = 0, int lordGold = 0)
    {
        var rig = new Rig();
        rig.World.AddHouse(Lord, LordHero, lordGold);
        rig.World.AddHouse(Holder, HolderHero, holderGold);
        rig.World.LordBySettlement[Village] = Lord;

        return rig;
    }

    public static Manor Lesser(string id, string? holderClanId, int rent = 3600, string village = Village) =>
        new(id, id, village, holderClanId, rent, IsDemesne: false);

    public static Manor Demesne(string id, string? holderClanId, int rent = 6000, string village = Village) =>
        new(id, id, village, holderClanId, rent, IsDemesne: true);
}
