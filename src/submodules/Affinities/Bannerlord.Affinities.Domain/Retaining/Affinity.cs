using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Reads who serves whom. A lord's affinity is every house retained by him, and every house
/// retained by one of those in turn.
/// </summary>
public sealed class Affinity
{
    private readonly IIndentureRepository _indentureRepository;

    public Affinity(IIndentureRepository indentureRepository)
    {
        _indentureRepository = indentureRepository;
    }

    public string? LordOf(string retainerClanId) =>
        _indentureRepository.FindByRetainer(retainerClanId)?.LordClanId;

    public IReadOnlyList<string> RetainersOf(string lordClanId) =>
        _indentureRepository.GetByLord(lordClanId).Select(indenture => indenture.RetainerClanId).ToList();

    public int RetainerCountOf(string lordClanId) => _indentureRepository.GetByLord(lordClanId).Count;

    /// <summary>The whole following of a lord: his retainers, their retainers, and so on down.</summary>
    public IReadOnlyList<string> FollowingOf(string lordClanId)
    {
        var following = new List<string>();
        var pending = new Queue<string>();
        pending.Enqueue(lordClanId);

        while (pending.Count > 0)
        {
            foreach (string retainerClanId in RetainersOf(pending.Dequeue()))
            {
                // A house already counted cannot be counted twice, which also stops a loop.
                if (retainerClanId == lordClanId || following.Contains(retainerClanId))
                {
                    continue;
                }

                following.Add(retainerClanId);
                pending.Enqueue(retainerClanId);
            }
        }

        return following;
    }

    /// <summary>Whether the house serves the lord, directly or through another lord.</summary>
    public bool Follows(string clanId, string lordClanId)
    {
        var visited = new HashSet<string>();
        string? current = LordOf(clanId);

        while (current is not null && visited.Add(current))
        {
            if (current == lordClanId)
            {
                return true;
            }

            current = LordOf(current);
        }

        return false;
    }
}
