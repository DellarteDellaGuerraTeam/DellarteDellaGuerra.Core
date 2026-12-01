namespace Bannerlord.Affinities.Domain.Retaining.Port;

/// <summary>Keeps, for each retained house, the last battle it won at its lord's side.</summary>
public interface IVictoryRoll
{
    SharedVictory? Find(string retainerClanId);
    void Save(SharedVictory sharedVictory);
}
