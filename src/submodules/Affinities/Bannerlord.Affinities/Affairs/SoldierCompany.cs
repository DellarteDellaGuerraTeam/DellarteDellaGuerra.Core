using System.Collections.Generic;
using Bannerlord.Affinities.Registry;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Puts the player's party in a lord's company on the map. A soldier with no realm of his own is
/// taken into the lord's realm as a mercenary, so that he may fight the lord's enemies, and is let
/// go from it when he leaves, unless he leaves because he has risen to lead men of his own: then
/// he is sworn to that realm instead. The party is set to follow the lord.
/// </summary>
public sealed class SoldierCompany : ISavedState
{
    private const string NoRealm = "0";

    private readonly IPlayerRealm _playerRealm;
    private string? _joinedRealmId;

    public SoldierCompany(IPlayerRealm playerRealm)
    {
        _playerRealm = playerRealm;
    }

    public string Key => "AffinitiesSoldierCompany";

    public bool CanFightBeside(Hero lord) =>
        Clan.PlayerClan.Kingdom is null || Clan.PlayerClan.Kingdom == lord.Clan?.Kingdom;

    public void Join(Hero lord)
    {
        HireInto(lord.Clan?.Kingdom?.StringId);
        Follow(lord);
    }

    /// <summary>Hires a player with no realm into the lord's realm, and keeps which realm it was.</summary>
    public void HireInto(string? lordRealmId)
    {
        if (_playerRealm.CurrentRealmId() is null && lordRealmId is not null)
        {
            _playerRealm.HireAsMercenaryOf(lordRealmId);
            _joinedRealmId = lordRealmId;
        }
    }

    public void Follow(Hero lord)
    {
        if (lord.PartyBelongedTo is not null && MobileParty.MainParty.CurrentSettlement is null)
        {
            MobileParty.MainParty.SetMoveEscortParty(lord.PartyBelongedTo, MobileParty.NavigationType.Default, false);
        }
    }

    /// <summary>
    /// Ends the company but keeps the player in the realm he served for wages, sworn to it now
    /// instead of hired: a man who has risen to lead men of his own holds of that realm.
    /// </summary>
    public void StayInRealm()
    {
        string? realmId = ServedRealmId();

        if (realmId is not null)
        {
            _playerRealm.SwearTo(realmId);
        }

        _joinedRealmId = null;
    }

    public void Leave()
    {
        if (ServedRealmId() is not null)
        {
            _playerRealm.LeaveHire();
        }

        _joinedRealmId = null;
    }

    public List<string> Write() => new() { _joinedRealmId ?? NoRealm };

    /// <summary>
    /// Reads the realm joined to serve. A line from before realms were kept ("1") names none, so
    /// it is not acted on, like "0".
    /// </summary>
    public void Read(List<string> lines)
    {
        string? line = lines.Count > 0 ? lines[0] : null;

        _joinedRealmId = string.IsNullOrEmpty(line) || line == NoRealm || line == "1" ? null : line;
    }

    /// <summary>
    /// The realm the company hired him into, while he is still hired into that very one: if he has
    /// since left it or signed with another, the hire is not the company's to end.
    /// </summary>
    private string? ServedRealmId()
    {
        bool stillHired = _joinedRealmId is not null
            && _playerRealm.CurrentRealmId() == _joinedRealmId
            && _playerRealm.ServesForWages();

        return stillHired ? _joinedRealmId : null;
    }
}
