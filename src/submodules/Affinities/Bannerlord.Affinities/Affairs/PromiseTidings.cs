using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player how the promises of a private war were settled: those he gave as a lord, and
/// one a lord gave him.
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

    public void Tell(IReadOnlyList<Promise> settled)
    {
        foreach (Promise promise in settled)
        {
            if (promise.PatronClanId == _campaignLookup.PlayerClanId)
            {
                _notifier.Announce(AsTheLord(promise));
            }
            else if (promise.HeroId == _campaignLookup.PlayerHeroId)
            {
                _notifier.Announce(AsTheKnight(promise));
            }
        }
    }

    private string AsTheLord(Promise promise)
    {
        string house = _names.Patron(promise.ClanId);

        return promise.Status == PromiseStatus.Kept ? house + " have " + Barony(promise) + " of your hand, as you promised." :
            promise.Status == PromiseStatus.Broken ? Barony(promise) + " could not be given. Your word to " + house
                                                     + " is broken, and they are left a claim to it." :
            "Your war ends unwon, and your word to " + house + " with it.";
    }

    private string AsTheKnight(Promise promise)
    {
        string lord = _names.Patron(promise.PatronClanId);

        return promise.Status == PromiseStatus.Kept ? lord + " keeps his word: " + Barony(promise) + " is yours." :
            promise.Status == PromiseStatus.Broken ? lord + " breaks his word. You are left a claim to " + Barony(promise) + "." :
            lord + "'s war ends unwon, and his word to you with it.";
    }

    private string Barony(Promise promise) => _baronies.NameOf(promise.TitleId) ?? "a barony";
}
