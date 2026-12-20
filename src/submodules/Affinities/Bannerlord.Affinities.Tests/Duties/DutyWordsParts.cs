using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.DutiesTests;

/// <summary>
/// The words of the duties wired over a duty rig. Without a campaign every house and settlement is
/// named by its id, a shire by its name, and a day as "day 13".
/// </summary>
public sealed class DutyWordsParts
{
    public DutyWordsParts(DutyRig duty)
    {
        Names = new Names(new CampaignLookup(), duty.Rig.ShireMap, new PlaceNames());
        DutyWords = new DutyWords(Names, new FakeCalendar(), duty.Rules);
        CaseWords = new CaseWords(Names);
        DutyChoiceWords = new DutyChoiceWords(Names, CaseWords, DutyWords, new DutyDoneWords(Names, CaseWords, duty.Rules));
        DutyTidingWords = new DutyTidingWords(Names, DutyWords, duty.Rules);
    }

    public Names Names { get; }
    public DutyWords DutyWords { get; }
    public CaseWords CaseWords { get; }
    public DutyChoiceWords DutyChoiceWords { get; }
    public DutyTidingWords DutyTidingWords { get; }
}
