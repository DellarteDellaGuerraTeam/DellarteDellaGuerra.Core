using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Service;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// What a duty done other than by judgement leaves behind: the office's roll (pickings are a
/// corrupt act), the deed the patron sees (a duty done; a shortfall laid on a clerk, which is a duty
/// done in part; rents remitted, which the patron does not thank him for; or, when pickings have
/// become a habit, corruption), and the regard of the one of the place the way touched.
/// </summary>
public sealed class DutyConsequences
{
    private readonly CorruptionHabit _corruptionHabit;
    private readonly DutyDischarge _dutyDischarge;
    private readonly IRegard _regard;

    public DutyConsequences(CorruptionHabit corruptionHabit, DutyDischarge dutyDischarge, IRegard regard)
    {
        _corruptionHabit = corruptionHabit;
        _dutyDischarge = dutyDischarge;
        _regard = regard;
    }

    public void Follow(string heroId, string clanId, Office office, DutyOption option, float day)
    {
        bool corrupt = option.Choice == DutyChoice.TakePickings;
        _corruptionHabit.Record(office.Id, corrupt);
        DeedKind? deed = DeedOf(option, corrupt);

        if (deed is not null)
        {
            _dutyDischarge.Deed(heroId, office, clanId, deed.Value, day);
        }

        if (option.FolkHeroId is not null)
        {
            _regard.ChangeWithHero(heroId, option.FolkHeroId, option.FolkRegard);
        }
        else if (option.FolkClanId is not null)
        {
            _regard.Change(heroId, option.FolkClanId, option.FolkRegard);
        }
    }

    private static DeedKind? DeedOf(DutyOption option, bool corrupt) =>
        option.Choice == DutyChoice.NameTheClerk ? DeedKind.ClerkNamed :
        option.Choice == DutyChoice.RemitRents ? DeedKind.RentsRemitted :
        corrupt && option.PatronFavour < 0 ? DeedKind.JusticeSold :
        option.PatronFavour > 0 ? DeedKind.DutyDone :
        null;
}
