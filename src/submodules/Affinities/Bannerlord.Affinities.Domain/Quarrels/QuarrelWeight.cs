using System;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>One side of a quarrel as the law weighs it: the house at law and the lord whose weight it goes with, if any.</summary>
public readonly struct QuarrelSide
{
    public QuarrelSide(string houseId, string? lordId)
    {
        HouseId = houseId;
        LordId = lordId;
    }

    public string HouseId { get; }

    /// <summary>The lord whose weight the house goes to law with; null when it goes alone.</summary>
    public string? LordId { get; }

    public bool Includes(string? clanId) => clanId is not null && (clanId == HouseId || clanId == LordId);
}

/// <summary>
/// Both sides weighed: their weights, the first side's chance in hundredths, who holds the shire's
/// law, and the lord who took each side's part (null when it went alone).
/// </summary>
public readonly struct QuarrelScales
{
    public QuarrelScales(
        float firstWeight, float secondWeight, int firstChance, string? sheriffId, string? justiceId,
        string? firstLordId = null, string? secondLordId = null)
    {
        FirstWeight = firstWeight;
        SecondWeight = secondWeight;
        FirstChance = firstChance;
        SheriffId = sheriffId;
        JusticeId = justiceId;
        FirstLordId = firstLordId;
        SecondLordId = secondLordId;
    }

    public float FirstWeight { get; }
    public float SecondWeight { get; }

    /// <summary>The first side's chance of winning, from 0 to 100.</summary>
    public int FirstChance { get; }

    public string? SheriffId { get; }
    public string? JusticeId { get; }
    public string? FirstLordId { get; }
    public string? SecondLordId { get; }
}

/// <summary>
/// The one rule that decides every quarrel at law, the player's as much as anyone's. A side weighs
/// what its lord counts for in the shire when the lord takes its part (the power of his house, his
/// affinity's part in it included, so his man is counted there once), else what its own house
/// counts for, and weighs more when the sheriff's place or the justice's place there is held by
/// the house or by that lord. The first side's
/// chance is its part of both weights, never less than the least chance nor more than its
/// opposite; with no weight on either side it is even. The player's offices count for his side as
/// anyone's do.
/// </summary>
public sealed class QuarrelWeight
{
    private readonly RegionalPower _regionalPower;
    private readonly ShireMap _shireMap;
    private readonly IOfficeRepository _officeRepository;
    private readonly IQuarrelDraw _quarrelDraw;
    private readonly QuarrelRules _quarrelRules;

    public QuarrelWeight(
        RegionalPower regionalPower,
        ShireMap shireMap,
        IOfficeRepository officeRepository,
        IQuarrelDraw quarrelDraw,
        QuarrelRules quarrelRules)
    {
        _regionalPower = regionalPower;
        _shireMap = shireMap;
        _officeRepository = officeRepository;
        _quarrelDraw = quarrelDraw;
        _quarrelRules = quarrelRules;
    }

    public QuarrelScales Weigh(string shireId, QuarrelSide first, QuarrelSide second)
    {
        Shire? shire = _shireMap.Find(shireId);
        ShirePower? power = shire is null ? null : _regionalPower.Assess(shire);
        string? sheriffId = HolderOf(shireId, OfficeKind.Sheriff);
        string? justiceId = HolderOf(shireId, OfficeKind.JusticeOfThePeace);
        float firstWeight = WeightOf(first, power, sheriffId, justiceId);
        float secondWeight = WeightOf(second, power, sheriffId, justiceId);

        return new QuarrelScales(
            firstWeight, secondWeight, ChanceOf(firstWeight, secondWeight), sheriffId, justiceId, first.LordId, second.LordId);
    }

    /// <summary>Whether the first side wins, by its chance.</summary>
    public bool FirstWins(QuarrelScales scales) => _quarrelDraw.Below(100) < scales.FirstChance;

    /// <summary>The house that holds the shire's office of that kind, or null when it stands empty.</summary>
    public string? HolderOf(string shireId, OfficeKind kind) =>
        _officeRepository.InShire(shireId)
            .Where(office => office.Kind == kind && office.SeatId == shireId)
            .Select(office => office.HolderClanId)
            .FirstOrDefault(holderId => holderId is not null);

    private float WeightOf(QuarrelSide side, ShirePower? power, string? sheriffId, string? justiceId)
    {
        float points = PointsOf(power, side.LordId ?? side.HouseId);

        return points
               + (side.Includes(sheriffId) ? _quarrelRules.SheriffWeight : 0f)
               + (side.Includes(justiceId) ? _quarrelRules.JusticeWeight : 0f);
    }

    private static float PointsOf(ShirePower? power, string clanId) =>
        power?.Houses.Where(house => house.ClanId == clanId).Sum(house => house.Points) ?? 0f;

    private int ChanceOf(float firstWeight, float secondWeight)
    {
        if (firstWeight + secondWeight <= 0f)
        {
            return 50;
        }

        int chance = (int)Math.Round(100f * firstWeight / (firstWeight + secondWeight));

        return Math.Max(_quarrelRules.LeastChance, Math.Min(100 - _quarrelRules.LeastChance, chance));
    }
}
