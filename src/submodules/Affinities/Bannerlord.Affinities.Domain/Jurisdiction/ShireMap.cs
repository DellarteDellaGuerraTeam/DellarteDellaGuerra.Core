using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;

namespace Bannerlord.Affinities.Domain.Jurisdiction;

/// <summary>
/// Looks shires up, and says who governs each: the Crown in a royal shire, the palatine lord in a
/// county palatine, the bishop's see in a palatinate of the Church.
/// </summary>
public sealed class ShireMap
{
    private readonly IShireProvider _shireProvider;
    private IReadOnlyList<Shire>? _indexedShires;
    private Dictionary<string, Shire> _shireBySettlementId = new();

    public ShireMap(IShireProvider shireProvider)
    {
        _shireProvider = shireProvider;
    }

    public IReadOnlyList<Shire> All() => _shireProvider.GetShires();

    public Shire? Find(string shireId) => All().FirstOrDefault(shire => shire.Id == shireId);

    public Shire? ShireOf(string settlementId)
    {
        IReadOnlyList<Shire> shires = All();

        // The host hands back the same list until something changed, so the index is rebuilt only then.
        if (!ReferenceEquals(shires, _indexedShires))
        {
            _shireBySettlementId = Index(shires);
            _indexedShires = shires;
        }

        return _shireBySettlementId.TryGetValue(settlementId, out Shire? shire) ? shire : null;
    }

    /// <summary>The house or see that holds the king's rights in the shire, or null when nobody does.</summary>
    public string? GovernorOf(Shire shire) =>
        shire.Kind == JurisdictionKind.Ecclesiastical ? shire.SeeId ?? shire.CrownClanId :
        shire.Kind == JurisdictionKind.Palatine ? shire.PalatineClanId ?? shire.CrownClanId :
        shire.CrownClanId;

    public bool IsSee(string patronId) => All().Any(shire => shire.SeeId == patronId);

    public string? SeeNameOf(string seeId) =>
        All().FirstOrDefault(shire => shire.SeeId == seeId)?.SeeName;

    private static Dictionary<string, Shire> Index(IReadOnlyList<Shire> shires)
    {
        var index = new Dictionary<string, Shire>();

        foreach (Shire shire in shires)
        {
            foreach (ShireSeat seat in shire.Seats)
            {
                index[seat.SettlementId] = shire;
            }
        }

        return index;
    }
}
