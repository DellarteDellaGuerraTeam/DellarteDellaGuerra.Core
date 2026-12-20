using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Talk.Port;

/// <summary>The rumours remembered, oldest first.</summary>
public interface IRumourLog
{
    IReadOnlyList<Rumour> All();
    void Add(Rumour rumour);
    void Forget(int serial);
}
