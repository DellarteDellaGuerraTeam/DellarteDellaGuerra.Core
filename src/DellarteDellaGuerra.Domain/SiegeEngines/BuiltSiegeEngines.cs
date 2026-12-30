namespace DellarteDellaGuerra.Domain.SiegeEngines
{
    // The attacker engines a siege camp has finished. DADG attackers can build only rams, trebuchets and cannons.
    public readonly struct BuiltSiegeEngines
    {
        public BuiltSiegeEngines(bool hasRam, bool hasImprovedRam, int trebuchets, int cannons)
        {
            HasRam = hasRam;
            HasImprovedRam = hasImprovedRam;
            Trebuchets = trebuchets;
            Cannons = cannons;
        }

        public bool HasRam { get; }

        public bool HasImprovedRam { get; }

        public int Trebuchets { get; }

        public int Cannons { get; }
    }
}
