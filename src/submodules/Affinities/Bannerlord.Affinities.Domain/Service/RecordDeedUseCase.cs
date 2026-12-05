using System;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Service;

/// <summary>Writes a deed into the log and moves the hero's favour with the patron who saw it.</summary>
public sealed class RecordDeedUseCase
{
    private readonly IDeedLog _deedLog;
    private readonly IFavourLedger _favourLedger;
    private readonly FavourBook _favourBook;
    private readonly DeedTariff _deedTariff;
    private readonly ServiceRules _serviceRules;

    public RecordDeedUseCase(
        IDeedLog deedLog,
        IFavourLedger favourLedger,
        FavourBook favourBook,
        DeedTariff deedTariff,
        ServiceRules serviceRules)
    {
        _deedLog = deedLog;
        _favourLedger = favourLedger;
        _favourBook = favourBook;
        _deedTariff = deedTariff;
        _serviceRules = serviceRules;
    }

    /// <summary>Returns the hero's favour with the patron after the deed.</summary>
    public int Execute(string heroId, string patronId, DeedKind kind, float day)
    {
        _deedLog.Record(new Deed(heroId, patronId, kind, day));

        int favour = _favourLedger.FavourWith(heroId, patronId) + _deedTariff.FavourFor(kind);
        int clamped = Math.Max(0, Math.Min(_serviceRules.MaximumFavour, favour));
        _favourBook.MoveByDeed(heroId, patronId, clamped, kind, day);

        return clamped;
    }
}
