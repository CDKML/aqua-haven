using UnityEngine;

namespace AquaHaven
{
    // Camera shake when a tap lands on an enemy (#217). Only the picture moves: the camera is home again before the tank
    // is laid out and drawn, so taps and the controls never shift. It leans in a little while it shakes, so the edge of
    // the painting never shows. Reduced motion turns it off.
    public sealed partial class TankView
    {
        const float ShakeTime = .28f;
        public const float SmallShake = .09f, BigShake = .2f;
        float shakeLeft, shakeSize, lensSize;
        Vector3 lensHome;
        bool lensKnown;
        // Away from home this frame, still shaking, and the furthest it has been, in world units (test hooks).
        public float ShakeOffset { get; private set; }
        public bool Shaking => shakeLeft > 0;
        public float LargestShake { get; private set; }

        public void Shake(float size, bool reducedMotion)
        {
            if (reducedMotion) return;
            // A light hit never cuts a heavy one short.
            if (shakeLeft > 0 && size < shakeSize * shakeLeft / ShakeTime) return;
            shakeSize = size;
            shakeLeft = ShakeTime;
        }

        void SteadyLens()
        {
            if (!lensKnown)
            {
                lensKnown = true;
                lensHome = lens.transform.localPosition;
                lensSize = lens.orthographicSize;
            }
            if (ShakeOffset == 0) return;
            ShakeOffset = 0;
            lens.transform.localPosition = lensHome;
            lens.orthographicSize = lensSize;
        }

        void LateUpdate()
        {
            if (shakeLeft <= 0 || !lensKnown) return;
            shakeLeft -= Time.unscaledDeltaTime;
            if (shakeLeft <= 0) return;
            float left = shakeLeft / ShakeTime, size = shakeSize * left * left, t = Time.unscaledTime;
            var offset = new Vector3(Mathf.Sin(t * 71), Mathf.Sin(t * 89 + 1)) * (size * .7f);
            lens.transform.localPosition = lensHome + offset;
            lens.orthographicSize = lensSize - size;
            ShakeOffset = Mathf.Max(offset.magnitude, 1e-5f);
            LargestShake = Mathf.Max(LargestShake, ShakeOffset);
        }
    }
}
