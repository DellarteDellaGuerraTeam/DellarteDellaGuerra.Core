using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Offices.Port;

public interface IOfficeRepository
{
    Office? Find(string officeId);
    IReadOnlyList<Office> GetAll();
    IReadOnlyList<Office> InShire(string shireId);
    IReadOnlyList<Office> HeldBy(string clanId);
    void Save(Office office);
    void Remove(string officeId);
}
