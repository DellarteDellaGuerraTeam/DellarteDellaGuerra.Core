using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>The player's dealings with the gentry ladder itself: arms, distraint, ennoblement.</summary>
public sealed class LadderAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IStandingRepository _standingRepository;
    private readonly StandingLadder _standingLadder;
    private readonly GrantArmsUseCase _grantArmsUseCase;
    private readonly ArmsPrice _armsPrice;
    private readonly DistraintUseCase _distraintUseCase;
    private readonly EnnobleUseCase _ennobleUseCase;
    private readonly LapseBaronyUseCase _lapseBaronyUseCase;
    private readonly StandingRules _standingRules;
    private readonly PeerageHerald _peerageHerald;
    private readonly DistraintSummons _distraintSummons;

    public LadderAffairs(
        CampaignLookup campaignLookup,
        IStandingRepository standingRepository,
        StandingLadder standingLadder,
        GrantArmsUseCase grantArmsUseCase,
        ArmsPrice armsPrice,
        DistraintUseCase distraintUseCase,
        EnnobleUseCase ennobleUseCase,
        LapseBaronyUseCase lapseBaronyUseCase,
        StandingRules standingRules,
        PeerageHerald peerageHerald,
        DistraintSummons distraintSummons)
    {
        _campaignLookup = campaignLookup;
        _standingRepository = standingRepository;
        _standingLadder = standingLadder;
        _grantArmsUseCase = grantArmsUseCase;
        _armsPrice = armsPrice;
        _distraintUseCase = distraintUseCase;
        _ennobleUseCase = ennobleUseCase;
        _lapseBaronyUseCase = lapseBaronyUseCase;
        _standingRules = standingRules;
        _peerageHerald = peerageHerald;
        _distraintSummons = distraintSummons;
    }

    public Dignity Rank => _standingLadder.RankOf(_campaignLookup.PlayerHeroId ?? "");

    /// <summary>What the heralds ask of the player for a grant of arms today, his soldiering counted.</summary>
    public int ArmsPriceToday => _armsPrice.Of(_campaignLookup.PlayerHeroId ?? "");

    /// <summary>The days the player has served as a soldier, under every lord together.</summary>
    public int DaysUnderArms => _armsPrice.DaysServed(_campaignLookup.PlayerHeroId ?? "");

    /// <summary>What those days have taken off the heralds' price.</summary>
    public int ArmsPriceSaved => _armsPrice.SavedBy(_campaignLookup.PlayerHeroId ?? "");

    public int RenownForArms => _standingRules.RenownForArms;

    public int KnightingFee => _standingRules.KnightingFee;

    public int DistraintFine => _standingRules.DistraintFine;

    /// <summary>
    /// Gives the player a place on the ladder. Without one his house would pass for a lord's by
    /// birth; with one he starts as the commoner he is.
    /// </summary>
    public void EnrolPlayer()
    {
        string? heroId = _campaignLookup.PlayerHeroId;

        if (heroId is not null && _standingRepository.Find(heroId) is null)
        {
            _standingLadder.Place(heroId, Dignity.Commoner, _campaignLookup.Today);
        }
    }

    public Outcome BuyArms()
    {
        int price = ArmsPriceToday;
        ArmsGrantResult result = _grantArmsUseCase.Purchase(_campaignLookup.PlayerHeroId!, _campaignLookup.Today);

        return result == ArmsGrantResult.Granted
            ? new Outcome(true, "The heralds grant you arms for " + price + " denars. You are a gentleman.")
            : result == ArmsGrantResult.AlreadyGentle
                ? new Outcome(false, "You already bear arms.")
                : new Outcome(false, "A grant of arms costs " + price + " denars, which you do not have.");
    }

    /// <summary>
    /// Raises the player to what his renown or his house's titles already make him. Both proclaim
    /// themselves through the herald when they raise him, and a title that makes his house an
    /// earl's or greater, or one lost, is proclaimed after them.
    /// </summary>
    public void RecogniseStanding()
    {
        if (_campaignLookup.PlayerHeroId is null)
        {
            return;
        }

        ClaimArmsByRenown();
        Ennoble();
        _peerageHerald.Proclaim(_campaignLookup.PlayerClanId!);
    }

    /// <summary>Returns whether the player's renown earned him arms just now.</summary>
    public bool ClaimArmsByRenown() =>
        _grantArmsUseCase.EarnByRenown(_campaignLookup.PlayerHeroId!, _campaignLookup.Today) == ArmsGrantResult.Granted;

    /// <summary>Returns whether the player was raised to baron just now.</summary>
    public bool Ennoble() =>
        _ennobleUseCase.Execute(_campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, _campaignLookup.Today);

    /// <summary>
    /// Makes knights again of the barons whose houses hold no title any more, whoever they are.
    /// Returns whether the player is one of them.
    /// </summary>
    public bool LapseBaronies() =>
        _lapseBaronyUseCase.Execute(_campaignLookup.Today).Contains(_campaignLookup.PlayerHeroId!);

    public bool IsDistraintDue =>
        _distraintUseCase.IsDue(_campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, _campaignLookup.Today);

    /// <summary>When the king's officers come again and what a fine buys, as of today.</summary>
    public string WhenTheOfficersReturn => _distraintSummons.WhenTheyReturn(_campaignLookup.Today);

    /// <summary>The answer to a man pressed to knighthood who cannot pay its fees.</summary>
    public string CannotPayKnighthood(float today) =>
        "You cannot pay the " + KnightingFee + " denars knighthood costs. " + _distraintSummons.WhenTheyReturn(today);

    /// <summary>The answer to a man pressed to knighthood who cannot pay the fine instead.</summary>
    public string CannotPayFine(float today) =>
        "You cannot pay the fine of " + DistraintFine + " denars. " + _distraintSummons.WhenTheyReturn(today);

    public Outcome TakeKnighthood()
    {
        DistraintResult result = _distraintUseCase.TakeKnighthood(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, _campaignLookup.Today);

        return result == DistraintResult.Knighted
            ? new Outcome(true, "You pay the fees and are knighted by distraint.")
            : result == DistraintResult.CannotAfford
                ? new Outcome(false, CannotPayKnighthood(_campaignLookup.Today))
                : new Outcome(false, "Nobody is pressing knighthood on you.");
    }

    public Outcome PayDistraintFine()
    {
        DistraintResult result = _distraintUseCase.PayFine(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, _campaignLookup.Today);

        return result == DistraintResult.Fined
            ? new Outcome(true, "You pay the fine. The king's officers will not ask again for a year.")
            : result == DistraintResult.CannotAfford
                ? new Outcome(false, CannotPayFine(_campaignLookup.Today))
                : new Outcome(false, "Nobody is pressing knighthood on you.");
    }
}
