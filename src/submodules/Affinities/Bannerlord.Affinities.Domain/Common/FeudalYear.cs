namespace Bannerlord.Affinities.Domain.Common;

/// <summary>The campaign year: four seasons of twenty-one days, each of three weeks.</summary>
public static class FeudalYear
{
    public const int Days = 84;
    public const int Seasons = 4;
    public const int DaysInSeason = Days / Seasons;
    public const int DaysInWeek = 7;
}
