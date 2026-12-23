using UnityEngine;

namespace AquaHaven
{
    // Momo's view (#280): she paddles about, hurries with a pellet in her paws, spreads her gills as she lets go and
    // tucks herself away while Chomper hunts. Reads the simulation; decides nothing.
    public sealed partial class TankView
    {
        enum MomoPose { Swim, Stroke, Carry, Drop, Tuck }
        [Tooltip("Momo: swimming, the other stroke, carrying, letting go, tucked")]
        [SerializeField] Sprite[] momoPoses;
        const float MomoWidth = 1.85f, MomoDropTime = .6f;
        const int MomoOrder = 8;
        SpriteRenderer momoView;
        Vector2 momoLast;
        float momoFacing = 1, momoDrop;

        public Sprite MomoPortrait => momoPoses[0];
        // The pose on show, or null (test hook).
        public string MomoLook => momoView && momoView.enabled ? momoView.sprite.name : null;

        public void MomoServed(Goldie fish)
        {
            momoDrop = MomoDropTime;
            if (momoView) momoFacing = Mathf.Sign(fish.pos.x - momoLast.x);
        }

        public void DrawMomo(AquariumSimulation sim, float dt)
        {
            bool shows = sim.State.momo;
            if (!momoView)
            {
                if (!shows) return;
                momoView = Layer("Momo", MomoOrder);
                momoLast = sim.State.momoPos;
            }
            momoView.enabled = shows;
            if (!shows) return;
            momoDrop = Mathf.Max(0, momoDrop - dt);
            bool calm = sim.State.reducedMotion;
            var at = sim.State.momoPos;
            float dx = at.x - momoLast.x;
            momoLast = at;
            if (momoDrop <= 0 && Mathf.Abs(dx) > .0005f) momoFacing = Mathf.Sign(dx);
            var pose = momoDrop > 0 ? MomoPose.Drop : sim.MomoHiding ? MomoPose.Tuck : sim.MomoCarrying ? MomoPose.Carry
                : calm || Mathf.Repeat(clock * 1.6f, 1) < .5f ? MomoPose.Swim : MomoPose.Stroke;
            momoView.sprite = momoPoses[(int)pose];
            // Clumsy: she wobbles, more when she hurries, and shivers in her corner.
            float wobble = calm ? 0 : pose == MomoPose.Tuck ? 2 * Mathf.Sin(clock * 30) : (pose == MomoPose.Carry ? 8 : 4) * Mathf.Sin(clock * 5);
            float happy = calm ? 0 : .12f * Mathf.Sin(momoDrop / MomoDropTime * Mathf.PI);
            float scale = MomoWidth * ToWorldUnit() / momoView.sprite.bounds.size.x;
            momoView.transform.position = World(at + Vector2.up * (calm ? 0 : .05f * Mathf.Sin(clock * 2.7f))) + Vector3.back * .4f;
            momoView.transform.localScale = new Vector3(momoFacing * scale * (1 + happy), scale * (1 - happy * .5f), 1);
            momoView.transform.localRotation = Quaternion.Euler(0, 0, momoFacing * wobble);
        }
    }
}
