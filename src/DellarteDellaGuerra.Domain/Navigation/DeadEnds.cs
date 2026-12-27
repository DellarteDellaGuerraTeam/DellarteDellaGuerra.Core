using System.Collections.Concurrent;

namespace DellarteDellaGuerra.Domain.Navigation
{
    /// <summary>
    /// Remembers the path searches that found no way. The game repeats such a search on every frame
    /// for as long as the party keeps its target, and on a large map a search that finds no way goes
    /// through a whole land mass first. A search known to find no way is not repeated for
    /// <see cref="RetryHours"/> game hours.
    /// </summary>
    /// <remarks>
    /// A search is told by the face it starts from, the face it aims for, the way of travel asked for
    /// and what the party is able to do; the map itself does not change. Asked from the game's
    /// parallel party ticks, so the memory is safe to share between threads.
    /// </remarks>
    public sealed class DeadEnds
    {
        private const double RetryHours = 24;
        private const int Capacity = 4096;

        private readonly ConcurrentDictionary<(int FromFace, int ToFace, int Travel, int Ability), double> _hourFound = new();

        public bool IsKnown(int fromFace, int toFace, int travel, int ability, double hour)
        {
            if (!_hourFound.TryGetValue((fromFace, toFace, travel, ability), out double hourFound))
            {
                return false;
            }

            // A game loaded from an earlier hour searches afresh.
            return hour >= hourFound && hour - hourFound < RetryHours;
        }

        public void Remember(int fromFace, int toFace, int travel, int ability, double hour)
        {
            if (_hourFound.Count >= Capacity)
            {
                _hourFound.Clear();
            }

            _hourFound[(fromFace, toFace, travel, ability)] = hour;
        }
    }
}
