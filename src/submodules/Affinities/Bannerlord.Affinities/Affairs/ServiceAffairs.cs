using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Affairs;

/// <summary>The player's soldiering: taking a lord's wages, serving the days, leaving.</summary>
public sealed class ServiceAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IEnlistmentRepository _enlistmentRepository;
    private readonly IFavourLedger _favourLedger;
    private readonly IAttendance _attendance;
    private readonly EnlistUseCase _enlistUseCase;
    private readonly DischargeUseCase _dischargeUseCase;
    private readonly TickEnlistmentUseCase _tickEnlistmentUseCase;
    private readonly StandingLadder _standingLadder;
    private readonly SoldierCompany _soldierCompany;
    private readonly ServiceRules _serviceRules;
    private readonly Names _names;

    public ServiceAffairs(
        CampaignLookup campaignLookup,
        IEnlistmentRepository enlistmentRepository,
        IFavourLedger favourLedger,
        IAttendance attendance,
        EnlistUseCase enlistUseCase,
        DischargeUseCase dischargeUseCase,
        TickEnlistmentUseCase tickEnlistmentUseCase,
        StandingLadder standingLadder,
        SoldierCompany soldierCompany,
        ServiceRules serviceRules,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _enlistmentRepository = enlistmentRepository;
        _favourLedger = favourLedger;
        _attendance = attendance;
        _enlistUseCase = enlistUseCase;
        _dischargeUseCase = dischargeUseCase;
        _tickEnlistmentUseCase = tickEnlistmentUseCase;
        _standingLadder = standingLadder;
        _soldierCompany = soldierCompany;
        _serviceRules = serviceRules;
        _names = names;
    }

    public Enlistment? Current =>
        _campaignLookup.PlayerHeroId is null ? null : _enlistmentRepository.Find(_campaignLookup.PlayerHeroId);

    /// <summary>Whether the lord the player soldiers for leads men in the field; false when he serves nobody.</summary>
    public bool LordKeepsCompany => Current is { } enlistment && _attendance.KeepsCompany(enlistment.LordHeroId);

    /// <summary>Whether the player is held captive, so that his term waits.</summary>
    public bool IsHeld => _campaignLookup.PlayerHeroId is { } heroId && _attendance.IsHeld(heroId);

    /// <summary>Whether the player is with the lord he soldiers for today.</summary>
    public bool IsWithLord =>
        Current is { } enlistment && _attendance.IsAttending(enlistment.HeroId, enlistment.LordHeroId);

    /// <summary>Whether one of the player's degree takes a lord's wages at all: a baron leads men of his own.</summary>
    public bool MaySoldier =>
        !_serviceRules.LeadsOwnCompany(_standingLadder.RankOf(_campaignLookup.PlayerHeroId ?? ""));

    public int DailyWage => _serviceRules.DailyWageFor(_standingLadder.RankOf(_campaignLookup.PlayerHeroId ?? ""));

    public int MinimumTermDays => _serviceRules.MinimumTermDays;

    public int DesertionAfterDays => (int)_serviceRules.DesertionAfterDays;

    /// <summary>The whole days the player has been away from his lord: none while he is with him.</summary>
    public int DaysAway(Enlistment enlistment) =>
        _serviceRules.DaysAway(
            _attendance.IsAttending(enlistment.HeroId, enlistment.LordHeroId), _campaignLookup.Today, enlistment.LastAttendedDay);

    public int FavourWith(string patronId) =>
        _favourLedger.FavourWith(_campaignLookup.PlayerHeroId ?? "", patronId);

    /// <summary>
    /// Whether the lord would take the player into his company now: the same bars that
    /// <see cref="Enlist"/> raises, so a lord never offers what he would then refuse.
    /// </summary>
    public bool WouldEnlist(Hero lord) =>
        _campaignLookup.PlayerHeroId is { } heroId
        && lord.Clan is not null
        && _soldierCompany.CanFightBeside(lord)
        && _enlistUseCase.Refusal(heroId, lord.StringId, lord.Clan.StringId) == EnlistResult.Enlisted;

    public Outcome Enlist(Hero lord)
    {
        if (lord.Clan is null)
        {
            return new Outcome(false, "He has no company to take you into.");
        }

        if (!_soldierCompany.CanFightBeside(lord))
        {
            return new Outcome(false, "You serve another realm and cannot fight under his banner.");
        }

        EnlistResult result = _enlistUseCase.Execute(
            _campaignLookup.PlayerHeroId!, lord.StringId, lord.Clan.StringId, _campaignLookup.Today);

        if (result != EnlistResult.Enlisted)
        {
            return new Outcome(false, Refusal(result));
        }

        _soldierCompany.Join(lord);

        return new Outcome(true,
            "You take " + lord.Name + "'s wages: " + DailyWage + " denars a day while you ride with him.");
    }

    public Outcome Discharge()
    {
        Enlistment? enlistment = Current;
        DischargeResult result = _dischargeUseCase.Execute(_campaignLookup.PlayerHeroId!, _campaignLookup.Today);

        if (result == DischargeResult.NotEnlisted)
        {
            return new Outcome(false, "You are in nobody's company.");
        }

        _soldierCompany.Leave();
        string lordName = _names.Patron(enlistment!.LordClanId);

        return result == DischargeResult.Honourable
            ? new Outcome(true, "You take your leave of " + lordName + " with your term served.")
            : result == DischargeResult.Released
                ? new Outcome(true, "You take your leave of " + lordName + ". He keeps no company to hold you to your term.")
                : new Outcome(true, "You leave " + lordName + " before your term is out. He will remember it.");
    }

    /// <summary>One day of service. Returns what to tell the player, or null when there is nothing to say.</summary>
    public string? ServeDay()
    {
        Enlistment? enlistment = Current;

        if (enlistment is null)
        {
            return null;
        }

        EnlistmentDay day = _tickEnlistmentUseCase.Execute(_campaignLookup.PlayerHeroId!, _campaignLookup.Today);

        if (day == EnlistmentDay.Deserted)
        {
            _soldierCompany.Leave();
            return "You have been struck off " + _names.Patron(enlistment.LordClanId) + "'s roll as a deserter.";
        }

        string? release = Release(day, _names.Patron(enlistment.LordClanId));

        if (release is null)
        {
            return day == EnlistmentDay.Absent
                ? "You are away from " + _names.Patron(enlistment.LordClanId) + "'s company. Return, or be counted a deserter."
                : null;
        }

        // A man who has risen holds of the realm he served; every other release lets go of it with the wages.
        if (_serviceRules.KeepsRealmOnRelease(day))
        {
            _soldierCompany.StayInRealm();
        }
        else
        {
            _soldierCompany.Leave();
        }

        return release;
    }

    /// <summary>What the player is told when the company lets him go without blame, or null when it did not.</summary>
    public string? Release(EnlistmentDay day, string house) =>
        day == EnlistmentDay.LordDied ? "The lord you soldiered for is dead. You are released from " + house + "'s company." :
        day == EnlistmentDay.AtWarWithLord ? "Your house is at war with " + house + ". You are released from their company." :
        day == EnlistmentDay.LordOfAnotherRealm ? house + " is not of your realm any more. You are released from their company." :
        day == EnlistmentDay.LeadsOwnCompany ? "You lead men of your own now. You are released from " + house
                                               + "'s company, and remain sworn to the realm." :
        null;

    private static string Refusal(EnlistResult result) =>
        result == EnlistResult.AlreadyEnlisted ? "You already serve in a lord's company." :
        result == EnlistResult.OwnHouse ? "You cannot enlist in your own house." :
        result == EnlistResult.Hostile ? "You are at war with his house." :
        result == EnlistResult.NoCompany ? "He leads no company in the field just now." :
        "One of your degree leads a company, and serves in nobody else's.";
}
