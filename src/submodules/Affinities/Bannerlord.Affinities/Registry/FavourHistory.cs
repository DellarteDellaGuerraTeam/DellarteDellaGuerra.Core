using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The changes of favour, so the ledger can show a player why his favour with a lord or a see rose
/// or fell. Only the player's hero ever has favour moved: every deed is recorded for him, every
/// petition and the console are his, an indenture breaks with favour lost only when he walks away,
/// and an heir inherits favour only when he takes up the player's house. So nothing here needs to
/// know who the player is: each hero keeps his newest changes and forgets the older ones, which
/// holds the save to a few lines for each hero who was ever the player.
/// Line: HeroId|PatronId|Before|After|Cause|Deed|Day, the deed empty unless the cause is one.
/// </summary>
public sealed class FavourHistory : IFavourHistory, ISavedState
{
    private const int ChangesKeptPerHero = 20;

    private readonly SaveLine _saveLine;
    private readonly List<FavourChange> _changes = new();

    public FavourHistory(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesFavourHistory";

    public void Record(FavourChange change)
    {
        _changes.Add(change);

        List<FavourChange> ofTheHero = _changes.Where(kept => kept.HeroId == change.HeroId).ToList();

        if (ofTheHero.Count > ChangesKeptPerHero)
        {
            _changes.Remove(ofTheHero[0]);
        }
    }

    public IReadOnlyList<FavourChange> ChangesOf(string heroId) =>
        _changes.Where(change => change.HeroId == heroId).Reverse().ToList();

    public List<string> Write() =>
        _changes.Select(change => _saveLine.Write(
                change.HeroId, change.PatronId, change.Before, change.After, change.Cause, change.Deed, change.Day))
            .ToList();

    public void Read(List<string> lines)
    {
        _changes.Clear();

        foreach (string line in lines)
        {
            FavourChange? change = Parse(_saveLine.Read(line));

            if (change is not null)
            {
                _changes.Add(change);
            }
        }
    }

    /// <summary>The change a saved line holds, or null when the line cannot be read.</summary>
    private FavourChange? Parse(string[] fields)
    {
        FavourCause? cause = fields.Length < 7 ? null : _saveLine.Enum<FavourCause>(fields[4]);
        DeedKind? deed = fields.Length < 7 ? null : _saveLine.Enum<DeedKind>(fields[5]);

        if (cause is null || (cause == FavourCause.Deed && deed is null))
        {
            return null;
        }

        return new FavourChange(
            fields[0], fields[1], _saveLine.Whole(fields[2]), _saveLine.Whole(fields[3]), cause.Value,
            cause == FavourCause.Deed ? deed : null, _saveLine.Number(fields[6]) ?? 0f);
    }
}
