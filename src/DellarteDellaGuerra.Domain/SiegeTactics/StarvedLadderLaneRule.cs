namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// Vanilla evens out the lane formations only while each is still bringing up its siege machines
    /// or waiting for its ladders, and only while none of its men is inside the walls. A formation
    /// already storming its ladders is never topped up: at Stokesay the right lane's formation kept
    /// 3 men for the whole assault while 576 crowded the left lane's two ladders, and the right
    /// lane's ladders saw no climb.
    ///
    /// This rule tells how many men the crowded ladder lane hands to the starved one: half the
    /// difference, so the two end up even, once the starved formation is down to a quarter of the
    /// crowded one and the gap is worth a walk across the field.
    /// </summary>
    public sealed class StarvedLadderLaneRule
    {
        private const int StarvedShare = 4;
        private const int WorthwhileGap = 40;

        public int MenToHandOver(int starvedCount, int crowdedCount)
        {
            var gap = crowdedCount - starvedCount;
            var isStarved = starvedCount * StarvedShare <= crowdedCount && gap >= WorthwhileGap;

            return isStarved ? gap / 2 : 0;
        }
    }
}
