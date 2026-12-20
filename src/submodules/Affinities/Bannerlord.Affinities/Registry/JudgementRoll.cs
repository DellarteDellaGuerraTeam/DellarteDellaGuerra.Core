using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The player's judgements at court, as they are saved: whether each was sold, oldest first. Only
/// the newest few are kept, more than any rule looks back on. A save made before there were
/// judgements loads with none. Line: 1 for a judgement sold, 0 for one given as the right lay.
/// </summary>
public sealed class JudgementRoll : IJudgementRoll, ISavedState
{
    private const int Kept = 20;

    private readonly SaveLine _saveLine;
    private readonly List<bool> _sold = new();

    public JudgementRoll(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesJudgements";

    public void Record(bool sold)
    {
        _sold.Add(sold);

        if (_sold.Count > Kept)
        {
            _sold.RemoveAt(0);
        }
    }

    public IReadOnlyList<bool> Recent() => _sold.ToList();

    public List<string> Write() => _sold.Select(sold => _saveLine.Write(sold)).ToList();

    public void Read(List<string> lines)
    {
        _sold.Clear();

        foreach (string line in lines.Skip(System.Math.Max(0, lines.Count - Kept)))
        {
            _sold.Add(_saveLine.Flag(line));
        }
    }
}
