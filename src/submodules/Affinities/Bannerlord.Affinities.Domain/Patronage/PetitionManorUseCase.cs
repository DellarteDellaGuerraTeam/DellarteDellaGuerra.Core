using System;
using System.Linq;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Patronage;

public enum ManorPetitionResult
{
    Granted,
    NotRetained,
    FavourTooLow,
    NothingToGive
}

/// <summary>
/// A retainer asks his lord for land. A lord rewards a man high in his favour with the least of
/// the manors he can spare, and is thought a better lord for it.
/// </summary>
public sealed class PetitionManorUseCase
{
    private readonly IManorRepository _manorRepository;
    private readonly IFavourLedger _favourLedger;
    private readonly FavourBook _favourBook;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly PatronageRules _patronageRules;

    public PetitionManorUseCase(
        IManorRepository manorRepository,
        IFavourLedger favourLedger,
        FavourBook favourBook,
        Affinity affinity,
        GoodLordship goodLordship,
        PatronageRules patronageRules)
    {
        _manorRepository = manorRepository;
        _favourLedger = favourLedger;
        _favourBook = favourBook;
        _affinity = affinity;
        _goodLordship = goodLordship;
        _patronageRules = patronageRules;
    }

    /// <summary>The manor the lord would give, or null when he has none to spare.</summary>
    public Manor? Spare(string lordClanId) =>
        _manorRepository.HeldBy(lordClanId)
            .Where(manor => !manor.IsDemesne && !manor.IsChurchLand && manor.Status == ManorStatus.Held)
            .OrderBy(manor => manor.AnnualRent)
            .ThenBy(manor => manor.Id, StringComparer.Ordinal)
            .FirstOrDefault();

    public ManorPetitionResult Execute(string heroId, string clanId, string lordClanId, float day)
    {
        if (_affinity.LordOf(clanId) != lordClanId)
        {
            return ManorPetitionResult.NotRetained;
        }

        int favour = _favourLedger.FavourWith(heroId, lordClanId);

        if (favour < _patronageRules.FavourForManor)
        {
            return ManorPetitionResult.FavourTooLow;
        }

        Manor? manor = Spare(lordClanId);

        if (manor is null)
        {
            return ManorPetitionResult.NothingToGive;
        }

        _manorRepository.Save(manor with { HolderClanId = clanId, HostileSinceDay = null });
        _favourBook.Move(heroId, lordClanId, favour - _patronageRules.FavourSpentOnManor, FavourCause.Manor, day);
        _goodLordship.Judge(lordClanId, LordshipEvent.RetainerRewarded);

        return ManorPetitionResult.Granted;
    }
}
