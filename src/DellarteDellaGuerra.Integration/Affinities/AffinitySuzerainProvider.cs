using Bannerlord.Affinities.Api;
using Bannerlord.PrivateWars.Domain.Port;
using TaleWorlds.CampaignSystem;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// Whom a house follows into a private war: its feudal liege, and failing one, the lord whose
/// livery it wears. That is how a retained man, the player included, is drawn into his lord's
/// quarrels. Like the feudal link, the bond stops at a realm's border.
/// </summary>
public sealed class AffinitySuzerainProvider : IVersionedSuzerainProvider
{
    private readonly IVersionedSuzerainProvider _feudalHierarchy;
    private readonly IAffinitiesApi _affinitiesApi;

    public AffinitySuzerainProvider(IVersionedSuzerainProvider feudalHierarchy, IAffinitiesApi affinitiesApi)
    {
        _feudalHierarchy = feudalHierarchy;
        _affinitiesApi = affinitiesApi;
    }

    public long? Revision =>
        _feudalHierarchy.Revision is long revision ? unchecked(revision + _affinitiesApi.AffinityRevision) : null;

    public string? GetSuzerain(string clanId) => _feudalHierarchy.GetSuzerain(clanId) ?? LordInTheSameRealm(clanId);

    private string? LordInTheSameRealm(string clanId)
    {
        string? lordClanId = _affinitiesApi.GetLordOf(clanId);

        if (lordClanId is null)
        {
            return null;
        }

        Kingdom? realm = Clan.FindFirst(clan => clan.StringId == clanId)?.Kingdom;
        Kingdom? lordRealm = Clan.FindFirst(clan => clan.StringId == lordClanId)?.Kingdom;

        return realm is not null && realm == lordRealm ? lordClanId : null;
    }
}
