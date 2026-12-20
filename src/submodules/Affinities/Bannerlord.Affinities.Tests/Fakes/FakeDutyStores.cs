using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Duties.Port;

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
    public List<bool> Judgements { get; } = new();

    public void Record(bool sold) => Judgements.Add(sold);

    public IReadOnlyList<bool> Recent() => Judgements.ToList();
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

    public bool IsBesieged(string settlementId) => Besieged.Contains(settlementId);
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

public sealed class FakeRegard : IRegard
{
    public List<(string HeroId, string ClanId, int Points)> Changes { get; } = new();

    public void Change(string heroId, string clanId, int points) => Changes.Add((heroId, clanId, points));

    public int Of(string clanId) => Changes.Where(change => change.ClanId == clanId).Sum(change => change.Points);
}
