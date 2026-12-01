using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Spi;

/// <summary>
/// The shires when no host draws them: every town and castle is the head of a royal shire made of
/// itself and the villages bound to it. The list is rebuilt once a day, since a crown can change.
/// </summary>
public sealed class FiefShireProvider : IShireProvider, IShireDrawing
{
    private IReadOnlyList<Shire> _shires = new List<Shire>();
    private int _builtOnDay = -1;

    public IReadOnlyList<Shire> GetShires()
    {
        if (Campaign.Current is null)
        {
            return new List<Shire>();
        }

        int today = (int)CampaignTime.Now.ToDays;

        if (today != _builtOnDay)
        {
            _shires = Settlement.All.Where(settlement => settlement.IsFortification).Select(ShireOf).ToList();
            _builtOnDay = today;
        }

        return _shires;
    }

    public void Forget() => _builtOnDay = -1;

    private static Shire ShireOf(Settlement fortification)
    {
        var seats = new List<ShireSeat>
        {
            new(fortification.StringId, fortification.IsTown ? SeatKind.Town : SeatKind.Castle)
        };

        seats.AddRange(fortification.BoundVillages.Select(village =>
            new ShireSeat(village.Settlement.StringId, SeatKind.Village)));

        return new Shire(
            fortification.StringId,
            fortification.Name.ToString(),
            JurisdictionKind.Royal,
            seats,
            fortification.OwnerClan?.Kingdom?.RulingClan?.StringId);
    }
}
