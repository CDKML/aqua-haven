using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // Fish counter (#92): how many Goldies the tank holds, always on screen under the balance. A loss
    // flashes it red, shakes it and floats a "-1" up from it, so a death reads even while looking elsewhere.
    // Reduced motion keeps the flash and the "-1" without the shake. The Fish Lost sound plays with it (#7).
    public sealed partial class CoveHud
    {
        [Header("Fish counter (#92)")]
        [SerializeField] RectTransform fishCounter;
        // Seconds the flash and the "-1" last after a loss.
        const float LossFlash = 1.2f;
        static readonly Color LossRed = new Color(.78f, .22f, .26f, 1);
        Text fishCount, fishLoss;
        Image fishPlate;
        Color plateColor;
        Vector2 counterHome, lossHome;
        int countShown = -1, lostRecently;
        float lostAt = -10;

        public string FishCounterText => fishCount ? fishCount.text : "";
        // True while the counter signals a loss (test hook).
        public bool FishLossShowing => fishLoss && fishLoss.enabled;
        public string FishLossText => fishLoss ? fishLoss.text : "";

        void BindFish()
        {
            if (!fishCounter) return;
            fishCount = fishCounter.Find("Count").GetComponent<Text>();
            fishLoss = fishCounter.Find("Loss").GetComponent<Text>();
            fishPlate = fishCounter.GetComponent<Image>();
            plateColor = fishPlate.color;
            counterHome = fishCounter.anchoredPosition;
            lossHome = fishLoss.rectTransform.anchoredPosition;
            fishLoss.enabled = false;
            game.Simulation.Starved += OnFishLost;
            game.Simulation.Crushed += OnFishLost;
        }

        void OnDestroy()
        {
            if (!fishCounter || !game || game.Simulation == null) return;
            game.Simulation.Starved -= OnFishLost;
            game.Simulation.Crushed -= OnFishLost;
        }

        void OnFishLost(Goldie dead)
        {
            // Losses close together add up on one marker.
            lostRecently = Time.unscaledTime - lostAt < LossFlash ? lostRecently + 1 : 1;
            lostAt = Time.unscaledTime;
            Touch();
            fishLoss.text = $"-{lostRecently}";
        }

        void DrawFish()
        {
            if (!fishCounter) return;
            int count = state.fish.Count;
            if (count != countShown)
            {
                countShown = count;
                fishCount.text = count.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            float t = (Time.unscaledTime - lostAt) / LossFlash;
            bool showing = t < 1;
            fishLoss.enabled = showing;
            if (!showing)
            {
                if (fishPlate.color != plateColor)
                {
                    fishPlate.color = plateColor;
                    fishCounter.anchoredPosition = counterHome;
                }
                return;
            }
            // Red at once, easing back; the "-1" rises and fades; a short shake in the first third.
            fishPlate.color = Color.Lerp(LossRed, plateColor, t * t);
            float shake = state.reducedMotion || t > .35f ? 0 : Mathf.Sin(t * 60) * 9 * (1 - t / .35f);
            fishCounter.anchoredPosition = counterHome + Vector2.right * shake;
            fishLoss.rectTransform.anchoredPosition = lossHome + Vector2.up * (state.reducedMotion ? 0 : 34 * t);
            var c = fishLoss.color;
            c.a = t < .6f ? 1 : 1 - (t - .6f) / .4f;
            fishLoss.color = c;
        }
    }
}
