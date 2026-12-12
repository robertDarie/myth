using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Review-save journey measured from overnight-world.json with server route().
    /// Same-province marches are a straight line (navigation.mjs). This type only describes that line.
    /// </summary>
    public static class WorldV2Journey
    {
        public const string PlayerName = "TimberRoadPlay";
        public const float HomeX = 130.360468f;
        public const float HomeZ = 116.383166f;
        /// <summary>Fully explored wood, 8.75 units from home. Too short for the citadel plate plus a one-second deck.</summary>
        public const string NearWoodId = "frontier-144-112-wood";
        public const float NearWoodX = 139f;
        public const float NearWoodZ = 115f;
        /// <summary>Same province, straight route, room for a deck. Unexplored past the midpoint until a scout reveals it.</summary>
        public const string WoodId = "frontier-112-112-wood";
        public const float WoodX = 107f;
        public const float WoodZ = 115f;
        public const float DeckAlong = 0.48f;
        public const float HalfLength = 2.7f;
        public const float HalfWidth = 1.15f;

        public struct Span
        {
            public Vector2 home, wood, dir, perp, center;
            public float length;
            public bool MatchesReviewSave;
        }

        public static Span Resolve(float homeX, float homeZ)
        {
            var span = new Span();
            span.home = new Vector2(homeX, homeZ);
            span.wood = new Vector2(WoodX, WoodZ);
            Vector2 delta = span.wood - span.home;
            span.length = delta.magnitude;
            span.dir = span.length > 0.01f ? delta / span.length : Vector2.right;
            span.perp = new Vector2(-span.dir.y, span.dir.x);
            span.center = span.home + span.dir * (span.length * DeckAlong);
            span.MatchesReviewSave = Vector2.Distance(span.home, new Vector2(HomeX, HomeZ)) < 0.05f;
            return span;
        }

        public static bool Inside(Vector2 point, Span span, float endInset, float sideInset)
        {
            Vector2 delta = point - span.center;
            float along = Vector2.Dot(delta, span.dir);
            float across = Vector2.Dot(delta, span.perp);
            return Mathf.Abs(along) <= HalfLength - endInset && Mathf.Abs(across) <= HalfWidth - sideInset;
        }

        public static float Along(Vector2 point, Span span) => Vector2.Dot(point - span.center, span.dir);
        public static float Across(Vector2 point, Span span) => Vector2.Dot(point - span.center, span.perp);

        public static Vector2 Corner(Span span, float alongSign, float acrossSign)
        {
            return span.center + span.dir * (alongSign * HalfLength) + span.perp * (acrossSign * HalfWidth);
        }
    }
}
