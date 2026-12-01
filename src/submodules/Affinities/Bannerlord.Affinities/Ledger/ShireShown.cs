using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// Remembers which shire the Offices page shows. It is the shire the player stands in until he
/// picks another shire of his realm, and again when the shire he picked is no longer of his realm.
/// </summary>
public sealed class ShireShown
{
    private string? _pickedShireId;

    public void Pick(string shireId)
    {
        _pickedShireId = shireId;
    }

    public void GoBack()
    {
        _pickedShireId = null;
    }

    public Shire? Of(Shire? whereHeStands, IReadOnlyList<Shire> shiresOfHisRealm) =>
        shiresOfHisRealm.FirstOrDefault(shire => shire.Id == _pickedShireId) ?? whereHeStands;
}
