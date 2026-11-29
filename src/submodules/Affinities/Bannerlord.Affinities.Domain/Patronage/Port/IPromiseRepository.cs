using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Patronage.Port;

public interface IPromiseRepository
{
    IReadOnlyList<Promise> GetAll();
    void Save(Promise promise);
}
