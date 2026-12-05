using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Service;

/// <summary>
/// The one way favour is moved. It sets a hero's favour with a patron and writes the change, with
/// its cause and day, into the history, so no rule that earns or spends favour can leave the
/// player without the reason. A move that leaves the favour where it was is not written.
/// </summary>
public sealed class FavourBook
{
    private readonly IFavourLedger _favourLedger;
    private readonly IFavourHistory _favourHistory;

    public FavourBook(IFavourLedger favourLedger, IFavourHistory favourHistory)
    {
        _favourLedger = favourLedger;
        _favourHistory = favourHistory;
    }

    public void Move(string heroId, string patronId, int favour, FavourCause cause, float day) =>
        Write(heroId, patronId, favour, cause, null, day);

    public void MoveByDeed(string heroId, string patronId, int favour, DeedKind deed, float day) =>
        Write(heroId, patronId, favour, FavourCause.Deed, deed, day);

    private void Write(string heroId, string patronId, int favour, FavourCause cause, DeedKind? deed, float day)
    {
        int before = _favourLedger.FavourWith(heroId, patronId);

        if (before == favour)
        {
            return;
        }

        _favourLedger.Set(heroId, patronId, favour);
        _favourHistory.Record(new FavourChange(heroId, patronId, before, favour, cause, deed, day));
    }
}
