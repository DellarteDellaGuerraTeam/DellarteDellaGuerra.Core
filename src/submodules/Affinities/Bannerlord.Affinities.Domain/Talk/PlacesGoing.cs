using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>
/// What a lord tells the player when asked whether there is a place going for a man like him:
/// at most three openings, one of each kind, the best kind first. An office in the lord's own
/// gift is best, then his livery or his company, then his lord's private war with baronies to
/// promise to a knight or an esquire, then an office of the shire in another's gift, last a
/// manor of the shire the player could buy today, the cheapest.
/// </summary>
public sealed class PlacesGoing
{
    private const int MostTold = 3;

    private readonly OfficeOpenings _officeOpenings;
    private readonly SeekIndentureUseCase _seekIndentureUseCase;
    private readonly Affinity _affinity;
    private readonly FeudBaronies _feudBaronies;
    private readonly ShireMap _shireMap;
    private readonly IManorRepository _manorRepository;
    private readonly PurchaseManorUseCase _purchaseManorUseCase;
    private readonly StandingLadder _standingLadder;
    private readonly PatronageRules _patronageRules;

    public PlacesGoing(
        OfficeOpenings officeOpenings,
        SeekIndentureUseCase seekIndentureUseCase,
        Affinity affinity,
        FeudBaronies feudBaronies,
        ShireMap shireMap,
        IManorRepository manorRepository,
        PurchaseManorUseCase purchaseManorUseCase,
        StandingLadder standingLadder,
        PatronageRules patronageRules)
    {
        _officeOpenings = officeOpenings;
        _seekIndentureUseCase = seekIndentureUseCase;
        _affinity = affinity;
        _feudBaronies = feudBaronies;
        _shireMap = shireMap;
        _manorRepository = manorRepository;
        _purchaseManorUseCase = purchaseManorUseCase;
        _standingLadder = standingLadder;
        _patronageRules = patronageRules;
    }

    /// <summary>
    /// The openings the lord tells of. Whether he would take the player into his company is the
    /// game's to say, so it is passed in.
    /// </summary>
    public IReadOnlyList<Opening> Told(
        string lordClanId, string playerHeroId, string playerClanId, string? shireId, bool wouldEnlist)
    {
        var openings = new List<Opening?>
        {
            _officeOpenings.InTheGiftOf(lordClanId, playerHeroId, playerClanId).FirstOrDefault(),
            Livery(lordClanId, playerClanId),
            wouldEnlist ? new Opening(OpeningKind.Company, lordClanId) : null,
            Baronies(lordClanId, playerHeroId),
            shireId is null ? null : _officeOpenings.OfTheShire(shireId, playerHeroId, playerClanId, lordClanId).FirstOrDefault(),
            shireId is null ? null : Manor(shireId, playerClanId)
        };

        return openings.Where(opening => opening is not null).Select(opening => opening!).Take(MostTold).ToList();
    }

    private Opening? Livery(string lordClanId, string playerClanId) =>
        _seekIndentureUseCase.Refusal(playerClanId, lordClanId) is null
            ? new Opening(OpeningKind.Livery, lordClanId, Amount: _patronageRules.FavourForIndenture)
            : null;

    private Opening? Baronies(string lordClanId, string playerHeroId)
    {
        if (!_patronageRules.PromiseIsAheadOf(_standingLadder.RankOf(playerHeroId)))
        {
            return null;
        }

        string warLordClanId = _affinity.LordOf(lordClanId) ?? lordClanId;
        var feud = _feudBaronies.FirstGivable(warLordClanId, (_, _) => false);

        return feud is null ? null : new Opening(OpeningKind.BaroniesToPromise, warLordClanId, feud.Value.EnemyClanId);
    }

    private Opening? Manor(string shireId, string playerClanId)
    {
        Shire? shire = _shireMap.Find(shireId);

        if (shire is null)
        {
            return null;
        }

        Manor? cheapest = shire.Seats
            .Where(seat => seat.Kind == SeatKind.Village)
            .SelectMany(seat => _manorRepository.InVillage(seat.SettlementId))
            .Where(manor => _purchaseManorUseCase.Refusal(playerClanId, manor) is null)
            .OrderBy(manor => _purchaseManorUseCase.PriceOf(manor))
            .ThenBy(manor => manor.Id, System.StringComparer.Ordinal)
            .FirstOrDefault();

        return cheapest is null
            ? null
            : new Opening(OpeningKind.ManorForSale, cheapest.HolderClanId, cheapest.Id, _purchaseManorUseCase.PriceOf(cheapest));
    }
}
