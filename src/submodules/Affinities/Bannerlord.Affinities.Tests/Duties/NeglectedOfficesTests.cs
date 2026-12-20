using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class NeglectedOfficesTests
{
    private readonly DutyRig _duty = new();
    private readonly NeglectedOffices _neglectedOffices;
    private readonly DutyWordsParts _parts;

    public NeglectedOfficesTests()
    {
        _neglectedOffices = new NeglectedOffices(_duty.Rig.Offices, _duty.Duties, _duty.Discharge);
        _parts = new DutyWordsParts(_duty);
    }

    [Fact]
    public void OfPatron_NamesTheOffice_WhoseLastDutyWasLeftUndone()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        _duty.RoundOn(13f);

        Office office = Assert.Single(_neglectedOffices.OfPatron(DutyRig.Crown, DutyRig.Player));
        Assert.Equal(DutyRig.Sheriff, office.Id);
    }

    [Fact]
    public void OfPatron_IsEmpty_ForAnotherPatron_AndOnceTheNextDutyIsDone()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        _duty.RoundOn(13f);

        Assert.Empty(_neglectedOffices.OfPatron("beauchamp", DutyRig.Player));

        _duty.Discharge.Close(DutyRig.Sheriff, 21f);

        Assert.Empty(_neglectedOffices.OfPatron(DutyRig.Crown, DutyRig.Player));
    }

    [Fact]
    public void OfPatron_IsEmpty_WhenNoDutyWasNeglected()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);

        Assert.Empty(_neglectedOffices.OfPatron(DutyRig.Crown, DutyRig.Player));
    }

    [Fact]
    public void Reproach_SaysTheDutyLapsed_InOneSentence_OrNothing()
    {
        Office office = _duty.MakeSheriff();

        Assert.Equal(
            "You let your duty as Sheriff of warwickshire lapse, and I have not forgotten it.",
            _parts.DutyWords.Reproach(new[] { office }));
        Assert.Null(_parts.DutyWords.Reproach(Array.Empty<Office>()));
    }
}
