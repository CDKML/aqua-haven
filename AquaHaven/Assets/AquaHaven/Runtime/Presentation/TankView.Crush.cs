using UnityEngine;

namespace AquaHaven
{
    // A Goldie lost to an enemy (#98), after Codex's GoldieLoss study: it is knocked away and breaks up into three small
    // clusters of bubbles, on the falling notes of its cue. All gone within a second. Runs on real time with the other
    // deaths, so it finishes behind the No fish left panel. Reduced motion has only the short fade.
    public sealed partial class TankView
    {
        const int LossBubbles = 12, PerCluster = 4;
        const float LossTime = 1;
        static readonly float[] Clusters = { .092f, .235f, .422f };
        SpriteRenderer[] lossBubbles;
        Vector3 lossFrom;
        float lossAge = LossTime, lossSize;

        // Bubbles of a loss on screen (test hook).
        public int LossBubblesShown { get; private set; }

        public void Crush(Goldie dead, Vector2 enemy, bool simple)
        {
            var view = fish[dead.id - 1];
            Remove(dead, simple);
            if (!view || !view.Dying) return;
            float length = (dead.stage == 0 ? .6f : dead.stage == 1 ? 1 : 1.4f) * ToWorldUnit();
            Vector2 away = view.transform.position - World(enemy);
            away = away.sqrMagnitude > .0001f ? away.normalized : Vector2.up;
            view.Crush(away * length, simple);
            if (simple) return;
            lossFrom = view.transform.position + (Vector3)(away * (length * .3f)) + Vector3.back * .5f;
            lossSize = length;
            lossAge = 0;
        }

        void DrawLossBubbles(float dt)
        {
            if (lossAge >= LossTime && LossBubblesShown == 0) return;
            if (lossBubbles == null)
            {
                lossBubbles = new SpriteRenderer[LossBubbles];
                var skin = BubbleSkin(48);
                for (int i = 0; i < LossBubbles; i++) lossBubbles[i] = TimingDot("Loss bubble", 6, skin);
            }
            lossAge += dt;
            LossBubblesShown = 0;
            for (int i = 0; i < LossBubbles; i++)
            {
                float born = Clusters[i / PerCluster] + .02f * (i % PerCluster), k = (lossAge - born) / (LossTime - born);
                bool show = k > 0 && k < 1;
                lossBubbles[i].enabled = show;
                if (!show) continue;
                // Spread by the golden angle: even, and the same every time.
                float angle = i * 2.4f, reach = lossSize * (.3f + .55f * Mathf.Sqrt(k)) * (.6f + .1f * (i % 5));
                var at = new Vector3(Mathf.Cos(angle) * reach, Mathf.Sin(angle) * reach * .6f + lossSize * 1.1f * k);
                lossBubbles[i].transform.position = lossFrom + at;
                lossBubbles[i].transform.localScale = Vector3.one * (lossSize * (.24f + .08f * (i % 3)) * (.7f + .5f * k));
                lossBubbles[i].color = new Color(.92f, 1, 1, .95f * (1 - k * k));
                LossBubblesShown++;
            }
        }
    }
}
