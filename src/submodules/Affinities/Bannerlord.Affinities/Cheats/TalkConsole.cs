using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// The talk of the shire from the console: the rumours remembered, a rumour staged, and every
/// answer a hero would give the player now, one block per question, so a test can read the talk
/// without clicking through it. Printing the news does not count as hearing it.
/// </summary>
public sealed class TalkConsole
{
    private const string AddUsage =
        "Usage: affinities.rumour_add <kind> <houseId> [otherHouseId|-] [placeId|-] [thingId|-]. Kinds: ";

    private readonly CampaignLookup _campaignLookup;
    private readonly KnownIds _knownIds;
    private readonly IRumourLog _rumourLog;
    private readonly IRumourMill _rumourMill;
    private readonly IHeardRumours _heardRumours;
    private readonly RumourWords _rumourWords;
    private readonly LordTalkAnswers _lordTalkAnswers;
    private readonly BondTalkAnswers _bondTalkAnswers;
    private readonly NotableTalkAnswers _notableTalkAnswers;

    public TalkConsole(
        CampaignLookup campaignLookup,
        KnownIds knownIds,
        IRumourLog rumourLog,
        IRumourMill rumourMill,
        IHeardRumours heardRumours,
        RumourWords rumourWords,
        LordTalkAnswers lordTalkAnswers,
        BondTalkAnswers bondTalkAnswers,
        NotableTalkAnswers notableTalkAnswers)
    {
        _campaignLookup = campaignLookup;
        _knownIds = knownIds;
        _rumourLog = rumourLog;
        _rumourMill = rumourMill;
        _heardRumours = heardRumours;
        _rumourWords = rumourWords;
        _lordTalkAnswers = lordTalkAnswers;
        _bondTalkAnswers = bondTalkAnswers;
        _notableTalkAnswers = notableTalkAnswers;
    }

    /// <summary>The rumours remembered, newest first, with where each is talked of and whether the player has heard it.</summary>
    public string Rumours()
    {
        IReadOnlyList<Rumour> rumours = _rumourLog.All();

        if (rumours.Count == 0)
        {
            return "Nobody is talking of anything yet.";
        }

        return rumours.Count + " rumours, newest first:\n" + string.Join("\n", rumours.Reverse().Select(Line));
    }

    public string Add(List<string> args)
    {
        RumourKind? kind = args.Count < 2 ? null : KindNamed(args[0]);

        if (kind is null)
        {
            return AddUsage + string.Join(", ", Enum.GetNames(typeof(RumourKind)));
        }

        if (!_knownIds.IsHouseOrSee(args[1]))
        {
            return _knownIds.NoHouseOrSee(args[1]);
        }

        string? other = Optional(args, 2);

        if (other is not null && !_knownIds.IsHouseOrSee(other))
        {
            return _knownIds.NoHouseOrSee(other);
        }

        int before = _rumourLog.All().LastOrDefault()?.Serial ?? 0;
        _rumourMill.Spread(kind.Value, _campaignLookup.Today, args[1], other, Optional(args, 3), Optional(args, 4));
        Rumour? spread = _rumourLog.All().LastOrDefault();

        return spread is null || spread.Serial == before
            ? "Not spread: the day already has its fill of " + kind + " rumours."
            : "Spread: " + Line(spread);
    }

    /// <summary>Every answer the hero would give the player now, one block per question.</summary>
    public string Talk(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.talk <heroOrClanId>";
        }

        Hero? hero = _campaignLookup.Hero(args[0]) ?? _campaignLookup.Clan(args[0])?.Leader;

        if (hero is null)
        {
            return "No hero or house called '" + args[0] + "'.";
        }

        var talk = new StringBuilder(hero.Name + " (" + (hero.Clan?.StringId ?? "no house") + ")\n");

        if (hero.IsLord && hero.Clan?.Leader is not null && hero.Clan != Clan.PlayerClan)
        {
            AddLordBlocks(talk, hero.Clan.StringId);
        }

        Settlement? place = hero.IsNotable ? hero.CurrentSettlement ?? hero.HomeSettlement : null;

        if (place is not null)
        {
            Block(talk, "Whose land is this?", _notableTalkAnswers.Land(place.StringId));
            Block(talk, "What news?", _notableTalkAnswers.News(place.StringId, hear: false));
        }

        return talk.ToString().TrimEnd();
    }

    private void AddLordBlocks(StringBuilder talk, string clanId)
    {
        Block(talk, "Whose livery do you wear, and what do you hold?", _lordTalkAnswers.House(clanId));
        Block(talk, _lordTalkAnswers.MannerQuestion(clanId), _lordTalkAnswers.Manner(clanId));
        Block(talk, "Who rules this shire?", _lordTalkAnswers.Shire(clanId));
        Block(talk, "Is there a place going for a man like me?", _lordTalkAnswers.Places(clanId));
        Block(talk, "What news of the affinities?", _lordTalkAnswers.News(clanId, hear: false));

        if (_bondTalkAnswers.FromYourLord(clanId) is { } fromYourLord)
        {
            Block(talk, "What would you have of me, my lord?", fromYourLord);
        }

        if (_bondTalkAnswers.FromYourMan(clanId) is { } fromYourMan)
        {
            Block(talk, "How does your house fare?", fromYourMan);
        }
    }

    private static void Block(StringBuilder talk, string question, string answer)
    {
        talk.Append("> ").Append(question).Append('\n').Append(answer).Append("\n\n");
    }

    private string Line(Rumour rumour) =>
        "#" + rumour.Serial + " day " + rumour.Day.ToString("0.0") + " " + rumour.Kind
        + " | shire " + (rumour.ShireId ?? "-") + " | realm " + (rumour.RealmId ?? "-")
        + (_heardRumours.HasHeard(rumour.Serial) ? " | heard" : "") + " | " + _rumourWords.Sentence(rumour);

    private static RumourKind? KindNamed(string name) =>
        Enum.TryParse(name, true, out RumourKind kind) && Enum.IsDefined(typeof(RumourKind), kind) ? kind : null;

    private static string? Optional(List<string> args, int index) =>
        args.Count > index && args[index] != "-" ? args[index] : null;
}
