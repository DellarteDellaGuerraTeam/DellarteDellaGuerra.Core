namespace Bannerlord.Affinities.Affairs;

/// <summary>Writes a campaign day as the date the player reads, which only the running campaign knows.</summary>
public interface ICalendar
{
    string Date(float day);
}
