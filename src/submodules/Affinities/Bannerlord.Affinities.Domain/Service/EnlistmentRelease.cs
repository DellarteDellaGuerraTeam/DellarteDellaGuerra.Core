using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Service;

/// <summary>
/// Why a lord's company lets a soldier go through no fault of his: the lord is dead, the soldier
/// has risen to lead men of his own, the two houses are at war, or they are no longer of one
/// realm. A soldier takes his lord's wages inside the lord's realm, so two realms mean the lord
/// has gone over to another or the soldier has left.
/// </summary>
public sealed class EnlistmentRelease
{
    private readonly ILivingHeroes _livingHeroes;
    private readonly IHouseholds _households;
    private readonly IHostilities _hostilities;
    private readonly IRealms _realms;
    private readonly StandingLadder _standingLadder;
    private readonly ServiceRules _serviceRules;

    public EnlistmentRelease(
        ILivingHeroes livingHeroes,
        IHouseholds households,
        IHostilities hostilities,
        IRealms realms,
        StandingLadder standingLadder,
        ServiceRules serviceRules)
    {
        _livingHeroes = livingHeroes;
        _households = households;
        _hostilities = hostilities;
        _realms = realms;
        _standingLadder = standingLadder;
        _serviceRules = serviceRules;
    }

    /// <summary>The day the enlistment ends on, or null while the company still holds the soldier.</summary>
    public EnlistmentDay? Of(Enlistment enlistment)
    {
        if (!_livingHeroes.IsAlive(enlistment.LordHeroId))
        {
            return EnlistmentDay.LordDied;
        }

        if (_serviceRules.LeadsOwnCompany(_standingLadder.RankOf(enlistment.HeroId)))
        {
            return EnlistmentDay.LeadsOwnCompany;
        }

        string? clanId = _households.ClanOf(enlistment.HeroId);

        if (clanId is null)
        {
            return null;
        }

        if (_hostilities.AreHostile(clanId, enlistment.LordClanId))
        {
            return EnlistmentDay.AtWarWithLord;
        }

        return _realms.RealmOf(clanId) != _realms.RealmOf(enlistment.LordClanId)
            ? EnlistmentDay.LordOfAnotherRealm
            : null;
    }
}
