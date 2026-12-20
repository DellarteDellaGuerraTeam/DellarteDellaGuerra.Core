using System;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// What became of the income withheld from the player's holding while it was at law: the sum
/// withheld, whether it was forfeit, and the day the other house keeps the income until.
/// </summary>
public sealed record HoldingIncome(int Withheld, bool Forfeit, float? KeptUntil);

/// <summary>
/// The rents or fee of the player's manor or office while a neighbour disputes it. They are
/// withheld while the quarrel lasts, and counted at what the accounts would have paid him each whole
/// day of it. When he wins, or the quarrel is dropped, the sum is paid to him and the income runs
/// again. When he loses, lets it lie, or leaves it unanswered, the sum is forfeit and the other
/// house keeps the income for a further season before it comes back to him.
/// </summary>
public sealed class WithheldIncome
{
    private readonly IManorRepository _manorRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly ISeats _seats;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly DailyRate _dailyRate;
    private readonly IHouseholds _households;
    private readonly IPurse _purse;
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly QuarrelRules _quarrelRules;

    public WithheldIncome(
        IManorRepository manorRepository,
        IOfficeRepository officeRepository,
        ISeats seats,
        OfficeCatalogue officeCatalogue,
        DailyRate dailyRate,
        IHouseholds households,
        IPurse purse,
        IQuarrelRoll quarrelRoll,
        QuarrelRules quarrelRules)
    {
        _manorRepository = manorRepository;
        _officeRepository = officeRepository;
        _seats = seats;
        _officeCatalogue = officeCatalogue;
        _dailyRate = dailyRate;
        _households = households;
        _purse = purse;
        _quarrelRoll = quarrelRoll;
        _quarrelRules = quarrelRules;
    }

    /// <summary>What has been withheld from the player's holding so far, or 0 when the quarrel is not over it.</summary>
    public int SoFar(Quarrel quarrel, float day) =>
        quarrel.Part != QuarrelPart.HisHolding || quarrel.HoldingId is null
            ? 0
            : DailyOf(quarrel.HoldingId) * (int)Math.Floor(Math.Max(0f, day - quarrel.StartDay));

    /// <summary>
    /// Settles the withheld income as the quarrel ends: paid to the player unless he lost, else
    /// forfeit with the season. Null when the quarrel was not over his holding.
    /// </summary>
    public HoldingIncome? Settle(Quarrel quarrel, bool playerLost, float day)
    {
        if (quarrel.Part != QuarrelPart.HisHolding || quarrel.HoldingId is null)
        {
            return null;
        }

        int withheld = SoFar(quarrel, day);

        if (playerLost)
        {
            float until = day + _quarrelRules.ForfeitSeasonDays;
            _quarrelRoll.Forfeit(new ForfeitSeason(quarrel.HoldingId, quarrel.SecondHouseId, until));

            return new HoldingIncome(withheld, true, until);
        }

        string? heroId = _households.HeadOf(quarrel.FirstHouseId);

        if (heroId is not null && withheld > 0)
        {
            _purse.Give(heroId, withheld);
        }

        return new HoldingIncome(withheld, false, null);
    }

    /// <summary>Ends the seasons that are over, so the income comes back to the player.</summary>
    public void EndSeasons(float day)
    {
        foreach (ForfeitSeason season in _quarrelRoll.Seasons())
        {
            if (day >= season.UntilDay)
            {
                _quarrelRoll.EndSeason(season.HoldingId);
            }
        }
    }

    // What the accounts pay the holder each day: a manor's rent out of the village lord's income, an office's fee from its patron.
    private int DailyOf(string holdingId)
    {
        Manor? manor = _manorRepository.Find(holdingId);

        if (manor is not null)
        {
            string? lordId = _seats.LordClanOf(manor.VillageId);
            bool paid = !manor.IsDemesne && manor.Status == ManorStatus.Held && lordId is not null && lordId != manor.HolderClanId;

            return paid ? _dailyRate.Of(manor.AnnualRent) : 0;
        }

        Office? office = _officeRepository.Find(holdingId);

        return office?.GrantedByPatronId is null ? 0 : _dailyRate.Of(_officeCatalogue.TermsOf(office.Kind).AnnualFee);
    }
}
