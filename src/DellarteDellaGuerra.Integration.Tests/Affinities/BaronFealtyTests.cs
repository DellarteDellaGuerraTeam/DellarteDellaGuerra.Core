using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class BaronFealtyTests
{
    private readonly BaronFealty _baronFealty = new();

    [Fact]
    public void Before_AsksNothing_WhenTheHouseIsSwornToTheRealmTheBaronyLiesIn()
    {
        Assert.Equal(FealtyStep.None, _baronFealty.Before("england", false, "england"));
    }

    [Fact]
    public void Before_AsksNothing_WhenTheSeatStandsInNoRealm()
    {
        Assert.Equal(FealtyStep.None, _baronFealty.Before("scotland", false, null));
    }

    [Fact]
    public void Before_SwearsInFirst_WhenTheHouseIsOfNoRealm()
    {
        Assert.Equal(FealtyStep.SwearIn, _baronFealty.Before(null, false, "england"));
    }

    [Theory]
    [InlineData("england")]
    [InlineData("scotland")]
    public void Before_SwearsInFirst_WhenTheHouseOnlyServesARealmForPay(string clanRealmId)
    {
        Assert.Equal(FealtyStep.SwearIn, _baronFealty.Before(clanRealmId, true, "england"));
    }

    [Fact]
    public void Before_Refuses_WhenTheHouseIsSwornToAnotherRealm()
    {
        Assert.Equal(FealtyStep.Refuse, _baronFealty.Before("scotland", false, "england"));
    }
}
