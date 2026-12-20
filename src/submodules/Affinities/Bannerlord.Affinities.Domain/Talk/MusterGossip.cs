using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>
/// The talk of the shire hears of every muster called: the lord, and the house his men ride
/// against when he calls them out for a private war. It is talked of in the lord's realm.
/// </summary>
public sealed class MusterGossip : IMusterRumours
{
    private readonly IRumourMill _rumourMill;

    public MusterGossip(IRumourMill rumourMill)
    {
        _rumourMill = rumourMill;
    }

    public void Called(MusterCall musterCall, float day)
    {
        _rumourMill.Spread(RumourKind.MusterCalled, day, musterCall.LordClanId, musterCall.EnemyClanId);
    }
}
