using UnityEngine;

namespace AquaHaven
{
    public static class AuraSystem
    {
        public readonly struct Source
        {
            public readonly Vector2 center;
            public readonly float radius, bonus;
            public Source(Vector2 center, float radius, float bonus)
            {
                this.center = center;
                this.radius = radius;
                this.bonus = bonus;
            }
        }

        public static float Strongest(Vector2 position, Source[] sources)
        {
            float best = 0;
            foreach (var source in sources)
                if ((source.center - position).sqrMagnitude <= source.radius * source.radius)
                    best = Mathf.Max(best, source.bonus);
            return best;
        }
    }
}
