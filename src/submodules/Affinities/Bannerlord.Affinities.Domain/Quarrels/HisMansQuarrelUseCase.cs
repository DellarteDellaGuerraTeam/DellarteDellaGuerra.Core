using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// The player as a lord, when a house of his livery is at law with a neighbour of another
/// livery. He may maintain his man: it costs gold by the greater degree of the two houses, his
/// weight in the shire goes with his man's, his name for good lordship rises for trying and more
/// for winning, and the other side's lord thinks the less of him. He may send them to a love-day,
/// only when the other side's lord does not dislike him: it costs half of what maintaining would,
/// nobody loses, and his name for good lordship neither rises nor falls, for his man gets half a
/// loaf. Or he may leave his man to the law: his name falls, his man thinks the less of him, and
/// his man goes to law alone.
/// </summary>
public sealed class HisMansQuarrelUseCase
{
    private readonly IHouseholds _households;
    private readonly IPurse _purse;
    private readonly IRealms _realms;
    private readonly IRegard _regard;
    private readonly DignityRoll _dignityRoll;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly QuarrelWeight _quarrelWeight;
    private readonly QuarrelEnding _quarrelEnding;
    private readonly QuarrelRules _quarrelRules;

    public HisMansQuarrelUseCase(
        IHouseholds households,
        IPurse purse,
        IRealms realms,
        IRegard regard,
        DignityRoll dignityRoll,
        Affinity affinity,
        GoodLordship goodLordship,
        QuarrelWeight quarrelWeight,
        QuarrelEnding quarrelEnding,
        QuarrelRules quarrelRules)
    {
        _households = households;
        _purse = purse;
        _realms = realms;
        _regard = regard;
        _dignityRoll = dignityRoll;
        _affinity = affinity;
        _goodLordship = goodLordship;
        _quarrelWeight = quarrelWeight;
        _quarrelEnding = quarrelEnding;
        _quarrelRules = quarrelRules;
    }

    public IReadOnlyList<ChoiceStakes> Stakes(Quarrel quarrel, string playerClanId)
    {
        int gold = _purse.GoldOf(_households.HeadOf(playerClanId) ?? "");
        int maintenance = MaintenanceCost(quarrel);
        bool disliked = _realms.RelationBetween(playerClanId, OtherLordOf(quarrel)) < _quarrelRules.LoveDayLeastRelation;

        return new[]
        {
            new ChoiceStakes(QuarrelChoice.Maintain, maintenance, 0, Maintained(quarrel, playerClanId).FirstChance,
                gold < maintenance ? QuarrelRefusal.CannotPay : null),
            new ChoiceStakes(QuarrelChoice.LoveDay, LoveDayCost(quarrel), 0, null,
                disliked ? QuarrelRefusal.OtherLordDislikesYou : gold < LoveDayCost(quarrel) ? QuarrelRefusal.CannotPay : null),
            new ChoiceStakes(QuarrelChoice.LeaveToTheLaw, 0, 0, Alone(quarrel).FirstChance, null)
        };
    }

    public QuarrelOutcome Maintain(Quarrel quarrel, string playerClanId, float day)
    {
        string heroId = _households.HeadOf(playerClanId) ?? "";
        int cost = MaintenanceCost(quarrel);

        if (_purse.GoldOf(heroId) < cost)
        {
            return new QuarrelOutcome(null, Refusal: QuarrelRefusal.CannotPay);
        }

        _purse.Take(heroId, cost);
        QuarrelScales scales = Maintained(quarrel, playerClanId);
        bool won = _quarrelWeight.FirstWins(scales);
        int lordship = _goodLordship.Shift(
            playerClanId, _quarrelRules.MaintainedLordship + (won ? _quarrelRules.MaintainedAndWonLordship : 0));
        _regard.Change(heroId, OtherLordOf(quarrel), _quarrelRules.OtherLordRegard);

        QuarrelEnd end = _quarrelEnding.Won(quarrel, QuarrelEndKind.Maintained, won, scales, playerClanId, day);

        return new QuarrelOutcome(end, scales.FirstChance, cost, lordship);
    }

    public QuarrelOutcome LoveDay(Quarrel quarrel, string playerClanId, float day)
    {
        string heroId = _households.HeadOf(playerClanId) ?? "";

        if (_realms.RelationBetween(playerClanId, OtherLordOf(quarrel)) < _quarrelRules.LoveDayLeastRelation)
        {
            return new QuarrelOutcome(null, Refusal: QuarrelRefusal.OtherLordDislikesYou);
        }

        int cost = LoveDayCost(quarrel);

        if (_purse.GoldOf(heroId) < cost)
        {
            return new QuarrelOutcome(null, Refusal: QuarrelRefusal.CannotPay);
        }

        _purse.Take(heroId, cost);

        return new QuarrelOutcome(_quarrelEnding.LoveDay(quarrel, day), GoldSpent: cost);
    }

    public QuarrelOutcome LeaveToTheLaw(Quarrel quarrel, string playerClanId, float day)
    {
        string heroId = _households.HeadOf(playerClanId) ?? "";
        int lordship = _goodLordship.Shift(playerClanId, _quarrelRules.LeftToTheLawLordship);
        _regard.Change(heroId, quarrel.FirstHouseId, _quarrelRules.LeftToTheLawRegard);

        QuarrelScales scales = Alone(quarrel);
        QuarrelEnd end = _quarrelEnding.Won(
            quarrel, QuarrelEndKind.LeftAlone, _quarrelWeight.FirstWins(scales), scales, playerClanId, day);

        return new QuarrelOutcome(end, scales.FirstChance, LordshipAfter: lordship);
    }

    /// <summary>The house whose good will a lord's maintenance costs: the other side's lord, else the other house.</summary>
    public string OtherLordOf(Quarrel quarrel) => _affinity.LordOf(quarrel.SecondHouseId) ?? quarrel.SecondHouseId;

    public int MaintenanceCost(Quarrel quarrel)
    {
        Dignity first = _dignityRoll.Of(quarrel.FirstHouseId);
        Dignity second = _dignityRoll.Of(quarrel.SecondHouseId);

        return _quarrelRules.MaintenanceCostOf(first > second ? first : second);
    }

    public int LoveDayCost(Quarrel quarrel) => _quarrelRules.LoveDayCostOf(MaintenanceCost(quarrel));

    /// <summary>The scales when the player's weight goes with his man's.</summary>
    public QuarrelScales Maintained(Quarrel quarrel, string playerClanId) =>
        _quarrelWeight.Weigh(quarrel.ShireId, new QuarrelSide(quarrel.FirstHouseId, playerClanId), OtherSide(quarrel));

    /// <summary>The scales when his man goes to law alone.</summary>
    public QuarrelScales Alone(Quarrel quarrel) =>
        _quarrelWeight.Weigh(quarrel.ShireId, new QuarrelSide(quarrel.FirstHouseId, null), OtherSide(quarrel));

    private QuarrelSide OtherSide(Quarrel quarrel) => new(quarrel.SecondHouseId, _affinity.LordOf(quarrel.SecondHouseId));
}
