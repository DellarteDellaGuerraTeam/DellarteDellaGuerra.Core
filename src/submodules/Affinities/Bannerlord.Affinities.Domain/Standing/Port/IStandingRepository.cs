using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Standing.Port;

public interface IStandingRepository
{
    GentryStanding? Find(string heroId);
    IReadOnlyList<GentryStanding> GetAll();
    void Save(GentryStanding standing);
    void Remove(string heroId);
}
