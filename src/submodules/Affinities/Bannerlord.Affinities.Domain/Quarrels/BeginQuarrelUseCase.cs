using System.Globalization;
using System.Linq;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// Two neighbours fall into a quarrel. The thing is the player's manor or office when the quarrel
/// is over one, else a mill, a wood, the bounds of their lands, a wardship or a fishery at the
/// place, drawn evenly but never the thing of the shire's last quarrel; with whom the right seems to lie, and the day the lords' weight settles it, are drawn
/// now. The talk of the shire hears of it at once. When it touches the player a messenger rides
/// to him: his man asks his maintenance, his holding is contested, or, when he is the sheriff or
/// the justice of the shire, the houses bring it before his court.
/// </summary>
public sealed class BeginQuarrelUseCase
{
    private static readonly string[] Things = { "mill", "wood", "boundary", "wardship", "fishery" };

    private readonly IQuarrelRoll _quarrelRoll;
    private readonly IQuarrelDraw _quarrelDraw;
    private readonly IOfficeRepository _officeRepository;
    private readonly Affinity _affinity;
    private readonly MessengerPost _messengerPost;
    private readonly IRumourMill _rumourMill;
    private readonly QuarrelRules _quarrelRules;

    public BeginQuarrelUseCase(
        IQuarrelRoll quarrelRoll,
        IQuarrelDraw quarrelDraw,
        IOfficeRepository officeRepository,
        Affinity affinity,
        MessengerPost messengerPost,
        IRumourMill rumourMill,
        QuarrelRules quarrelRules)
    {
        _quarrelRoll = quarrelRoll;
        _quarrelDraw = quarrelDraw;
        _officeRepository = officeRepository;
        _affinity = affinity;
        _messengerPost = messengerPost;
        _rumourMill = rumourMill;
        _quarrelRules = quarrelRules;
    }

    public Quarrel Begin(NeighbourPair pair, string? playerClanId, float day)
    {
        NeighbourPair ordered = PlayersSideFirst(pair, playerClanId);
        QuarrelPart part = PartFor(ordered, playerClanId);
        string thingId = ordered.HoldingId ?? DrawThing(ordered.ShireId);
        _quarrelRoll.NoteThing(ordered.ShireId, thingId);
        bool rightWithFirst = _quarrelDraw.Below(2) == 0;
        float settleDay = day + _quarrelRules.SettleAfterDays + _quarrelDraw.Below(_quarrelRules.SettleSpreadDays);

        var quarrel = new Quarrel(
            _quarrelRoll.NextId(), ordered.FirstHouseId, ordered.SecondHouseId, thingId, ordered.PlaceId, ordered.ShireId,
            day, settleDay, day + _quarrelRules.LastsDays, rightWithFirst, part, ordered.HoldingId);
        _quarrelRoll.Save(quarrel);

        if (quarrel.TouchesThePlayer)
        {
            _quarrelRoll.NoteTouchingThePlayer(day);
        }

        _rumourMill.Spread(RumourKind.QuarrelBegun, day, quarrel.FirstHouseId, quarrel.SecondHouseId, quarrel.PlaceId, quarrel.ThingId);
        SendMessenger(quarrel);

        return quarrel;
    }

    /// <summary>How the quarrel of the pair would touch the player.</summary>
    public QuarrelPart PartFor(NeighbourPair pair, string? playerClanId)
    {
        if (playerClanId is null)
        {
            return QuarrelPart.None;
        }

        if (pair.FirstHouseId == playerClanId && pair.HoldingId is not null)
        {
            return QuarrelPart.HisHolding;
        }

        if (_affinity.LordOf(pair.FirstHouseId) == playerClanId)
        {
            return QuarrelPart.HisMan;
        }

        return pair.FirstHouseId != playerClanId && pair.SecondHouseId != playerClanId && JudgesIn(pair.ShireId, playerClanId)
            ? QuarrelPart.HisCourt
            : QuarrelPart.None;
    }

    /// <summary>Whether the player is the sheriff or a justice of the shire.</summary>
    public bool JudgesIn(string shireId, string playerClanId) =>
        _officeRepository.InShire(shireId).Any(office =>
            office.HolderClanId == playerClanId && office.SeatId == shireId
            && (office.Kind == OfficeKind.Sheriff || office.Kind == OfficeKind.JusticeOfThePeace));

    // Drawn evenly over every thing but the one the shire's last quarrel was over.
    private string DrawThing(string shireId)
    {
        string? last = _quarrelRoll.LastThingIn(shireId);
        string[] fresh = Things.Where(thing => thing != last).ToArray();

        return fresh[_quarrelDraw.Below(fresh.Length)];
    }

    // The player's house, or his man, is always the first party, so the words can say "your man" of the first.
    private NeighbourPair PlayersSideFirst(NeighbourPair pair, string? playerClanId)
    {
        bool secondIsHis = playerClanId is not null
                           && (pair.SecondHouseId == playerClanId || _affinity.LordOf(pair.SecondHouseId) == playerClanId);

        return secondIsHis
            ? new NeighbourPair(pair.SecondHouseId, pair.FirstHouseId, pair.PlaceId, pair.ShireId, pair.HoldingId)
            : pair;
    }

    private void SendMessenger(Quarrel quarrel)
    {
        MessengerKind? kind =
            quarrel.Part == QuarrelPart.HisMan ? MessengerKind.HisManAtLaw :
            quarrel.Part == QuarrelPart.HisHolding ? MessengerKind.HisHoldingContested :
            quarrel.Part == QuarrelPart.HisCourt ? MessengerKind.QuarrelBeforeHisCourt :
            null;

        if (kind is not null)
        {
            _messengerPost.Send(kind.Value, quarrel.Id.ToString(CultureInfo.InvariantCulture), quarrel.StartDay, quarrel.LapseDay);
        }
    }
}
