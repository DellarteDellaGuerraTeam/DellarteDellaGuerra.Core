using System.Collections.Generic;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class PeerageHeraldTests
{
    private const string Player = "player";
    private const string PlayerHero = "player-hero";

    private readonly Rig _rig = new();
    private readonly PeerageHerald _peerageHerald;

    public PeerageHeraldTests()
    {
        _rig.World.AddHouse(Player, PlayerHero);
        _peerageHerald = new PeerageHerald(_rig.DignityRoll, new Notifier(NullLogger<Notifier>.Instance));
    }

    [Fact]
    public void Observe_SaysNothing_TheFirstTimeItSeesTheHouse()
    {
        HoldAs(Dignity.Baron, Dignity.Earl);

        Assert.Null(_peerageHerald.Observe(Player));
    }

    [Fact]
    public void Observe_SaysHeHasRisenFromBaronToEarl_WhenHisHouseComesToHoldACounty()
    {
        HoldAs(Dignity.Baron, Dignity.Baron);
        _peerageHerald.Observe(Player);
        HoldAs(Dignity.Baron, Dignity.Earl);

        Assert.Equal("You have risen from baron to earl.", _peerageHerald.Observe(Player));
    }

    [Fact]
    public void Observe_SaysHeHasRisenFromBaronToEarl_WhenAKnightTakesACounty_ForTheLadderSaysKnightToBaron()
    {
        HoldAs(Dignity.Knight, null);
        _peerageHerald.Observe(Player);
        HoldAs(Dignity.Baron, Dignity.Earl);

        Assert.Equal("You have risen from baron to earl.", _peerageHerald.Observe(Player));
    }

    [Fact]
    public void Observe_SaysHeHasFallenFromEarlToBaron_WhenTheCountyIsLostAndABaronyKept()
    {
        HoldAs(Dignity.Baron, Dignity.Earl);
        _peerageHerald.Observe(Player);
        HoldAs(Dignity.Baron, Dignity.Baron);

        Assert.Equal("You have fallen from earl to baron.", _peerageHerald.Observe(Player));
    }

    [Fact]
    public void Observe_SaysHeHasFallenFromEarlToBaron_WhenEveryTitleIsLost_ForTheLapseToKnightIsTheLaddersToTell()
    {
        HoldAs(Dignity.Baron, Dignity.Earl);
        _peerageHerald.Observe(Player);
        HoldAs(Dignity.Baron, null);

        Assert.Equal("You have fallen from earl to baron.", _peerageHerald.Observe(Player));
        HoldAs(Dignity.Knight, null);
        Assert.Null(_peerageHerald.Observe(Player));
    }

    [Fact]
    public void Observe_SaysNothing_OfAChangeAtOrBelowABaronsDegree()
    {
        HoldAs(Dignity.Esquire, null);
        _peerageHerald.Observe(Player);
        HoldAs(Dignity.Knight, null);
        Assert.Null(_peerageHerald.Observe(Player));
        HoldAs(Dignity.Baron, Dignity.Baron);

        Assert.Null(_peerageHerald.Observe(Player));
    }

    [Fact]
    public void Observe_SaysNothing_ForTheFirstLookAfterItForgets()
    {
        HoldAs(Dignity.Baron, Dignity.Baron);
        _peerageHerald.Observe(Player);
        _peerageHerald.Forget();
        HoldAs(Dignity.Baron, Dignity.Earl);

        Assert.Null(_peerageHerald.Observe(Player));
    }

    [Fact]
    public void Observe_SaysHeHasRisenFromBaronToDuke_WhenAKnightTakesADukedomAfterTheFirstLookAtTheSessionStart()
    {
        HoldAs(Dignity.Knight, null);
        _peerageHerald.TakeFirstLook(Player);
        HoldAs(Dignity.Baron, Dignity.Duke);

        Assert.Equal("You have risen from baron to duke.", _peerageHerald.Observe(Player));
    }

    [Fact]
    public void Observe_SaysHeHasRisenFromBaronToDuke_WhenAKnightLoadedFromASaveTakesADukedomBeforeAnyLook()
    {
        HoldAs(Dignity.Knight, null);
        _peerageHerald.Observe(Player);
        PeerageHerald afterLoad = Loaded(_peerageHerald.Write());
        HoldAs(Dignity.Baron, Dignity.Duke);

        Assert.Equal("You have risen from baron to duke.", afterLoad.Observe(Player));
    }

    [Fact]
    public void TakeFirstLook_KeepsWhatTheSaveKnew_SoAChangeMadeBeforeTheLookIsStillTold()
    {
        HoldAs(Dignity.Knight, null);
        _peerageHerald.Observe(Player);
        PeerageHerald afterLoad = Loaded(_peerageHerald.Write());
        HoldAs(Dignity.Baron, Dignity.Duke);
        afterLoad.TakeFirstLook(Player);

        Assert.Equal("You have risen from baron to duke.", afterLoad.Observe(Player));
    }

    [Fact]
    public void Read_ForgetsTheHouse_WhenTheSaveHeldNothingOfIt()
    {
        HoldAs(Dignity.Baron, Dignity.Baron);
        _peerageHerald.Observe(Player);
        _peerageHerald.Read(new List<string>());
        HoldAs(Dignity.Baron, Dignity.Earl);

        Assert.Null(_peerageHerald.Observe(Player));
    }

    /// <summary>A fresh herald as a load leaves him: forgotten as the behaviours register, then read from the save.</summary>
    private PeerageHerald Loaded(List<string> lines)
    {
        var herald = new PeerageHerald(_rig.DignityRoll, new Notifier(NullLogger<Notifier>.Instance));
        herald.Forget();
        herald.Read(lines);

        return herald;
    }

    private void HoldAs(Dignity rung, Dignity? peerage)
    {
        _rig.StandingLadder.Place(PlayerHero, rung, 0f);

        if (peerage is null)
        {
            _rig.World.PeerageByClan.Remove(Player);
        }
        else
        {
            _rig.World.PeerageByClan[Player] = peerage.Value;
        }
    }
}
