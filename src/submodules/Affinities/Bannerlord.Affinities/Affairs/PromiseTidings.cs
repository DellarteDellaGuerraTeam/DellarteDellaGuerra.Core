using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player how the promises of a private war were settled: those he gave as a lord, and
/// one a lord gave him. A void promise is worded by whether the lord won his war: a lord who won
/// and has a void promise could not give the barony through no fault of his. A promise voided
/// because its barony lies outside its lord's realm says so. A promise voided because the house
/// it was made to can no longer take the barony is told as no fault of the lord's.
/// </summary>
public sealed class PromiseTidings
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IBaronies _baronies;
    private readonly Notifier _notifier;
    private readonly Names _names;

    public PromiseTidings(CampaignLookup campaignLookup, IBaronies baronies, Notifier notifier, Names names)
    {
        _campaignLookup = campaignLookup;
        _baronies = baronies;
        _notifier = notifier;
        _names = names;
    }

    /// <summary>The winners are the houses that won the war, and nobody when it ended unwon.</summary>
    public void Tell(IReadOnlyList<Promise> settled, IReadOnlyCollection<string>? winnerClanIds = null)
    {
        foreach (Promise promise in settled)
        {
            bool won = winnerClanIds is not null && winnerClanIds.Contains(promise.PatronClanId);

            if (promise.PatronClanId == _campaignLookup.PlayerClanId)
            {
                _notifier.Announce(AsTheLord(promise, won));
            }
            else if (promise.HeroId == _campaignLookup.PlayerHeroId)
            {
                _notifier.Announce(AsTheKnight(promise, won));
            }
        }
    }

    /// <summary>
    /// Tells the player of the promises voided because the house they were made to can no longer
    /// take the barony. No lord could keep such a word, so each is told as a void word of a lord who won.
    /// </summary>
    public void TellLapsed(IReadOnlyList<Promise> voided)
    {
        Tell(voided, voided.Select(promise => promise.PatronClanId).ToArray());
    }

    /// <summary>Tells the player of the promises voided because their barony lies outside their lord's realm.</summary>
    public void TellOutOfRealm(IReadOnlyList<Promise> voided)
    {
        foreach (Promise promise in voided)
        {
            if (promise.PatronClanId == _campaignLookup.PlayerClanId)
            {
                _notifier.Announce(OutOfRealm(promise, asTheLord: true));
            }
            else if (promise.HeroId == _campaignLookup.PlayerHeroId)
            {
                _notifier.Announce(OutOfRealm(promise, asTheLord: false));
            }
        }
    }

    /// <summary>The tiding of a promise voided because its barony lies outside its lord's realm.</summary>
    public string OutOfRealm(Promise promise, bool asTheLord) =>
        asTheLord
            ? Barony(promise) + " lies outside your realm and could not be held of you. Your word to "
              + _names.Patron(promise.ClanId) + " is void."
            : _names.Patron(promise.PatronClanId) + " cannot give you " + Barony(promise)
              + ": it lies outside his realm. His word to you is void.";

    private string AsTheLord(Promise promise, bool won)
    {
        string house = _names.Patron(promise.ClanId);

        return promise.Status == PromiseStatus.Kept ? house + " has " + Barony(promise) + " of your hand, as you promised." :
            promise.Status == PromiseStatus.Broken ? Barony(promise) + " could not be given. Your word to " + house
                                                     + " is broken, and they are left a claim to it." :
            won ? Barony(promise) + " cannot be given, through no fault of yours. Your word to " + house + " is void." :
            "Your war ends unwon, and your word to " + house + " with it.";
    }

    private string AsTheKnight(Promise promise, bool won)
    {
        string lord = _names.Patron(promise.PatronClanId);

        return promise.Status == PromiseStatus.Kept ? lord + " keeps his word: " + Barony(promise) + " is yours." :
            promise.Status == PromiseStatus.Broken ? lord + " breaks his word. You are left a claim to " + Barony(promise) + "." :
            won ? lord + " cannot give you " + Barony(promise) + ", through no fault of his. His word to you is void." :
            lord + "'s war ends unwon, and his word to you with it.";
    }

    private string Barony(Promise promise) => _baronies.NameOf(promise.TitleId) ?? "a barony";
}
