using UnityEngine;

namespace AquaHaven
{
    // Eelshade's view (#179): it swims in, coils around Lumi while her ring goes dim, and leaves startled when tapped off.
    // Reads the simulation every frame; the poses alone tell the story with sound off or Reduced motion on.
    public sealed partial class TankView
    {
        [SerializeField] Sprite eelSwim, eelCoil, eelStartled;
        // Lumi's ring keeps this share of its strength while she is caught: still there, clearly not working.
        const float CaughtRing = .3f;
        SpriteRenderer eel;
        float eelHit, eelFacing = -1;
        Vector2 eelLast;

        public void EelHit() => eelHit = 1;
        // The pose on screen, or null while the eel is away (test hook).
        public string EelPose => eel && eel.enabled ? eel.sprite.name : null;

        public void DrawEel(AquariumSimulation sim, float dt)
        {
            var e = sim.Eel;
            bool show = e.Phase != EelPhase.Idle && lumi && eelSwim && eelCoil && eelStartled;
            if (!eel)
            {
                if (!show) return;
                var node = new GameObject("Eelshade");
                node.transform.SetParent(transform, false);
                eel = node.AddComponent<SpriteRenderer>();
                eel.sortingLayerID = lumi.sortingLayerID;
                eel.sortingOrder = lumi.sortingOrder + 1;
            }
            eel.enabled = show;
            eelHit = Mathf.Max(0, eelHit - dt * 4);
            if (!show) return;
            bool calm = sim.State.reducedMotion, coiled = e.Phase == EelPhase.Coiled;
            eel.sprite = coiled ? eelCoil : e.DrivenOff ? eelStartled : eelSwim;
            float dx = e.pos.x - eelLast.x;
            if (Mathf.Abs(dx) > .0005f) eelFacing = Mathf.Sign(dx);
            eelLast = e.pos;
            // The art faces left. The coil never mirrors, so its opening stays over Lumi's face.
            eel.flipX = !coiled && eelFacing > 0;
            // Tapped once, the coil sits looser.
            float loose = coiled && e.health < rules.EelHealth ? 1.14f : 1;
            float squeeze = calm ? 0 : coiled ? .03f * Mathf.Sin(clock * 6) : 0;
            float jolt = calm ? 0 : .12f * eelHit;
            eel.transform.position = World(e.pos) + Vector3.back * .3f;
            eel.transform.localScale = new Vector3(loose + squeeze + jolt, loose + squeeze - jolt, 1);
            float sway = calm || coiled ? 0 : 7 * Mathf.Sin(clock * 7);
            eel.transform.localRotation = Quaternion.Euler(0, 0, sway);
            eel.color = Color.Lerp(Color.white, new Color(1, .85f, .7f), calm ? 0 : eelHit);
        }
    }
}
