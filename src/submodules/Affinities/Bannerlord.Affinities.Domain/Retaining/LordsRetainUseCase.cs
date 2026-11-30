using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>What a round of retaining changed: the indentures sealed, and those a house left to seal a new one.</summary>
public record RetainingRound(IReadOnlyList<Indenture> Sealed, IReadOnlyList<Indenture> Left);

/// <summary>
/// The lords build their affinities. Every house that serves nobody looks among the houses of its
/// realm for a greater lord it thinks well of, and takes the fee of the one with the best name
/// for good lordship. A house already retained leaves its lord for one with a clearly better
/// name, though only a few houses change livery in one round, and gives back the offices the old
/// lord gave it. No lord takes more houses than a
/// man of his degree can fee. One house can be left out, so that the player chooses his own lord.
/// </summary>
public sealed class LordsRetainUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly IRealms _realms;
    private readonly SealIndentureUseCase _sealIndentureUseCase;
    private readonly RetainerWillingness _retainerWillingness;
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;
    private readonly DignityRoll _dignityRoll;
    private readonly OfficeRegister _officeRegister;

    public LordsRetainUseCase(
        IIndentureRepository indentureRepository,
        IRealms realms,
        SealIndentureUseCase sealIndentureUseCase,
        RetainerWillingness retainerWillingness,
        GoodLordship goodLordship,
        RetainingRules retainingRules,
        DignityRoll dignityRoll,
        OfficeRegister officeRegister)
    {
        _indentureRepository = indentureRepository;
        _realms = realms;
        _sealIndentureUseCase = sealIndentureUseCase;
        _retainerWillingness = retainerWillingness;
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
        _dignityRoll = dignityRoll;
        _officeRegister = officeRegister;
    }

    public RetainingRound Execute(IReadOnlyList<string> clanIds, string? exemptClanId, float day)
    {
        var sealedIndentures = new List<Indenture>();
        var left = new List<Indenture>();

        foreach (string clanId in clanIds)
        {
            Indenture? current = _indentureRepository.FindByRetainer(clanId);

            if (clanId == exemptClanId
                || (current is not null && left.Count >= _retainingRules.HousesChangingLordsPerRound))
            {
                continue;
            }

            string? lordClanId = ChooseLord(clanId, clanIds, exemptClanId);

            if (lordClanId is null)
            {
                continue;
            }

            if (current is not null)
            {
                _indentureRepository.Remove(clanId);
                _officeRegister.VacateGiftsOf(clanId, current.LordClanId);
                left.Add(current);
            }

            _sealIndentureUseCase.Execute(clanId, lordClanId, day);
            sealedIndentures.Add(_indentureRepository.FindByRetainer(clanId)!);
        }

        return new RetainingRound(sealedIndentures, left);
    }

    private string? ChooseLord(string clanId, IReadOnlyList<string> clanIds, string? exemptClanId)
    {
        string? realmId = _realms.RealmOf(clanId);

        if (realmId is null)
        {
            return null;
        }

        return clanIds
            .Where(lordClanId => lordClanId != exemptClanId && _realms.RealmOf(lordClanId) == realmId)
            .Where(lordClanId => _sealIndentureUseCase.Unfitness(clanId, lordClanId) is null)
            .Where(HasRoom)
            .Where(lordClanId => _retainerWillingness.WouldServe(
                clanId, lordClanId, _realms.RelationBetween(clanId, lordClanId)))
            .OrderByDescending(lordClanId => _goodLordship.ScoreOf(lordClanId))
            .ThenByDescending(lordClanId => _realms.RelationBetween(clanId, lordClanId))
            .ThenBy(lordClanId => lordClanId, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    private bool HasRoom(string lordClanId) =>
        _indentureRepository.GetByLord(lordClanId).Count
        < _retainingRules.MostRetainersFor(_dignityRoll.Of(lordClanId));
}
