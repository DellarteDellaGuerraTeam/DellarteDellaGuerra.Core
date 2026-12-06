using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Cheats;

/// <summary>Lists the state of the world from the console: shires, manors, offices, affinities and accounts.</summary>
public sealed class SurveyConsole
{
    private readonly ShireMap _shireMap;
    private readonly RegionalPower _regionalPower;
    private readonly IManorRepository _manorRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly IIndentureRepository _indentureRepository;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly DignityRoll _dignityRoll;
    private readonly AccountBook _accountBook;
    private readonly Names _names;
    private readonly KnownIds _knownIds;

    public SurveyConsole(
        ShireMap shireMap,
        RegionalPower regionalPower,
        IManorRepository manorRepository,
        IOfficeRepository officeRepository,
        IIndentureRepository indentureRepository,
        Affinity affinity,
        GoodLordship goodLordship,
        DignityRoll dignityRoll,
        AccountBook accountBook,
        Names names,
        KnownIds knownIds)
    {
        _shireMap = shireMap;
        _regionalPower = regionalPower;
        _manorRepository = manorRepository;
        _officeRepository = officeRepository;
        _indentureRepository = indentureRepository;
        _affinity = affinity;
        _goodLordship = goodLordship;
        _dignityRoll = dignityRoll;
        _accountBook = accountBook;
        _names = names;
        _knownIds = knownIds;
    }

    public string Shires()
    {
        var text = new StringBuilder();

        foreach (Shire shire in _shireMap.All())
        {
            ShirePower power = _regionalPower.Assess(shire);
            text.AppendLine(shire.Id + " | " + shire.Name + " | " + shire.Kind + (shire.IsMarch ? " march" : "")
                            + " | governor " + (_shireMap.GovernorOf(shire) ?? "-")
                            + " | dominant " + (power.DominantClanId ?? "-")
                            + " | seats " + string.Join(",", shire.Seats.Select(seat => seat.SettlementId)));
        }

        return text.ToString();
    }

    public string Manors(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.manors <villageId|clanId>   (" + _manorRepository.GetAll().Count + " manors in all)";
        }

        var manors = _manorRepository.InVillage(args[0]).Concat(_manorRepository.HeldBy(args[0])).ToList();

        return manors.Count == 0
            ? "No manors in a village or held by a clan called '" + args[0] + "'."
            : string.Join("\n", manors.Select(manor =>
                manor.Id + " | " + manor.Name + " | holder " + (manor.HolderClanId ?? "-") + " | " + manor.AnnualRent
                + " a year | " + manor.Status + (manor.IsDemesne ? " demesne" : "") + (manor.IsChurchLand ? " church" : "")));
    }

    public string Offices(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.offices <shireId|clanId>   (" + _officeRepository.GetAll().Count + " offices in all)";
        }

        var offices = _officeRepository.InShire(args[0]).Concat(_officeRepository.HeldBy(args[0])).ToList();

        return offices.Count == 0
            ? "No offices in a shire or held by a clan called '" + args[0] + "'."
            : string.Join("\n", offices.Select(office =>
                office.Id + " | " + _names.Office(office) + " | holder " + (office.HolderClanId ?? "-")
                + " | by " + (office.GrantedByPatronId ?? "-") + " | term ends " + (office.TermEndsDay is null ? "-" : _names.Date(office.TermEndsDay.Value))));
    }

    public string Affinities(List<string> args)
    {
        if (args.Count < 1)
        {
            return string.Join("\n", _indentureRepository.GetAll()
                .GroupBy(indenture => indenture.LordClanId)
                .OrderByDescending(lord => lord.Count())
                .Select(lord => lord.Key + " (good lordship " + _goodLordship.ScoreOf(lord.Key) + "): "
                                + string.Join(", ", lord.Select(indenture => indenture.RetainerClanId))));
        }

        if (!_knownIds.IsHouse(args[0]))
        {
            return _knownIds.NoHouse(args[0]);
        }

        return args[0] + " | degree " + _dignityRoll.Of(args[0]) + " | lord " + (_affinity.LordOf(args[0]) ?? "-")
               + " | good lordship " + _goodLordship.ScoreOf(args[0])
               + " | retainers " + string.Join(", ", _affinity.RetainersOf(args[0]));
    }

    public string Accounts(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.accounts <clanId|seeId>   (" + _accountBook.Parties().Count + " parties in the book)";
        }

        IReadOnlyList<AccountLine> lines = _accountBook.LinesOf(args[0]);

        if (lines.Count == 0)
        {
            return _knownIds.IsHouseOrSee(args[0])
                ? args[0] + " has no lines in the book" + (_accountBook.DrawnUpOn is null ? ", which is not yet drawn up." : " " + DrawnUpOn() + ".")
                : _knownIds.NoHouseOrSee(args[0]);
        }

        return string.Join("\n", lines.Select(line => line.Kind + " " + line.Amount))
               + "\nNet " + _accountBook.NetOf(args[0]) + " a day"
               + "\nThese are the figures " + DrawnUpOn() + ". The book is closed once a day at the daily round,"
               + " which need not fall at midnight, so what was done since shows at the next round.";
    }

    private string DrawnUpOn() =>
        _accountBook.DrawnUpOn is { } day ? "drawn up on " + _names.Date(day) : "not yet drawn up";
}
