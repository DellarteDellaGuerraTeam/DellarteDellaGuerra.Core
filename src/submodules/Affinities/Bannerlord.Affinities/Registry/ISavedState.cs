using System.Collections.Generic;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// A piece of campaign state that is saved as a list of text lines under its own key. Reading an
/// empty list empties the state, which is how a new campaign starts clean.
/// </summary>
public interface ISavedState
{
    string Key { get; }
    List<string> Write();
    void Read(List<string> lines);
}
