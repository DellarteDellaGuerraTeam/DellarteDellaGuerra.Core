using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Estates.Port;

public interface IManorRepository
{
    Manor? Find(string manorId);
    IReadOnlyList<Manor> GetAll();
    IReadOnlyList<Manor> InVillage(string villageId);
    IReadOnlyList<Manor> HeldBy(string clanId);
    void Save(Manor manor);
}
