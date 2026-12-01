using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Jurisdiction;

public enum JurisdictionKind
{
    /// <summary>The king's shire: the Crown appoints its officers and takes its farm.</summary>
    Royal,

    /// <summary>A county palatine: a lay lord holds the king's rights in it.</summary>
    Palatine,

    /// <summary>A palatinate of the Church: a bishop's see holds the king's rights in it.</summary>
    Ecclesiastical
}

public enum SeatKind
{
    Town,
    Castle,
    Village
}

public readonly struct ShireSeat
{
    public ShireSeat(string settlementId, SeatKind kind)
    {
        SettlementId = settlementId;
        Kind = kind;
    }

    public string SettlementId { get; }
    public SeatKind Kind { get; }
}

/// <summary>
/// A shire and the government it lives under, as the host knows it today. CrownClanId is the
/// ruling house of the realm the shire lies in. PalatineClanId is the lay lord of a county
/// palatine. SeeId names the see that governs church land. A march is a border shire that has a
/// warden. IsPalatinate marks church land that its see holds as a county palatine, as the Bishop
/// of Durham did; any other church land is a liberty.
/// </summary>
public record Shire(
    string Id,
    string Name,
    JurisdictionKind Kind,
    IReadOnlyList<ShireSeat> Seats,
    string? CrownClanId,
    string? PalatineClanId = null,
    string? SeeId = null,
    string? SeeName = null,
    bool IsMarch = false,
    bool IsPalatinate = false);
