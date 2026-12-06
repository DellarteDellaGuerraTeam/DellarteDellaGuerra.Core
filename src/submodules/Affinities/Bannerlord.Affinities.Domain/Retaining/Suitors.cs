using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// The houses that would take a lord's fee today. A house is a suitor when it is of his realm,
/// when he could retain it at all, when his livery has room for one more house, and when it would
/// serve him: it thinks well enough of him, and a house already retained only comes over for a
/// clearly better name. The weekly round and a lord who retains by his own hand both ask here, so
/// they judge alike.
/// </summary>
public sealed class Suitors
{
    private readonly IOverlords _overlords;
    private readonly IRealms _realms;
    private readonly IIndentureRepository _indentureRepository;
    private readonly SealIndentureUseCase _sealIndentureUseCase;
    private readonly RetainerWillingness _retainerWillingness;
    private readonly RetainingRules _retainingRules;
    private readonly DignityRoll _dignityRoll;

    public Suitors(
        IOverlords overlords,
        IRealms realms,
        IIndentureRepository indentureRepository,
        SealIndentureUseCase sealIndentureUseCase,
        RetainerWillingness retainerWillingness,
        RetainingRules retainingRules,
        DignityRoll dignityRoll)
    {
        _overlords = overlords;
        _realms = realms;
        _indentureRepository = indentureRepository;
        _sealIndentureUseCase = sealIndentureUseCase;
        _retainerWillingness = retainerWillingness;
        _retainingRules = retainingRules;
        _dignityRoll = dignityRoll;
    }

    /// <summary>The houses that would take the lord's fee today, the highest degree first, then by id.</summary>
    public IReadOnlyList<string> Of(string lordClanId) =>
        _overlords.GetHouses()
            .Where(clanId => Refusal(clanId, lordClanId) is null)
            .OrderByDescending(clanId => _dignityRoll.Of(clanId))
            .ThenBy(clanId => clanId, StringComparer.Ordinal)
            .ToList();

    /// <summary>Why the house would not take the lord's fee today, or null when it would.</summary>
    public RetainSuitorResult? Refusal(string clanId, string lordClanId)
    {
        string? realmId = _realms.RealmOf(clanId);

        if (realmId is null || _realms.RealmOf(lordClanId) != realmId)
        {
            return RetainSuitorResult.OtherRealm;
        }

        if (_sealIndentureUseCase.Unfitness(clanId, lordClanId) is not null)
        {
            return RetainSuitorResult.Unfit;
        }

        if (!HasRoom(lordClanId))
        {
            return RetainSuitorResult.LiveryFull;
        }

        if (!_retainerWillingness.WouldServe(clanId, lordClanId, _realms.RelationBetween(clanId, lordClanId)))
        {
            return RetainSuitorResult.Unwilling;
        }

        return null;
    }

    /// <summary>
    /// The houses that only ill will keeps from the lord's fee: each would take it today if it
    /// thought well enough of him.
    /// </summary>
    public IReadOnlyList<string> KeptAwayByIllWill(string lordClanId) =>
        _overlords.GetHouses()
            .Where(clanId => Refusal(clanId, lordClanId) == RetainSuitorResult.Unwilling
                             && _retainerWillingness.WouldServe(clanId, lordClanId, _retainingRules.WillingnessRelation))
            .ToList();

    /// <summary>
    /// The lowest name for good lordship that would bring the lord a house today: the least asked
    /// by any house that only its present lord's name keeps from his fee. Null when there is no
    /// such house.
    /// </summary>
    public int? LowestNameThatWinsAHouse(string lordClanId)
    {
        List<int> names = _overlords.GetHouses()
            .Where(clanId => Refusal(clanId, lordClanId) == RetainSuitorResult.Unwilling)
            .Select(clanId => _retainerWillingness.NameThatWinsOver(
                clanId, lordClanId, _realms.RelationBetween(clanId, lordClanId)))
            .Where(name => name is not null)
            .Select(name => name!.Value)
            .ToList();

        return names.Count == 0 ? null : names.Min();
    }

    /// <summary>
    /// Whether any house of the lord's realm is gentle and of lesser degree than his own. A lord
    /// retains only such a house, so a man with none beneath him retains nobody, whatever his name.
    /// </summary>
    public bool HasHousesBeneath(string lordClanId)
    {
        string? realmId = _realms.RealmOf(lordClanId);
        Dignity degree = _dignityRoll.Of(lordClanId);

        return _overlords.GetHouses().Any(clanId =>
            clanId != lordClanId
            && _realms.RealmOf(clanId) == realmId
            && _dignityRoll.Of(clanId) >= Dignity.Gentleman
            && _dignityRoll.Of(clanId) < degree);
    }

    /// <summary>Whether the lord retains fewer houses than a man of his degree can fee.</summary>
    public bool HasRoom(string lordClanId) =>
        _indentureRepository.GetByLord(lordClanId).Count
        < _retainingRules.MostRetainersFor(_dignityRoll.Of(lordClanId));
}
