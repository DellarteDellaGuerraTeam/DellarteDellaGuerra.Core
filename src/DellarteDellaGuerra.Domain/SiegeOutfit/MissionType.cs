namespace DellarteDellaGuerra.Domain.SiegeOutfit
{
    /// <summary>
    /// The kinds of mission DADG chooses a hero outfit for.
    /// </summary>
    public enum MissionType
    {
        FieldBattle,
        Siege,

        /// <summary>
        /// The besieged side of a sally-out or relief-force attack, which fights mounted.
        /// </summary>
        SallyOutBesieged,

        /// <summary>
        /// The besiegers in a sally-out or relief-force attack, who fight on foot in their camp.
        /// </summary>
        SallyOutBesiegers,

        HideoutAttack,

        /// <summary>
        /// A stealth mission in a settlement, such as a prison break or a town event.
        /// </summary>
        SettlementStealth
    }
}
