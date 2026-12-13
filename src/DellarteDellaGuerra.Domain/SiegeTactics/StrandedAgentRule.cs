namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// A soldier can end up just off the navmesh, pushed into a corner its faces stop short of.
    /// The game then places him on whatever face lies above or below him, often a wall walk or a
    /// tower top far overhead. Nobody can path to where he really stands, and he cannot walk out.
    /// Framlingham, runs 15 and 17: the last, fleeing defender stood in the corner between the right
    /// wall and its tower, by ladder R313, 0.8 m past the navmesh edge and placed on the tower top
    /// 13 m above him. Ten attackers beside him never struck him, and the battle could not end.
    ///
    /// This rule tells when such a soldier should be put back on the navmesh beside him: when his
    /// face is far above or below him and he has stood still for a while. A man on a ladder or
    /// falling is between faces only briefly.
    /// </summary>
    public sealed class StrandedAgentRule
    {
        private const float StrandedHeightMetres = 3f;
        private const float StrandedSeconds = 10f;

        public bool ShouldPutBackOnNavmesh(float metresToHisFace, float secondsStill)
        {
            return metresToHisFace > StrandedHeightMetres && secondsStill >= StrandedSeconds;
        }
    }
}
