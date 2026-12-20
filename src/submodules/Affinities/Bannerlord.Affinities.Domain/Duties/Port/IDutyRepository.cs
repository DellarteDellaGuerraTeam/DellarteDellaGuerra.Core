using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>The open duties of the player's offices, one per office, and how each office's duties run.</summary>
public interface IDutyRepository
{
    Duty? Find(string officeId);
    IReadOnlyList<Duty> All();
    void Save(Duty duty);
    void Remove(string officeId);

    DutyCycle? FindCycle(string officeId);
    IReadOnlyList<DutyCycle> Cycles();
    void SaveCycle(DutyCycle cycle);
    void RemoveCycle(string officeId);
}
