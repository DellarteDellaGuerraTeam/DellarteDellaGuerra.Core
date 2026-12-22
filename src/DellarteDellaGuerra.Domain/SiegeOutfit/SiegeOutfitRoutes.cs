using System.Collections.Generic;

namespace DellarteDellaGuerra.Domain.SiegeOutfit
{
    /// <summary>
    /// Which outfit player clan heroes wear where DADG overrides the game's choice.
    /// - The stealth set is DADG's siege outfit. Heroes wear it wherever they fight on foot around walls or camps:
    ///   siege assaults and defences, the besiegers' side of a sally-out, and hideout attacks. Its empty weapon or
    ///   armour group comes from the battle set, so players only buy what differs.
    /// - Stealth missions in settlements use the civilian set, which fits a disguise better than siege gear.
    /// - Field battles and the mounted, sallying side of a sally-out keep the game's battle set.
    /// </summary>
    public sealed class SiegeOutfitRoutes
    {
        public IReadOnlyList<HeroOutfitRoute> List() => new[]
        {
            SiegeOutfitFor(MissionType.Siege),
            SiegeOutfitFor(MissionType.SallyOutBesiegers),
            SiegeOutfitFor(MissionType.HideoutAttack),
            new HeroOutfitRoute(MissionType.SettlementStealth, Outfit.Civilian)
        };

        private static HeroOutfitRoute SiegeOutfitFor(MissionType missionType) =>
            new HeroOutfitRoute(missionType, Outfit.Stealth, Outfit.Battle);
    }
}
