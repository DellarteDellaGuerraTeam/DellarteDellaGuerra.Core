using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Tests.Fakes;

public sealed class FakeDutyRepository : IDutyRepository
{
    public Dictionary<string, Duty> Duties { get; } = new();
    public Dictionary<string, DutyCycle> CycleByOffice { get; } = new();

    public Duty? Find(string officeId) => Duties.TryGetValue(officeId, out Duty? duty) ? duty : null;

    public IReadOnlyList<Duty> All() => Duties.Values.ToList();

    public void Save(Duty duty) => Duties[duty.OfficeId] = duty;

    public void Remove(string officeId) => Duties.Remove(officeId);

    public DutyCycle? FindCycle(string officeId) => CycleByOffice.TryGetValue(officeId, out DutyCycle? cycle) ? cycle : null;

    public IReadOnlyList<DutyCycle> Cycles() => CycleByOffice.Values.ToList();

    public void SaveCycle(DutyCycle cycle) => CycleByOffice[cycle.OfficeId] = cycle;

    public void RemoveCycle(string officeId) => CycleByOffice.Remove(officeId);
}

public sealed class FakeJudgementRoll : IJudgementRoll
{
    public Dictionary<string, List<bool>> ByOffice { get; } = new();

    /// <summary>The roll of one office, made when first asked for.</summary>
    public List<bool> Of(string officeId)
    {
        if (!ByOffice.TryGetValue(officeId, out List<bool>? roll))
        {
            roll = new List<bool>();
            ByOffice[officeId] = roll;
        }

        return roll;
    }

    public void Record(string officeId, bool corrupt) => Of(officeId).Add(corrupt);

    public IReadOnlyList<bool> Recent(string officeId) => Of(officeId).ToList();
}

/// <summary>Tells every watch added to it, so a rig's register can be watched after it is made.</summary>
public sealed class FakeVacancyWatches : IVacancyWatch
{
    public List<IVacancyWatch> Watches { get; } = new();
    public List<string> Vacated { get; } = new();

    void IVacancyWatch.Vacated(string officeId)
    {
        Vacated.Add(officeId);

        foreach (IVacancyWatch watch in Watches)
        {
            watch.Vacated(officeId);
        }
    }
}

public sealed class FakeOutlaws : IOutlawsAbroad
{
    public HashSet<string> OutlawShires { get; } = new();
    public HashSet<string> EnemyShires { get; } = new();
    public List<int> AskedAtLeast { get; } = new();

    public bool OutlawBandIn(string shireId, int atLeast)
    {
        AskedAtLeast.Add(atLeast);

        return OutlawShires.Contains(shireId);
    }

    public bool EnemyBandIn(string clanId, string shireId, int atLeast) => EnemyShires.Contains(shireId);
}

public sealed class FakeWorks : ISettlementWorks
{
    public List<(string SettlementId, int Amount)> Funded { get; } = new();

    public void FundRepairs(string settlementId, int amount) => Funded.Add((settlementId, amount));
}

/// <summary>Draws what it is told, in order, and 0 once it has nothing left to tell.</summary>
public sealed class FakeDutyDraw : IDutyDraw
{
    public Queue<int> Next { get; } = new();
    public List<int> Counts { get; } = new();

    public int Below(int count)
    {
        Counts.Add(count);

        return Next.Count == 0 ? 0 : Math.Min(Next.Dequeue(), count - 1);
    }
}

public sealed class FakeSieges : ISieges
{
    public HashSet<string> Besieged { get; } = new();
    public HashSet<string> Raided { get; } = new();

    public bool IsBesieged(string settlementId) => Besieged.Contains(settlementId);

    public bool IsRaided(string settlementId) => Raided.Contains(settlementId);
}

public sealed class FakeProvisions : IProvisions
{
    public Dictionary<string, int> Food { get; } = new();
    public Dictionary<string, int> Men { get; } = new();
    public List<(string HeroId, string SettlementId, int Amount)> FoodHandedOver { get; } = new();
    public List<(string HeroId, string SettlementId, int Amount)> MenHandedOver { get; } = new();

    public int FoodOf(string heroId) => Food.TryGetValue(heroId, out int food) ? food : 0;

    public int MenOf(string heroId) => Men.TryGetValue(heroId, out int men) ? men : 0;

    public void HandOverFood(string heroId, string settlementId, int amount)
    {
        Food[heroId] = FoodOf(heroId) - amount;
        FoodHandedOver.Add((heroId, settlementId, amount));
    }

    public void HandOverMen(string heroId, string settlementId, int amount)
    {
        Men[heroId] = MenOf(heroId) - amount;
        MenHandedOver.Add((heroId, settlementId, amount));
    }
}

public sealed class FakePlaceNotables : IPlaceNotables
{
    public Dictionary<string, string> NotableByPlace { get; } = new();

    public string? NotableOf(string settlementId) => NotableByPlace.TryGetValue(settlementId, out string? heroId) ? heroId : null;
}

public sealed class FakeRegard : IRegard
{
    public List<(string HeroId, string ClanId, int Points)> Changes { get; } = new();

    public void Change(string heroId, string clanId, int points) => Changes.Add((heroId, clanId, points));

    public List<(string HeroId, string OtherHeroId, int Points)> HeroChanges { get; } = new();

    public void ChangeWithHero(string heroId, string otherHeroId, int points) => HeroChanges.Add((heroId, otherHeroId, points));

    public int Of(string clanId) => Changes.Where(change => change.ClanId == clanId).Sum(change => change.Points);
}
