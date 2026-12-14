using System;
using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The ranks a ladder lane's men stand in at the lane's waiting spot while its ladders are stormed:
/// the ladders' own wait position, where vanilla's infantry waits for them to be raised. Only a
/// short queue waits at each ladder's foot (LadderQueueRule.MenToQueue); the rest stand here, each
/// in his own place, until he is called to the queue. With every man queued at the foot, a lane's
/// 270 men made one crowd round its two ladders.
///
/// Men first take cover behind the lane's barricades, a few ranks deep (BarricadeCover); only those
/// who find no place there stand in the ranks at the waiting spot.
/// </summary>
public class WaitingRanks
{
    // More places than any formation has men.
    private const int PlaceCount = 800;

    private readonly LadderQueueRule _ladderQueueRule;
    private readonly IReadOnlyList<(float X, float Y, int Arc)> _places;
    private readonly IReadOnlyList<(float X, float Y, int Arc)> _cover;
    private readonly IReadOnlyList<Vec3> _coverPlaces;
    private readonly float _height;
    // A man in cover holds -(place + 1).
    private readonly Dictionary<Agent, int> _placeOfMan = new();
    private readonly HashSet<int> _taken = new();
    private readonly HashSet<int> _coverTaken = new();

    public WaitingRanks(LadderQueueRule ladderQueueRule, Vec3 front, Vec2 towardWall, float widthMetres, IReadOnlyList<Vec3> coverPlaces)
    {
        _ladderQueueRule = ladderQueueRule;
        _places = ladderQueueRule.RankPlaces((front.x, front.y), (towardWall.x, towardWall.y), widthMetres, PlaceCount);
        _coverPlaces = coverPlaces;
        _cover = coverPlaces.Select(place => (place.x, place.y, 0)).ToList();
        _height = front.z;
        Front = front;
    }

    public Vec3 Front { get; }

    public int Count => _placeOfMan.Count;

    public int InCover => _coverTaken.Count;

    public int CoverPlaces => _cover.Count;

    public bool Holds(Agent agent)
    {
        return _placeOfMan.ContainsKey(agent);
    }

    /// <summary>
    /// Sends a man to the free cover place nearest him, else to the free rank place nearest him,
    /// unless he already has one.
    /// </summary>
    public void Stand(Agent agent)
    {
        if (_placeOfMan.ContainsKey(agent))
        {
            return;
        }

        var position = (agent.Position.x, agent.Position.y);
        var cover = _ladderQueueRule.PlaceFor(_cover, _coverTaken, position);

        if (cover >= 0)
        {
            _coverTaken.Add(cover);
            _placeOfMan[agent] = -(cover + 1);
            Send(agent, _coverPlaces[cover]);
            return;
        }

        var place = _ladderQueueRule.PlaceFor(_places, _taken, position);

        if (place < 0)
        {
            return;
        }

        _taken.Add(place);
        _placeOfMan[agent] = place;
        Send(agent, new Vec3(_places[place].X, _places[place].Y, _height));
    }

    /// <summary>Frees the places of men who fell or left the formation.</summary>
    public void ForgetAllBut(Formation formation)
    {
        foreach (var agent in _placeOfMan.Keys.Where(agent => !agent.IsActive() || agent.Formation != formation).ToList())
        {
            Leave(agent, liftScriptedMove: true);
        }
    }

    /// <summary>Frees every place and lifts every man's scripted move.</summary>
    public void LeaveAll()
    {
        foreach (var agent in _placeOfMan.Keys.ToList())
        {
            Leave(agent, liftScriptedMove: true);
        }
    }

    /// <summary>
    /// Frees a man's place. His scripted move is lifted only when nothing steers him next: a man
    /// called to the queue or up a ladder is sent on at once.
    /// </summary>
    public void Leave(Agent agent, bool liftScriptedMove)
    {
        if (!_placeOfMan.TryGetValue(agent, out var place))
        {
            return;
        }

        _placeOfMan.Remove(agent);

        if (place < 0)
        {
            _coverTaken.Remove(-place - 1);
        }
        else
        {
            _taken.Remove(place);
        }

        if (liftScriptedMove && agent.IsActive())
        {
            agent.DisableScriptedMovement();
        }
    }

    private static void Send(Agent agent, Vec3 place)
    {
        var target = new WorldPosition(TaleWorlds.MountAndBlade.Mission.Current.Scene, UIntPtr.Zero, place, false);
        agent.SetScriptedPosition(ref target, addHumanLikeDelay: false);
    }
}
