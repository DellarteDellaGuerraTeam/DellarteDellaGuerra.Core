using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Accounts;

/// <summary>One part of the economy that moves gold every day.</summary>
public interface IAccountSource
{
    IReadOnlyList<AccountLine> Draw();
}
