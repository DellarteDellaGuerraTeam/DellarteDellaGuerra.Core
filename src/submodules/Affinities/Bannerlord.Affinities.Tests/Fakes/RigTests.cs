using Bannerlord.Affinities.Domain.Common;
using Xunit;

namespace Bannerlord.Affinities.Tests.Fakes;

public class RigTests
{
    [Fact]
    public void Rig_WiresTheWholeDomain_WithoutThrowing()
    {
        var rig = new Rig();

        Assert.Equal(Dignity.Commoner, rig.StandingLadder.RankOf("nobody"));
    }
}
