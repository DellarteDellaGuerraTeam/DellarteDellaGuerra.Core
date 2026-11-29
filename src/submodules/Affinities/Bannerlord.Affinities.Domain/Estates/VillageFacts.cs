namespace Bannerlord.Affinities.Domain.Estates;

/// <summary>What the survey needs to know about a village to lay out its manors.</summary>
public readonly struct VillageFacts
{
    public VillageFacts(string villageId, string name, int hearths, bool isChurchLand)
    {
        VillageId = villageId;
        Name = name;
        Hearths = hearths;
        IsChurchLand = isChurchLand;
    }

    public string VillageId { get; }
    public string Name { get; }
    public int Hearths { get; }
    public bool IsChurchLand { get; }
}
