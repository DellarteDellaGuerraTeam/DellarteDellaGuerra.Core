using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Patronage;

public enum SeekIndentureResult
{
    Retained,
    FavourTooLow,
    Refused
}

/// <summary>
/// A gentleman asks a lord to retain him. A lord takes on a man he has seen serve, and wearing a
/// lord's livery makes a gentleman an esquire.
/// </summary>
public sealed class SeekIndentureUseCase
{
    private readonly IFavourLedger _favourLedger;
    private readonly SealIndentureUseCase _sealIndentureUseCase;
    private readonly StandingLadder _standingLadder;
    private readonly PatronageRules _patronageRules;

    public SeekIndentureUseCase(
        IFavourLedger favourLedger,
        SealIndentureUseCase sealIndentureUseCase,
        StandingLadder standingLadder,
        PatronageRules patronageRules)
    {
        _favourLedger = favourLedger;
        _sealIndentureUseCase = sealIndentureUseCase;
        _standingLadder = standingLadder;
        _patronageRules = patronageRules;
    }

    /// <summary>Why the lord's seal would be refused whatever the favour, or null.</summary>
    public IndentureResult? Refusal(string clanId, string lordClanId) =>
        _sealIndentureUseCase.Refusal(clanId, lordClanId);

    public SeekIndentureResult Execute(string heroId, string clanId, string lordClanId, float day)
    {
        if (_sealIndentureUseCase.Refusal(clanId, lordClanId) is not null)
        {
            return SeekIndentureResult.Refused;
        }

        if (_favourLedger.FavourWith(heroId, lordClanId) < _patronageRules.FavourForIndenture)
        {
            return SeekIndentureResult.FavourTooLow;
        }

        _sealIndentureUseCase.Execute(clanId, lordClanId, day);
        _standingLadder.Raise(heroId, Dignity.Esquire, day);

        return SeekIndentureResult.Retained;
    }
}
