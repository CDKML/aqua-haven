using UnityEngine;

namespace AquaHaven
{
    // Chomper's placeholder view (#45): warning ripple, swim, lunge, hit flash, cooldown dim and retreat.
    // Reads the simulation's encounter state every frame; the simulation stays authoritative.
    public sealed partial class TankView
    {
        // Body width in tank units; it stays inside the 1.2-unit hit radius so the hitbox is always larger.
        const float ChomperWidth = 2.1f;
        [SerializeField] SpriteRenderer chomper, ripple;
        float hitFlash, lunge, chomperFacing = 1, chomperTilt;
        Vector2 chomperLast;
        Color rippleBase;
        bool rippleCached;

        // World units per tank unit across the screen.
        public float ToWorldUnit() => (World(Vector2.right) - World(Vector2.zero)).x;
        public void ChomperHit() => hitFlash = 1;
        public void ChomperLunge() => lunge = 1;

        public void DrawChomper(AquariumSimulation sim, float dt)
        {
            if (!chomper || !ripple) return;
            var c = sim.Chomper;
            bool calm = sim.State.reducedMotion;
            ripple.enabled = c.Phase == ChomperPhase.Warning;
            chomper.enabled = c.Phase == ChomperPhase.Active || c.Phase == ChomperPhase.Retreating ||
                              c.Phase == ChomperPhase.Warning;
            hitFlash = Mathf.Max(0, hitFlash - dt * 4);
            lunge = Mathf.Max(0, lunge - dt * 3);
            if (!chomper.enabled) return;

            float unit = ToWorldUnit();
            float scale = ChomperWidth * unit / chomper.sprite.bounds.size.x;
            if (c.Phase == ChomperPhase.Warning)
            {
                // A dark shape waits at the edge he will enter from, with rings pulsing beside it.
                float t = Mathf.Clamp01(c.timer / Mathf.Max(.01f, rules.ChomperWarning));
                var edge = new Vector2(c.side * 7.4f, c.pos.y);
                chomper.transform.position = World(new Vector2(c.side * Mathf.Lerp(9.6f, 8.6f, t), c.pos.y)) + Vector3.back * .5f;
                chomper.transform.localScale = new Vector3(-c.side * scale, scale, 1);
                chomper.transform.localRotation = Quaternion.identity;
                chomper.color = new Color(.12f, .08f, .14f, .35f + .35f * t);
                if (!rippleCached)
                {
                    rippleBase = ripple.color;
                    rippleCached = true;
                }
                float beat = calm ? .5f : Mathf.Repeat(c.timer * 1.4f, 1);
                ripple.transform.position = World(edge);
                float size = unit * 2.2f / ripple.sprite.bounds.size.x * (calm ? 1 : .7f + .5f * beat);
                ripple.transform.localScale = new Vector3(size, size, 1);
                var tint = rippleBase;
                tint.a = rippleBase.a * (calm ? .8f : 1 - beat * .8f) * Mathf.Clamp01(t * 4);
                ripple.color = tint;
                chomperLast = c.pos;
                chomperFacing = -c.side;
                return;
            }

            // Face the way he swims; keep the last facing while nearly still.
            float dx = c.pos.x - chomperLast.x;
            if (Mathf.Abs(dx) > .0005f) chomperFacing = Mathf.Sign(dx);
            chomperLast = c.pos;
            float swim = calm ? 0 : Mathf.Sin(clock * 5);
            float stretch = calm ? 0 : .22f * Mathf.Sin(lunge * Mathf.PI);
            float recoil = calm ? 0 : .12f * hitFlash;
            chomper.transform.position = World(c.pos) + Vector3.back * .5f;
            chomper.transform.localScale = new Vector3(chomperFacing * scale * (1 + stretch - recoil),
                scale * (1 - stretch * .5f + recoil + .03f * swim), 1);
            chomperTilt = Mathf.MoveTowards(chomperTilt, calm ? 0 : 6 * swim, 40 * dt);
            chomper.transform.localRotation = Quaternion.Euler(0, 0, chomperTilt);
            // Restrained hit flash toward cream; while the tap cooldown runs he stays slightly dimmed,
            // so a tap that cannot land yet reads differently. Reduced motion keeps the dim, without the flash.
            var color = Color.Lerp(Color.white, new Color(1, .93f, .8f), calm ? 0 : hitFlash * .6f);
            color = Color.Lerp(color, new Color(.62f, .58f, .66f), .45f * sim.ChomperCooldown);
            color.a = 1;
            chomper.color = color;
        }
    }
}
