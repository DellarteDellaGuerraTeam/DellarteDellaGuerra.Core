using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// The player when a neighbour disputes his own manor or office: its rents or fee stop while the
/// quarrel lasts. He may ask his lord's maintenance, which spends favour with him, and then his
/// lord's weight goes with him. He may sue at the sessions himself, at a cost in gold, with only
/// his own weight, and he loses for certain when the other side's house or lord holds the
/// sheriff's or the justice's place there. Or he may let it lie: the other side has its way, and
/// he loses a little renown with the rents of those days.
/// </summary>
public sealed class HisHoldingQuarrelUseCase
{
    private readonly IHouseholds _households;
    private readonly IPurse _purse;
    private readonly IFavourLedger _favourLedger;
    private readonly FavourBook _favourBook;
    private readonly IRenownLoss _renownLoss;
    private readonly IManorRepository _manorRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly Affinity _affinity;
    private readonly QuarrelWeight _quarrelWeight;
    private readonly QuarrelEnding _quarrelEnding;
    private readonly QuarrelRules _quarrelRules;

    public HisHoldingQuarrelUseCase(
        IHouseholds households,
        IPurse purse,
        IFavourLedger favourLedger,
        FavourBook favourBook,
        IRenownLoss renownLoss,
        IManorRepository manorRepository,
        IOfficeRepository officeRepository,
        IQuarrelRoll quarrelRoll,
        Affinity affinity,
        QuarrelWeight quarrelWeight,
        QuarrelEnding quarrelEnding,
        QuarrelRules quarrelRules)
    {
        _households = households;
        _purse = purse;
        _favourLedger = favourLedger;
        _favourBook = favourBook;
        _renownLoss = renownLoss;
        _manorRepository = manorRepository;
        _officeRepository = officeRepository;
        _quarrelRoll = quarrelRoll;
        _affinity = affinity;
        _quarrelWeight = quarrelWeight;
        _quarrelEnding = quarrelEnding;
        _quarrelRules = quarrelRules;
    }

    public IReadOnlyList<ChoiceStakes> Stakes(Quarrel quarrel, string playerClanId)
    {
        string heroId = _households.HeadOf(playerClanId) ?? "";
        string? lordId = _affinity.LordOf(playerClanId);
        int gold = _purse.GoldOf(heroId);

        return new[]
        {
            new ChoiceStakes(QuarrelChoice.AskLord, 0, _quarrelRules.MaintenanceFavour,
                lordId is null ? null : WithLord(quarrel, lordId).FirstChance, AskLordRefusal(playerClanId)),
            new ChoiceStakes(QuarrelChoice.Sue, _quarrelRules.SuitCost, 0, SuitChance(quarrel),
                gold < _quarrelRules.SuitCost ? QuarrelRefusal.CannotPay : null),
            new ChoiceStakes(QuarrelChoice.LetItLie, 0, 0, null, null)
        };
    }

    /// <summary>Why the player's lord would not maintain him now, or null when he would.</summary>
    public QuarrelRefusal? AskLordRefusal(string playerClanId)
    {
        string? lordId = _affinity.LordOf(playerClanId);
        string heroId = _households.HeadOf(playerClanId) ?? "";

        return lordId is null ? QuarrelRefusal.NoLord :
            _favourLedger.FavourWith(heroId, lordId) < _quarrelRules.MaintenanceFavour ? QuarrelRefusal.TooLittleFavour :
            null;
    }

    /// <summary>The player means to ride to his lord and ask; the quarrel waits for it.</summary>
    public void WillAskLord(Quarrel quarrel) => _quarrelRoll.Save(quarrel with { AskedLord = true });

    public QuarrelOutcome AskLord(Quarrel quarrel, string playerClanId, float day)
    {
        QuarrelRefusal? refusal = AskLordRefusal(playerClanId);

        if (refusal is not null)
        {
            return new QuarrelOutcome(null, Refusal: refusal);
        }

        string heroId = _households.HeadOf(playerClanId) ?? "";
        string lordId = _affinity.LordOf(playerClanId)!;
        int favour = _favourLedger.FavourWith(heroId, lordId) - _quarrelRules.MaintenanceFavour;
        _favourBook.Move(heroId, lordId, favour, FavourCause.Maintenance, day);

        QuarrelScales scales = WithLord(quarrel, lordId);
        QuarrelEnd end = _quarrelEnding.Won(quarrel, QuarrelEndKind.Maintained, _quarrelWeight.FirstWins(scales), playerClanId, day);

        return new QuarrelOutcome(end, scales.FirstChance, FavourAfter: favour);
    }

    public QuarrelOutcome Sue(Quarrel quarrel, string playerClanId, float day)
    {
        string heroId = _households.HeadOf(playerClanId) ?? "";

        if (_purse.GoldOf(heroId) < _quarrelRules.SuitCost)
        {
            return new QuarrelOutcome(null, Refusal: QuarrelRefusal.CannotPay);
        }

        _purse.Take(heroId, _quarrelRules.SuitCost);
        int chance = SuitChance(quarrel);
        bool won = chance > 0 && _quarrelWeight.FirstWins(Alone(quarrel));
        QuarrelEnd end = _quarrelEnding.Won(quarrel, QuarrelEndKind.Sued, won, playerClanId, day);

        return new QuarrelOutcome(end, chance, _quarrelRules.SuitCost);
    }

    public QuarrelOutcome LetItLie(Quarrel quarrel, string playerClanId, float day)
    {
        _renownLoss.Lose(playerClanId, _quarrelRules.LetItLieRenown);
        QuarrelEnd end = _quarrelEnding.Won(quarrel, QuarrelEndKind.LeftAlone, false, playerClanId, day);

        return new QuarrelOutcome(end, RenownLost: _quarrelRules.LetItLieRenown);
    }

    /// <summary>Whether the player still holds the manor or office the quarrel is over.</summary>
    public bool StillHolds(Quarrel quarrel, string? playerClanId) =>
        quarrel.HoldingId is not null
        && playerClanId is not null
        && (_manorRepository.Find(quarrel.HoldingId)?.HolderClanId == playerClanId
            || _officeRepository.Find(quarrel.HoldingId)?.HolderClanId == playerClanId);

    /// <summary>
    /// The player's chance at the sessions on his own: none when the other side holds the shire's
    /// law, else his own weight against the other side's.
    /// </summary>
    public int SuitChance(Quarrel quarrel)
    {
        QuarrelScales scales = Alone(quarrel);
        QuarrelSide other = OtherSide(quarrel);

        return other.Includes(scales.SheriffId) || other.Includes(scales.JusticeId) ? 0 : scales.FirstChance;
    }

    public QuarrelScales WithLord(Quarrel quarrel, string lordId) =>
        _quarrelWeight.Weigh(quarrel.ShireId, new QuarrelSide(quarrel.FirstHouseId, lordId), OtherSide(quarrel));

    private QuarrelScales Alone(Quarrel quarrel) =>
        _quarrelWeight.Weigh(quarrel.ShireId, new QuarrelSide(quarrel.FirstHouseId, null), OtherSide(quarrel));

    private QuarrelSide OtherSide(Quarrel quarrel) => new(quarrel.SecondHouseId, _affinity.LordOf(quarrel.SecondHouseId));
}
