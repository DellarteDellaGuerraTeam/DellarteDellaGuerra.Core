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
/// The player when a neighbour disputes his own manor or office: its rents or fee are withheld
/// while the quarrel lasts (see <see cref="WithheldIncome"/>). He may ask his lord's maintenance,
/// which spends favour with him, and then his lord's weight goes with him; he says he will, rides
/// to his lord, and may change his mind until he has asked. He may sue at the sessions himself, at
/// a cost in gold, with his own house's weight and offices against the other side's. Or he may let
/// it lie: the other side has its way, and he loses a little renown besides what was withheld.
/// </summary>
public sealed class HisHoldingQuarrelUseCase
{
    private readonly IHouseholds _households;
    private readonly IPurse _purse;
    private readonly IFavourLedger _favourLedger;
    private readonly IAttendance _attendance;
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
        IAttendance attendance,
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
        _attendance = attendance;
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

    /// <summary>The player's choices; a man who wears no lord's livery is not offered to ask a lord at all.</summary>
    public IReadOnlyList<ChoiceStakes> Stakes(Quarrel quarrel, string playerClanId)
    {
        string heroId = _households.HeadOf(playerClanId) ?? "";
        string? lordId = _affinity.LordOf(playerClanId);
        int gold = _purse.GoldOf(heroId);
        var stakes = new List<ChoiceStakes>();

        if (lordId is not null)
        {
            stakes.Add(new ChoiceStakes(QuarrelChoice.AskLord, 0, _quarrelRules.MaintenanceFavour,
                WithLord(quarrel, lordId).FirstChance, AskLordRefusal(playerClanId)));
        }

        stakes.Add(new ChoiceStakes(QuarrelChoice.Sue, _quarrelRules.SuitCost, 0, Alone(quarrel).FirstChance,
            gold < _quarrelRules.SuitCost ? QuarrelRefusal.CannotPay : null));
        stakes.Add(new ChoiceStakes(QuarrelChoice.LetItLie, 0, 0, null, null));

        return stakes;
    }

    /// <summary>
    /// Why the player's lord would not maintain him now, or null when he would: he has no lord (or
    /// his lord is dead, or released him), his lord is held a prisoner, or he has too little favour.
    /// </summary>
    public QuarrelRefusal? AskLordRefusal(string playerClanId)
    {
        string? lordId = _affinity.LordOf(playerClanId);
        string heroId = _households.HeadOf(playerClanId) ?? "";
        string? lordHeroId = lordId is null ? null : _households.HeadOf(lordId);

        return lordId is null || lordHeroId is null ? QuarrelRefusal.NoLord :
            _attendance.IsHeld(lordHeroId) ? QuarrelRefusal.LordCaptive :
            _favourLedger.FavourWith(heroId, lordId) < _quarrelRules.MaintenanceFavour ? QuarrelRefusal.TooLittleFavour :
            null;
    }

    /// <summary>The player means to ride to his lord and ask; the quarrel waits for it.</summary>
    public void WillAskLord(Quarrel quarrel) => _quarrelRoll.Save(quarrel with { AskedLord = true });

    /// <summary>The player no longer waits on his lord, or his lord can no longer help: the matter is his to answer again.</summary>
    public Quarrel NoLongerAsking(Quarrel quarrel)
    {
        Quarrel answerable = quarrel with { AskedLord = false };
        _quarrelRoll.Save(answerable);

        return answerable;
    }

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
        QuarrelEnd end = _quarrelEnding.Won(
            quarrel, QuarrelEndKind.Maintained, _quarrelWeight.FirstWins(scales), scales, playerClanId, day);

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
        QuarrelScales scales = Alone(quarrel);
        QuarrelEnd end = _quarrelEnding.Won(quarrel, QuarrelEndKind.Sued, _quarrelWeight.FirstWins(scales), scales, playerClanId, day);

        return new QuarrelOutcome(end, scales.FirstChance, _quarrelRules.SuitCost);
    }

    public QuarrelOutcome LetItLie(Quarrel quarrel, string playerClanId, float day)
    {
        _renownLoss.Lose(playerClanId, _quarrelRules.LetItLieRenown);
        QuarrelEnd end = _quarrelEnding.Won(quarrel, QuarrelEndKind.LeftAlone, false, Alone(quarrel), playerClanId, day);

        return new QuarrelOutcome(end, RenownLost: _quarrelRules.LetItLieRenown);
    }

    /// <summary>Whether the player still holds the manor or office the quarrel is over.</summary>
    public bool StillHolds(Quarrel quarrel, string? playerClanId) =>
        quarrel.HoldingId is not null
        && playerClanId is not null
        && (_manorRepository.Find(quarrel.HoldingId)?.HolderClanId == playerClanId
            || _officeRepository.Find(quarrel.HoldingId)?.HolderClanId == playerClanId);

    public QuarrelScales WithLord(Quarrel quarrel, string lordId) =>
        _quarrelWeight.Weigh(quarrel.ShireId, new QuarrelSide(quarrel.FirstHouseId, lordId), OtherSide(quarrel));

    /// <summary>The scales at the sessions when the player sues on his own: his house's weight and offices, no lord's.</summary>
    public QuarrelScales Alone(Quarrel quarrel) =>
        _quarrelWeight.Weigh(quarrel.ShireId, new QuarrelSide(quarrel.FirstHouseId, null), OtherSide(quarrel));

    private QuarrelSide OtherSide(Quarrel quarrel) => new(quarrel.SecondHouseId, _affinity.LordOf(quarrel.SecondHouseId));
}
