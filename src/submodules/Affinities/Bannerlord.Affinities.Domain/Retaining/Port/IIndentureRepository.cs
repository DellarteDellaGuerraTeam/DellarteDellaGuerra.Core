using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Retaining.Port;

public interface IIndentureRepository
{
    Indenture? FindByRetainer(string retainerClanId);
    IReadOnlyList<Indenture> GetByLord(string lordClanId);
    IReadOnlyList<Indenture> GetAll();
    void Save(Indenture indenture);
    void Remove(string retainerClanId);
}
