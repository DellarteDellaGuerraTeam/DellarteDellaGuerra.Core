using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>
/// The degree of a whole house: the higher of its head's place on the gentry ladder and the
/// peerage its titles give it. A house whose head never climbed the ladder is a lord born, so it
/// counts as a knight's house when it holds no title.
/// </summary>
public sealed class DignityRoll
{
    private readonly IStandingRepository _standingRepository;
    private readonly IHouseholds _households;
    private readonly IPeerage _peerage;
    private readonly Dictionary<string, Dignity> _heldDegreeByClanId = new();
    private int _holds;

    public DignityRoll(IStandingRepository standingRepository, IHouseholds households, IPeerage peerage)
    {
        _standingRepository = standingRepository;
        _households = households;
        _peerage = peerage;
    }

    public Dignity Of(string clanId)
    {
        if (_holds > 0 && _heldDegreeByClanId.TryGetValue(clanId, out Dignity held))
        {
            return held;
        }

        Dignity degree = Read(clanId);

        if (_holds > 0)
        {
            _heldDegreeByClanId[clanId] = degree;
        }

        return degree;
    }

    /// <summary>
    /// Reads each house's degree only once until the returned hold is disposed. A round that
    /// raises and lowers nobody holds the roll still, so that it asks for each degree once
    /// rather than once for every pair of houses it weighs. Holds may nest; the degrees are read
    /// afresh once the last one is let go.
    /// </summary>
    public IDisposable HoldStill()
    {
        _holds++;

        return new Hold(this);
    }

    private Dignity Read(string clanId)
    {
        string? headId = _households.HeadOf(clanId);
        GentryStanding? standing = headId is null ? null : _standingRepository.Find(headId);
        Dignity gentry = standing?.Rank ?? Dignity.Knight;
        Dignity? peerage = _peerage.PeerageOf(clanId);

        return peerage is not null && peerage > gentry ? peerage.Value : gentry;
    }

    private void LetGo()
    {
        _holds--;

        if (_holds == 0)
        {
            _heldDegreeByClanId.Clear();
        }
    }

    private sealed class Hold : IDisposable
    {
        private readonly DignityRoll _dignityRoll;
        private bool _released;

        public Hold(DignityRoll dignityRoll)
        {
            _dignityRoll = dignityRoll;
        }

        public void Dispose()
        {
            if (_released)
            {
                return;
            }

            _released = true;
            _dignityRoll.LetGo();
        }
    }
}
