namespace DellarteDellaGuerra.Domain.SiegeOutfit
{
    /// <summary>
    /// The outfit player clan heroes wear in one kind of mission. With <see cref="FillEmptyGroupsFrom" />, an empty
    /// weapon or armour group of <see cref="Outfit" /> is taken whole from that other outfit.
    /// </summary>
    public readonly struct HeroOutfitRoute
    {
        public HeroOutfitRoute(MissionType missionType, Outfit outfit, Outfit? fillEmptyGroupsFrom = null)
        {
            MissionType = missionType;
            Outfit = outfit;
            FillEmptyGroupsFrom = fillEmptyGroupsFrom;
        }

        public MissionType MissionType { get; }

        public Outfit Outfit { get; }

        public Outfit? FillEmptyGroupsFrom { get; }
    }
}
