using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Stages and reads the player's duties, so a test can lay one, read its window, do it and let
/// it lapse without riding anywhere. What it tells the player goes through the notifier too, so
/// the log has it as on the map.
/// </summary>
public sealed class DutyConsole
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IOfficeRepository _officeRepository;
    private readonly IDutyRepository _dutyRepository;
    private readonly LayDutyUseCase _layDutyUseCase;
    private readonly DutyRoundUseCase _dutyRoundUseCase;
    private readonly DutyDischarge _dutyDischarge;
    private readonly DutyAffairs _dutyAffairs;
    private readonly DutyTidings _dutyTidings;
    private readonly DutyTidingWords _dutyTidingWords;
    private readonly ICalendar _calendar;
    private readonly Notifier _notifier;
    private readonly DutyMenuPlaces _dutyMenuPlaces;
    private readonly SettlementMenuRefresh _settlementMenuRefresh;

    public DutyConsole(
        CampaignLookup campaignLookup,
        IOfficeRepository officeRepository,
        IDutyRepository dutyRepository,
        LayDutyUseCase layDutyUseCase,
        DutyRoundUseCase dutyRoundUseCase,
        DutyDischarge dutyDischarge,
        DutyAffairs dutyAffairs,
        DutyTidings dutyTidings,
        DutyTidingWords dutyTidingWords,
        ICalendar calendar,
        Notifier notifier,
        DutyMenuPlaces dutyMenuPlaces,
        SettlementMenuRefresh settlementMenuRefresh)
    {
        _dutyMenuPlaces = dutyMenuPlaces;
        _settlementMenuRefresh = settlementMenuRefresh;
        _campaignLookup = campaignLookup;
        _officeRepository = officeRepository;
        _dutyRepository = dutyRepository;
        _layDutyUseCase = layDutyUseCase;
        _dutyRoundUseCase = dutyRoundUseCase;
        _dutyDischarge = dutyDischarge;
        _dutyAffairs = dutyAffairs;
        _dutyTidings = dutyTidings;
        _dutyTidingWords = dutyTidingWords;
        _calendar = calendar;
        _notifier = notifier;
    }

    public string Lay(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.duty_lay <officeId> [kind]. Kinds: " + string.Join(", ", Enum.GetNames(typeof(DutyKind))) + ".";
        }

        Office? office = HeldOffice(args[0], out string refusal);

        if (office is null)
        {
            return refusal;
        }

        DutyKind? kind = null;

        if (args.Count > 1)
        {
            if (!Enum.TryParse(args[1], out DutyKind parsed))
            {
                return "No duty called '" + args[1] + "'. Kinds: " + string.Join(", ", Enum.GetNames(typeof(DutyKind))) + ".";
            }

            kind = parsed;
        }

        string clanId = _campaignLookup.PlayerClanId!;
        DutyCycle cycle = _dutyRoundUseCase.CycleOf(office, _campaignLookup.Today);
        Duty? duty = _layDutyUseCase.Execute(office, cycle, clanId, _campaignLookup.Today, kind);

        if (duty is null)
        {
            return "No duty of that kind can be laid for " + office.Id + " now: a court needs a house to be at law, a march a castle.";
        }

        var laid = new DutyEvent(DutyEventKind.Laid, office, duty, _dutyDischarge.PatronOf(office, clanId));
        _dutyTidings.Tell(new[] { laid });
        _settlementMenuRefresh.IfAt(_dutyMenuPlaces.Touched(new[] { laid }));

        return _dutyTidingWords.Of(laid)
               + (duty.Case?.LordsManId is null ? "" : "\n" + _dutyAffairs.Turned(duty, _dutyTidingWords.LordLeans(duty)));
    }

    public string Duties()
    {
        IReadOnlyList<(Duty Duty, Office Office)> open = _dutyAffairs.Open();
        var text = new StringBuilder();

        foreach (DutyCycle cycle in _dutyRepository.Cycles())
        {
            text.Append("Cycle " + cycle.OfficeId + " | next duty laid " + _calendar.Date(cycle.NextLayDay) + " | turn "
                        + cycle.Turn + " | neglected in a row " + cycle.NeglectedInARow + "\n");
        }

        foreach ((Duty duty, Office office) in open)
        {
            text.Append("Duty " + office.Id + " | " + duty.Kind + " | at " + (duty.PlaceId ?? "the field") + " | due "
                        + _calendar.Date(duty.DueDay) + (duty.Warned ? " | warned" : "") + "\n" + Window(duty, office) + "\n");
        }

        return text.Length == 0 ? "You hold no office with a duty, nor any cycle of duties." : text.ToString().TrimEnd();
    }

    public string Do(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.duty_do <officeId> [choice]";
        }

        Duty? duty = _dutyRepository.Find(args[0]);
        Office? office = _officeRepository.Find(args[0]);

        if (duty is null || office is null || office.HolderClanId != _campaignLookup.PlayerClanId)
        {
            return "You have no open duty of an office called '" + args[0] + "'.";
        }

        if (args.Count < 2)
        {
            return Window(duty, office);
        }

        if (!Enum.TryParse(args[1], out DutyChoice choice))
        {
            return "No way of doing a duty called '" + args[1] + "'. Ways: " + string.Join(", ", Enum.GetNames(typeof(DutyChoice))) + ".";
        }

        Outcome outcome = _dutyAffairs.Do(office.Id, choice);

        if (outcome.Succeeded)
        {
            _notifier.Settled(WindowMatters.DutyOf + office.Id);
            _settlementMenuRefresh.IfAt(_dutyMenuPlaces.Touched(new[] { new DutyEvent(DutyEventKind.Laid, office, duty) }));
        }

        _notifier.Show(outcome);

        return (outcome.Succeeded ? "Done: " : "Refused: ") + outcome.Message;
    }

    public string Lapse(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.duty_lapse <officeId>";
        }

        DutyEvent? lapsed = _dutyRoundUseCase.LapseNow(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, args[0], _campaignLookup.Today);

        if (lapsed is null)
        {
            return "You have no open duty of an office called '" + args[0] + "'.";
        }

        _dutyTidings.Tell(new[] { lapsed });
        _notifier.Settled(WindowMatters.DutyOf + lapsed.Office.Id);
        _settlementMenuRefresh.IfAt(_dutyMenuPlaces.Touched(new[] { lapsed }));

        return lapsed.Kind + ": " + _dutyTidingWords.Of(lapsed);
    }

    private string Window(Duty duty, Office office) =>
        _dutyAffairs.Title(duty, office) + "\n" + _dutyAffairs.Text(duty, office) + string.Concat(
            _dutyAffairs.Choices(duty, office).Select(choice =>
                "\nChoice " + choice.Id + " | " + choice.Label + " | " + (choice.IsOpen ? "open" : "closed: " + choice.Hint)));

    private Office? HeldOffice(string officeId, out string refusal)
    {
        Office? office = _officeRepository.Find(officeId);
        refusal = office is null
            ? "No office called '" + officeId + "'."
            : "You do not hold " + officeId + ". Petition for it or grant it to yourself first.";

        return office is not null && office.HolderClanId == _campaignLookup.PlayerClanId ? office : null;
    }
}
