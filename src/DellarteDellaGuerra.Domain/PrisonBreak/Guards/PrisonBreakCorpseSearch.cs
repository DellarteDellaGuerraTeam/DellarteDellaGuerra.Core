using System;
using System.Collections.Generic;

namespace DellarteDellaGuerra.Domain.PrisonBreak.Guards
{
    /// <summary>A point on the ground, in scene metres.</summary>
    public readonly struct SearchSpot
    {
        public SearchSpot(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float X { get; }

        public float Y { get; }
    }

    /// <summary>
    /// Where a prison break guard searches once it has walked up to a body: four spots 4 m around it, a quarter turn
    /// apart, the first straight on past the body from where the guard came, so the guard circles the body.
    /// </summary>
    public sealed class PrisonBreakCorpseSearch
    {
        private const float SearchRadius = 4f;
        private const int SpotCount = 4;

        public IReadOnlyList<SearchSpot> SpotsAround(SearchSpot body, SearchSpot guard)
        {
            float awayX = body.X - guard.X;
            float awayY = body.Y - guard.Y;
            double firstAngle = awayX == 0f && awayY == 0f ? 0d : Math.Atan2(awayY, awayX);

            List<SearchSpot> spots = new List<SearchSpot>(SpotCount);
            for (int i = 0; i < SpotCount; i++)
            {
                double angle = firstAngle + i * 2d * Math.PI / SpotCount;
                spots.Add(new SearchSpot(body.X + SearchRadius * (float)Math.Cos(angle),
                    body.Y + SearchRadius * (float)Math.Sin(angle)));
            }

            return spots;
        }
    }
}
