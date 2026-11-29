namespace Bannerlord.Affinities.Domain.Service.Port;

public interface IEnlistmentRepository
{
    Enlistment? Find(string heroId);
    void Save(Enlistment enlistment);
    void Remove(string heroId);
}
