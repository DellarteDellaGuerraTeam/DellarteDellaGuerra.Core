using Bannerlord.Affinities.Domain.Patronage.Port;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Domain.Titles.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Settlements;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// Keeps or breaks a lord's promise of a barony in DADG's terms. A kept promise gives the hero the
/// barony's seat, and the dignity follows the seat as it does for any gift; a landless house or a
/// hired sword becomes a vassal of the realm the barony lies in, and a house sworn to another realm
/// is never moved out of it, so it is not given the barony. A broken promise leaves the hero a claim.
/// </summary>
public sealed class DadgBaronies : IBaronies
{
    private readonly PromisableBaronies _promisableBaronies;
    private readonly ITitleRepository _titleRepository;
    private readonly IClaimRepository _claimRepository;
    private readonly BaronFealty _baronFealty;

    public DadgBaronies(
        PromisableBaronies promisableBaronies,
        ITitleRepository titleRepository,
        IClaimRepository claimRepository,
        BaronFealty baronFealty)
    {
        _promisableBaronies = promisableBaronies;
        _titleRepository = titleRepository;
        _claimRepository = claimRepository;
        _baronFealty = baronFealty;
    }

    public string? FindPromisable(string patronClanId, string enemyClanId) =>
        _promisableBaronies.Find(patronClanId, enemyClanId);

    public bool HoldsOnlyHouseTitle(string enemyClanId) => _promisableBaronies.HoldsOnlyHouseTitle(enemyClanId);

    public string? NameOf(string titleId) => _titleRepository.GetTitle(titleId)?.Name;

    public string? SeatHolderOf(string titleId)
    {
        Title? title = _titleRepository.GetTitle(titleId);

        return title is null ? null : Settlement.Find(title.SeatSettlementId)?.OwnerClan?.StringId;
    }

    public bool Grant(string titleId, string heroId, float day)
    {
        Title? title = _titleRepository.GetTitle(titleId);
        Settlement? seat = title is null ? null : Settlement.Find(title.SeatSettlementId);
        Hero? hero = Campaign.Current?.CampaignObjectManager.Find<Hero>(heroId);

        if (seat is null || hero?.Clan is null || !hero.IsAlive)
        {
            return false;
        }

        Kingdom? realm = seat.OwnerClan?.Kingdom;
        FealtyStep step = _baronFealty.Before(
            hero.Clan.Kingdom?.StringId, hero.Clan.IsUnderMercenaryService, realm?.StringId);

        if (step == FealtyStep.Refuse)
        {
            return false;
        }

        // A baron holds of the realm his barony lies in, so a landless man or a hired sword is sworn in first.
        if (step == FealtyStep.SwearIn && realm is not null)
        {
            // No scene notification: for a clan without a banner scene it is a blank screen the player must click away.
            ChangeKingdomAction.ApplyByJoinToKingdom(hero.Clan, realm, showNotification: false);
        }

        ChangeOwnerOfSettlementAction.ApplyByGift(seat, hero);

        return true;
    }

    public void GrantPromiseClaim(string titleId, string clanId, string heroId)
    {
        _claimRepository.AddClaim(new Claim(
            $"{titleId}:{heroId}:promise", clanId, titleId, ClaimStrength.Strong, ClaimOrigin.Promise, heroId));
    }
}
