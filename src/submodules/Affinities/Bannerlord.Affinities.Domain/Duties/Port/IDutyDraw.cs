namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>Chance, for the duties: a whole number from 0 to below the count, so a test can say which.</summary>
public interface IDutyDraw
{
    int Below(int count);
}
