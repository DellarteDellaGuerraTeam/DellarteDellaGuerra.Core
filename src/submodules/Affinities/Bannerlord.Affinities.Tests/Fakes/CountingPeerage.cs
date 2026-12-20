using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;

namespace Bannerlord.Affinities.Tests.Fakes;

/// <summary>
/// Passes the peerage through from another source and counts how often it was asked. The roll of
/// degrees asks it once for every degree it reads, so the count is how many degrees were read.
/// </summary>
public sealed class CountingPeerage : IPeerage
{
    private readonly IPeerage _peerage;

    public CountingPeerage(IPeerage peerage)
    {
        _peerage = peerage;
    }

    public int Asked { get; private set; }

    public Dignity? PeerageOf(string clanId)
    {
        Asked++;

        return _peerage.PeerageOf(clanId);
    }
}
