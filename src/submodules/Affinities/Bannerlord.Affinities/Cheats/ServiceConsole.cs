using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Sets the stage for the player's soldiering from the console: writes down days he served a
/// house as a soldier, so that what those days are worth can be seen without playing them.
/// </summary>
public sealed class ServiceConsole
{
    private const int MostDaysAtOnce = 1000;

    private const string Usage =
        "Usage: affinities.add_days_served <lordClanId> <1-1000>  (days the player served that house as a soldier)";

    private readonly CampaignLookup _campaignLookup;
    private readonly IServiceRoll _serviceRoll;
    private readonly ArmsPrice _armsPrice;
    private readonly KnownIds _knownIds;

    public ServiceConsole(
        CampaignLookup campaignLookup, IServiceRoll serviceRoll, ArmsPrice armsPrice, KnownIds knownIds)
    {
        _campaignLookup = campaignLookup;
        _serviceRoll = serviceRoll;
        _armsPrice = armsPrice;
        _knownIds = knownIds;
    }

    public string AddDaysServed(List<string> args)
    {
        if (args.Count < 2 || !int.TryParse(args[1], out int days) || days < 1 || days > MostDaysAtOnce)
        {
            return Usage;
        }

        if (!_knownIds.IsHouse(args[0]))
        {
            return _knownIds.NoHouse(args[0]) + "\n" + Usage;
        }

        string heroId = _campaignLookup.PlayerHeroId!;

        for (int day = 0; day < days; day++)
        {
            _serviceRoll.AddDay(heroId, args[0]);
        }

        return days + " days of soldiering under " + args[0] + " written down. You have served "
               + _armsPrice.DaysServed(heroId) + " days in all, and the heralds ask " + _armsPrice.Of(heroId)
               + " denars for a grant of arms.";
    }
}
