using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Service.Port;

public interface IDeedLog
{
    void Record(Deed deed);

    /// <summary>The hero's deeds, oldest first.</summary>
    IReadOnlyList<Deed> DeedsOf(string heroId);
}
