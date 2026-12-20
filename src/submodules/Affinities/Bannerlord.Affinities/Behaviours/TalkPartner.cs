using Bannerlord.Affinities.Affairs;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The hero the player is talking to, as every affinity line on the lord hub weighs him: a lord of
/// another house, free to speak, and whether he heads that house, so a line that speaks for the
/// house is only offered to its head. It also fills "my lord" or "my lady" into the lines the
/// player says to him.
/// </summary>
public sealed class TalkPartner
{
    private readonly Muster _muster;
    private readonly AddressWords _addressWords;

    public TalkPartner(Muster muster, AddressWords addressWords)
    {
        _muster = muster;
        _addressWords = addressWords;
    }

    public Hero? Speaker => Hero.OneToOneConversationHero;

    /// <summary>The house of the hero spoken to; only read once a check below has passed.</summary>
    public string ClanId => Speaker!.Clan.StringId;

    /// <summary>A lord of a house other than the player's, not a prisoner, once the shires are mustered.</summary>
    public bool IsLordOfAnotherHouse() =>
        _muster.IsReady
        && Speaker is { IsLord: true, IsPrisoner: false, Clan: not null } lord
        && lord.Clan != Clan.PlayerClan;

    /// <summary>As <see cref="IsLordOfAnotherHouse"/>, and the head of that house, who answers for it.</summary>
    public bool IsHeadOfAnotherHouse() => IsLordOfAnotherHouse() && Speaker!.Clan.Leader == Speaker;

    /// <summary>Whether the hero's side and the player's are not at war.</summary>
    public bool IsAtPeaceWithThePlayer() =>
        Speaker is { } hero && !hero.MapFaction.IsAtWarWith(Hero.MainHero.MapFaction);

    /// <summary>Sets "my lord" or "my lady" for the player's next line to the hero; true, so a condition can end on it.</summary>
    public bool HailAsLordly()
    {
        MBTextManager.SetTextVariable(_addressWords.LordlyVariable, _addressWords.Lordly(Speaker?.IsFemale == true));

        return true;
    }
}
