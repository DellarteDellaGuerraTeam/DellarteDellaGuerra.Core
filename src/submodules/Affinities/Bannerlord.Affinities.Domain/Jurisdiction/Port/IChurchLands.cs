namespace Bannerlord.Affinities.Domain.Jurisdiction.Port;

/// <summary>
/// Which villages are church land today, as the host draws them. The manor survey asks here when
/// it lays out a village, and the offices ask here whose gift a bailiff is, so a village's manors
/// and its bailiff never disagree.
/// </summary>
public interface IChurchLands
{
    bool IsChurchLand(string villageId);
}
