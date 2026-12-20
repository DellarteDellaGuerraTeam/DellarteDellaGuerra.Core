using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.DutiesTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class BeginQuarrelUseCaseTests
{
    private readonly QuarrelParts _parts = new();

    [Fact]
    public void Begin_NamesAThingAtThePlace_DrawsItsDays_AndTheShireTalksOfIt()
    {
        _parts.Draw.Then(1, 1, 3);

        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f);

        Assert.Equal("wood", quarrel.ThingId);
        Assert.Equal("stoneleigh", quarrel.PlaceId);
        Assert.False(quarrel.RightWithFirst);
        Assert.Equal(20f, quarrel.SettleDay);
        Assert.Equal(31f, quarrel.LapseDay);
        Assert.Equal(QuarrelPart.None, quarrel.Part);
        Assert.Same(quarrel, _parts.Roll.Find(quarrel.Id));
        Rumour rumour = Assert.Single(_parts.Rig.Rumours.Rumours);
        Assert.Equal(RumourKind.QuarrelBegun, rumour.Kind);
        Assert.Equal(("beaumont", "clinton", "stoneleigh", "wood"), (rumour.HouseId, rumour.OtherHouseId, rumour.PlaceId, rumour.ThingId));
        Assert.Empty(_parts.Queue.All());
    }

    [Fact]
    public void Begin_DrawsEveryThingOfTheList_ButNeverTheThingOfTheShiresLastQuarrel()
    {
        _parts.Draw.Then(4, 0, 0, 4, 0, 0);

        Quarrel first = _parts.BeaumontAndClinton(day: 10f);
        Quarrel second = _parts.BeaumontAndClinton(day: 40f);

        Assert.Equal("fishery", first.ThingId);
        Assert.Equal("wardship", second.ThingId);
        Assert.Equal("wardship", _parts.Roll.LastThingIn(first.ShireId));
    }

    [Fact]
    public void Begin_AQuarrelOfThePlayersMan_PutsHisManFirst_AndSendsHimAMessenger()
    {
        _parts.Retain("clinton", QuarrelParts.Player);

        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f);

        Assert.Equal(QuarrelPart.HisMan, quarrel.Part);
        Assert.Equal("clinton", quarrel.FirstHouseId);
        Assert.Equal(10f, _parts.Roll.LastTouchingThePlayer());
        Messenger messenger = Assert.Single(_parts.Queue.All());
        Assert.Equal(MessengerKind.HisManAtLaw, messenger.Kind);
        Assert.Equal(quarrel.Id.ToString(), messenger.SubjectId);
        Assert.Equal(quarrel.LapseDay, messenger.LapseDay);
    }

    [Fact]
    public void Begin_InAShireWhereThePlayerIsSheriff_BringsTheQuarrelBeforeHisCourt()
    {
        _parts.Duty.MakeSheriff();

        Quarrel quarrel = _parts.BeaumontAndClinton();

        Assert.Equal(QuarrelPart.HisCourt, quarrel.Part);
        Assert.Equal(MessengerKind.QuarrelBeforeHisCourt, Assert.Single(_parts.Queue.All()).Kind);
        Assert.Null(_parts.Roll.LastTouchingThePlayer());
    }

    [Fact]
    public void Begin_OverThePlayersManor_StopsItsRents_WhileTheQuarrelLasts()
    {
        Manor manor = _parts.PlayersManor();
        _parts.Retain(QuarrelParts.Player, "warwick");

        Quarrel quarrel = _parts.BeaumontAndClinton(holdingId: manor.Id, first: "clinton", second: QuarrelParts.Player);

        Assert.Equal(QuarrelPart.HisHolding, quarrel.Part);
        Assert.Equal(QuarrelParts.Player, quarrel.FirstHouseId);
        Assert.Equal("croft", quarrel.ThingId);
        Assert.Equal(MessengerKind.HisHoldingContested, Assert.Single(_parts.Queue.All()).Kind);
        Assert.Null(_parts.EstateIncome.CollectorOf(manor));
        Assert.Equal(RentBar.InQuarrel, _parts.EstateIncome.WhyNoRent(manor));

        _parts.Ending.Dropped(quarrel, 12f);

        Assert.Equal(QuarrelParts.Player, _parts.EstateIncome.CollectorOf(manor));
    }

    [Fact]
    public void OfficeAccounts_PayNoFee_ForAnOfficeInQuarrel()
    {
        Office office = _parts.Duty.MakeSheriff();
        var accounts = new OfficeAccounts(_parts.Rig.Offices, _parts.Rig.OfficeCatalogue, _parts.Rig.DailyRate, _parts.Roll);
        Assert.Equal(2, accounts.Draw().Count);
        _parts.Retain(QuarrelParts.Player, "warwick");

        _parts.BeaumontAndClinton(holdingId: office.Id, first: QuarrelParts.Player, second: "clinton");

        Assert.Empty(accounts.Draw());
    }
}
