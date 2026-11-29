using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.RetainingTests;

/// <summary>Sets up houses of a given degree on a rig, the way the retaining tests need them.</summary>
public sealed class HouseBuilder
{
    private readonly Rig _rig;

    public HouseBuilder(Rig rig)
    {
        _rig = rig;
    }

    /// <summary>Adds a house headed by "{clanId}-head" and returns the head's id.</summary>
    public string House(string clanId, Dignity dignity)
    {
        string headId = clanId + "-head";
        _rig.World.AddHouse(clanId, headId);

        if (dignity >= Dignity.Baron)
        {
            _rig.World.PeerageByClan[clanId] = dignity;
        }
        else
        {
            _rig.StandingLadder.Place(headId, dignity, 0f);
        }

        return headId;
    }

    /// <summary>Records an indenture without any of the sealing rules.</summary>
    public void Retain(string retainerClanId, string lordClanId, int annualFee = 1000)
    {
        _rig.Indentures.Save(new Indenture(retainerClanId, lordClanId, annualFee, 0f));
    }
}
