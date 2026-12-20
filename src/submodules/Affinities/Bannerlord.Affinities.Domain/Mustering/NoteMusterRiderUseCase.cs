using Bannerlord.Affinities.Domain.Mustering.Port;

namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>
/// Writes down that a called house was free to ride to its lord and was sent to him. Only such a
/// house can be judged at the end as called out for nothing.
/// </summary>
public sealed class NoteMusterRiderUseCase
{
    private readonly IMusterRoll _musterRoll;

    public NoteMusterRiderUseCase(IMusterRoll musterRoll)
    {
        _musterRoll = musterRoll;
    }

    /// <summary>Returns whether the house was newly written down.</summary>
    public bool Execute(string lordClanId, string clanId)
    {
        MusterCall? musterCall = _musterRoll.Find(lordClanId);

        if (musterCall is null || !musterCall.Calls(clanId) || musterCall.Rode(clanId))
        {
            return false;
        }

        _musterRoll.Save(musterCall.WithRider(clanId));

        return true;
    }
}
