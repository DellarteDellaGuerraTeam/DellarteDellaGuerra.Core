using System;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;
using Microsoft.Extensions.Logging;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The one door every rumour goes through. Talk is only colour: a rumour that cannot be written
/// is logged and let drop, so no weekly round and no act of the player fails because of it.
/// </summary>
public sealed class CarefulRumourMill : IRumourMill
{
    private readonly TalkOfTheShire _talkOfTheShire;
    private readonly ILogger<CarefulRumourMill> _logger;

    public CarefulRumourMill(TalkOfTheShire talkOfTheShire, ILogger<CarefulRumourMill> logger)
    {
        _talkOfTheShire = talkOfTheShire;
        _logger = logger;
    }

    public void Spread(
        RumourKind kind,
        float day,
        string houseId,
        string? otherHouseId = null,
        string? placeId = null,
        string? thingId = null)
    {
        try
        {
            _talkOfTheShire.Spread(kind, day, houseId, otherHouseId, placeId, thingId);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Affinities talk: a {Kind} rumour of {House} could not be written and is dropped.", kind, houseId);
        }
    }
}
