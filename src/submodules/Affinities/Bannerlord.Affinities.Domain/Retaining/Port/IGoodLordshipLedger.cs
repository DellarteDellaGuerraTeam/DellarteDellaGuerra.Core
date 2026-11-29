namespace Bannerlord.Affinities.Domain.Retaining.Port;

/// <summary>
/// How well each lord is known to keep faith with his men, from 0 to 100. A house nobody has
/// judged yet stands at the middle.
/// </summary>
public interface IGoodLordshipLedger
{
    int? Find(string lordClanId);
    void Set(string lordClanId, int score);
}
