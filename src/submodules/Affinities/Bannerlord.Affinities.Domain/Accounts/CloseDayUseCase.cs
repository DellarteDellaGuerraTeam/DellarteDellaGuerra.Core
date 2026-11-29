using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;

namespace Bannerlord.Affinities.Domain.Accounts;

/// <summary>
/// Draws up the day's accounts from every source and puts them in the book. The houses are paid
/// through the game's own clan finances, which read the book; a bishop's see has no clan, so what
/// it nets goes straight into its treasury.
/// </summary>
public sealed class CloseDayUseCase
{
    private readonly IReadOnlyList<IAccountSource> _accountSources;
    private readonly AccountBook _accountBook;
    private readonly ShireMap _shireMap;
    private readonly ISeeTreasury _seeTreasury;

    public CloseDayUseCase(
        IEnumerable<IAccountSource> accountSources,
        AccountBook accountBook,
        ShireMap shireMap,
        ISeeTreasury seeTreasury)
    {
        _accountSources = accountSources.ToList();
        _accountBook = accountBook;
        _shireMap = shireMap;
        _seeTreasury = seeTreasury;
    }

    /// <summary>Draws the accounts up without paying anyone, as after a load.</summary>
    public void DrawUp()
    {
        _accountBook.Replace(_accountSources.SelectMany(accountSource => accountSource.Draw()));
    }

    /// <summary>Draws the accounts up and pays the sees their day's takings.</summary>
    public void Execute()
    {
        DrawUp();

        foreach (string partyId in _accountBook.Parties())
        {
            if (_shireMap.IsSee(partyId))
            {
                _seeTreasury.Deposit(partyId, _accountBook.NetOf(partyId));
            }
        }
    }
}
