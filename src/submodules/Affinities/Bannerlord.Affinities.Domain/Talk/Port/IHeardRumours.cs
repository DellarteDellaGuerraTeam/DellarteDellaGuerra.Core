namespace Bannerlord.Affinities.Domain.Talk.Port;

/// <summary>Which rumours the player has been told already, by anyone.</summary>
public interface IHeardRumours
{
    bool HasHeard(int serial);
    void Hear(int serial);
}
