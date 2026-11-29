using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;

namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>
/// The peerage the rules read. The house that rules a realm is a king's whatever titles it holds,
/// so that no ruler is ever taken into a subject's livery or office; every other house has the
/// peerage its titles give it.
/// </summary>
public sealed class SovereignPeerage : IPeerage
{
    private readonly ISovereigns _sovereigns;
    private readonly IPeerage _titledPeerage;

    public SovereignPeerage(ISovereigns sovereigns, IPeerage titledPeerage)
    {
        _sovereigns = sovereigns;
        _titledPeerage = titledPeerage;
    }

    public Dignity? PeerageOf(string clanId) =>
        _sovereigns.RulesARealm(clanId) ? Dignity.King : _titledPeerage.PeerageOf(clanId);
}
