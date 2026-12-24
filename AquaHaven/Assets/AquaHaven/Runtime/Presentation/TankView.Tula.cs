using UnityEngine;

namespace AquaHaven
{
    // Tula the turtle (#326): she paddles slowly with one near flipper, leans into her way and turns around instead of
    // flipping. Digging, she tips down and paddles fast. Reads the simulation; decides nothing.
    public sealed partial class TankView
    {
        [Tooltip("Tula's body, and the near flipper that turns about its pivot")]
        [SerializeField] Sprite tula, tulaFlipper;
        const float TulaWidth = 2.35f;
        // Behind Momo, so the helper that carries food stays in front.
        const int TulaOrder = 6;
        // Where the flipper joins the body, from the middle of the picture, in picture widths.
        static readonly Vector2 TulaShoulder = new Vector2(.047f, -.088f);
        SpriteRenderer tulaView, tulaPaddle;
        float tulaFacing = 1, tulaTurn = 1, tulaTilt, tulaPhase;

        public Sprite TulaPortrait => tula;
        public bool TulaShowing => tulaView && tulaView.enabled;

        public void DrawTula(AquariumSimulation sim, float dt)
        {
            bool shows = sim.TulaHere;
            if (!tulaView)
            {
                if (!shows) return;
                tulaView = Layer("Tula", TulaOrder);
                tulaPaddle = Layer("Tula's flipper", TulaOrder + 1);
                tulaView.sprite = tula;
                tulaPaddle.sprite = tulaFlipper;
                tulaPaddle.transform.SetParent(tulaView.transform, false);
                tulaPaddle.transform.localPosition = TulaShoulder * tula.bounds.size.x;
            }
            tulaView.enabled = tulaPaddle.enabled = shows;
            if (!shows) return;
            bool calm = sim.State.reducedMotion, digs = sim.TulaDigging;
            var way = sim.TulaVelocity;
            if (Mathf.Abs(way.x) > .15f) tulaFacing = Mathf.Sign(way.x);
            tulaTurn = calm ? tulaFacing : Mathf.MoveTowards(tulaTurn, tulaFacing, 3 * dt);
            float pace = Mathf.Clamp01(way.magnitude);
            tulaPhase = Mathf.Repeat(tulaPhase + (digs ? 15 : Mathf.Lerp(1.6f, 3.6f, pace)) * dt, 2 * Mathf.PI);
            float stroke = calm ? 0 : Mathf.Sin(tulaPhase);
            float lean = calm ? 0 : digs ? -20 + 3 * stroke : Mathf.Clamp(way.y * 16, -18, 18) + 2 * stroke;
            tulaTilt = calm ? 0 : Mathf.MoveTowards(tulaTilt, lean, 60 * dt);
            float scale = TulaWidth * ToWorldUnit() / tula.bounds.size.x;
            // Seen from the front halfway through a turn, never paper thin.
            float width = Mathf.Max(.25f, Mathf.Abs(tulaTurn)) * (tulaTurn < 0 ? -1 : 1);
            var bob = calm || digs ? Vector2.zero : new Vector2(0, .06f * Mathf.Sin(tulaPhase - 1));
            tulaView.transform.position = World(sim.TulaPos + bob) + Vector3.back * .3f;
            tulaView.transform.localScale = new Vector3(width * scale, scale, 1);
            tulaView.transform.localRotation = Quaternion.Euler(0, 0, tulaFacing * tulaTilt);
            tulaPaddle.transform.localRotation = Quaternion.Euler(0, 0, digs ? 30 * stroke : -14 + 26 * stroke);
        }
    }
}
