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
/// man of his degree can fee. One house can be left out: the player chooses his own lord, and no
/// house picks him for its lord, because he decides himself who wears his livery.
/// </summary>
public sealed class LordsRetainUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly IRealms _realms;
    private readonly SealIndentureUseCase _sealIndentureUseCase;
    private readonly Suitors _suitors;
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;
    private readonly OfficeRegister _officeRegister;
    private readonly DignityRoll _dignityRoll;

    public LordsRetainUseCase(
        IIndentureRepository indentureRepository,
        IRealms realms,
        SealIndentureUseCase sealIndentureUseCase,
        Suitors suitors,
        GoodLordship goodLordship,
        RetainingRules retainingRules,
        OfficeRegister officeRegister,
        DignityRoll dignityRoll)
    {
        _indentureRepository = indentureRepository;
        _realms = realms;
        _sealIndentureUseCase = sealIndentureUseCase;
        _suitors = suitors;
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
        _officeRegister = officeRegister;
        _dignityRoll = dignityRoll;
    }

    public RetainingRound Execute(IReadOnlyList<string> clanIds, string? exemptClanId, float day)
    {
        // Sealing and leaving raise and lower nobody, so each house's degree is read once for the round.
        using (_dignityRoll.HoldStill())
        {
            return Retain(clanIds, exemptClanId, day);
        }
    }

    private RetainingRound Retain(IReadOnlyList<string> clanIds, string? exemptClanId, float day)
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

    private string? ChooseLord(string clanId, IReadOnlyList<string> clanIds, string? exemptClanId) =>
        clanIds
            .Where(lordClanId => lordClanId != exemptClanId && _suitors.Refusal(clanId, lordClanId) is null)
            .OrderByDescending(lordClanId => _goodLordship.ScoreOf(lordClanId))
            .ThenByDescending(lordClanId => _realms.RelationBetween(clanId, lordClanId))
            .ThenBy(lordClanId => lordClanId, StringComparer.Ordinal)
            .FirstOrDefault();
}
