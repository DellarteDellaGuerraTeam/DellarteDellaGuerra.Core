using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Quarrels;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// A lord's offer brought by his messenger: knighthood after a battle won at his side, or his
/// livery to a gentleman who fought well. "Accept" runs the very request the lord's talk and the
/// ledger run, "Decline" lets it go, and "I will think on it" leaves it to be asked in person. An
/// offer the lord would no longer make when the messenger is heard goes unheard; an acceptance the
/// request refuses all the same leaves the messenger waiting.
/// </summary>
public sealed class OfferMessengers : IMessengerMatter
{
    public const string Accept = "Accept";
    public const string Decline = "Decline";
    public const string Think = "Think";

    private readonly CampaignLookup _campaignLookup;
    private readonly PatronOffers _patronOffers;
    private readonly PatronageAffairs _patronageAffairs;
    private readonly Names _names;
    private readonly Pronouns _pronouns;

    public OfferMessengers(
        CampaignLookup campaignLookup, PatronOffers patronOffers, PatronageAffairs patronageAffairs, Names names, Pronouns pronouns)
    {
        _campaignLookup = campaignLookup;
        _patronOffers = patronOffers;
        _patronageAffairs = patronageAffairs;
        _names = names;
        _pronouns = pronouns;
    }

    public bool Handles(MessengerKind kind) => kind == MessengerKind.KnighthoodOffered || kind == MessengerKind.LiveryOffered;

    public MessengerShown? Show(Messenger messenger, string playerClanId, float day)
    {
        string lordClanId = messenger.SubjectId;
        string lord = _names.Patron(lordClanId);
        bool dubbing = messenger.Kind == MessengerKind.KnighthoodOffered;

        if (dubbing ? !_patronOffers.WouldDub(lordClanId) : !_patronOffers.WouldRetain(lordClanId))
        {
            return null;
        }

        string text = dubbing
            ? lord + " sends for you: he would dub you knight for the day's work at his side, before the host."
            : lord + " has marked how you fight, and sends to offer you his livery by indenture, for a yearly fee and his good lordship.";
        var choices = new[]
        {
            new MessengerChoice(Accept, dubbing ? "Accept: go to " + lord + " and kneel" : "Accept: take " + lord + "'s livery", true, ""),
            new MessengerChoice(Decline, "Decline", true, ""),
            new MessengerChoice(Think, "I will think on it: ask " + lord + " in person when you will", true, "")
        };

        return new MessengerShown(
            dubbing ? "Knighthood offered" : "An offer of livery", _pronouns.For(IsLady(lordClanId), text), choices, "Not yet");
    }

    public MessengerAnswer Answer(Messenger messenger, string choiceId, string playerClanId, float day)
    {
        string lordClanId = messenger.SubjectId;
        string lord = _names.Patron(lordClanId);

        if (choiceId == Decline)
        {
            return new MessengerAnswer(new Outcome(true, "You send " + lord + "'s messenger back with your thanks, and decline."), true);
        }

        if (choiceId == Think)
        {
            return new MessengerAnswer(new Outcome(true, "You will think on " + lord + "'s offer. Ask in person, or in your ledger, when you will."), true);
        }

        Outcome outcome = messenger.Kind == MessengerKind.KnighthoodOffered
            ? _patronageAffairs.AnswerFieldDubbing(lordClanId)
            : _patronageAffairs.SeekIndenture(lordClanId);

        return new MessengerAnswer(outcome, outcome.Succeeded);
    }

    private bool IsLady(string clanId) => _campaignLookup.Clan(clanId)?.Leader?.IsFemale == true;
}
