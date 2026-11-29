using System;
using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Domain.Accounts;

/// <summary>Turns a yearly sum into what falls due each day.</summary>
public sealed class DailyRate
{
    public int Of(int annualSum) =>
        (int)Math.Round(annualSum / (double)FeudalYear.Days, MidpointRounding.AwayFromZero);
}
