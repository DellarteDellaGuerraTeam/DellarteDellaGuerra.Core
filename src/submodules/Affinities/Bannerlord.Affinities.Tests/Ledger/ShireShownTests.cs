using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.LedgerTests;

public class ShireShownTests
{
    private readonly Shire _kent = ShireFixtures.Royal("kent", "york");
    private readonly Shire _essex = ShireFixtures.Royal("essex", "york");
    private readonly ShireShown _shireShown = new();

    [Fact]
    public void Of_IsTheShireThePlayerStandsIn_WhenHePickedNone()
    {
        Shire? shown = _shireShown.Of(_kent, new[] { _kent, _essex });

        Assert.Same(_kent, shown);
    }

    [Fact]
    public void Of_IsTheShireHePicked_WhenItIsOfHisRealm()
    {
        _shireShown.Pick("essex");

        Shire? shown = _shireShown.Of(_kent, new[] { _kent, _essex });

        Assert.Same(_essex, shown);
    }

    [Fact]
    public void Of_IsTheShireHeStandsInAgain_WhenHeGoesBack()
    {
        _shireShown.Pick("essex");
        _shireShown.GoBack();

        Shire? shown = _shireShown.Of(_kent, new[] { _kent, _essex });

        Assert.Same(_kent, shown);
    }

    [Fact]
    public void Of_IsTheShireHeStandsIn_WhenTheShireHePickedIsNoLongerOfHisRealm()
    {
        _shireShown.Pick("essex");

        Shire? shown = _shireShown.Of(_kent, new[] { _kent });

        Assert.Same(_kent, shown);
    }

    [Fact]
    public void Of_IsTheShireHePicked_WhenHeStandsInNoShire()
    {
        _shireShown.Pick("essex");

        Shire? shown = _shireShown.Of(null, new[] { _kent, _essex });

        Assert.Same(_essex, shown);
    }

    [Fact]
    public void Of_IsNull_WhenHeStandsInNoShireAndPickedNone()
    {
        Shire? shown = _shireShown.Of(null, new[] { _kent, _essex });

        Assert.Null(shown);
    }
}
