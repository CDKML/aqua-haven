using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // A calm screen for watching the aquarium (#204). Left alone for a while, every control fades out and only the tank
    // is left; any tap brings them back, and that tap never drops food. They stay while the player is needed: a fish
    // about to starve, an empty tank, or the very first meal. The hint bar speaks up when it has something new to say,
    // then fades, and still announces visitors while the rest is hidden.
    public sealed partial class CoveHud
    {
        const float WatchAfter = 8, HintStay = 5, FadeOut = 1.5f, FadeIn = .2f;
        CanvasGroup hintGroup, waterGroup;
        // 0 with the controls in full, 1 with only the tank on screen.
        float quiet;
        float touchedAt, hintSince;
        string standingHint;

        // Only the tank is on screen, or nearly.
        public bool Watching => quiet >= .9f;
        public float HintAlpha => hintGroup.alpha;

        void BindQuiet()
        {
            controls = GetComponent<CanvasGroup>();
            if (!controls) controls = gameObject.AddComponent<CanvasGroup>();
            hintGroup = hint.transform.parent.gameObject.AddComponent<CanvasGroup>();
            hintGroup.ignoreParentGroups = true;
            hintGroup.blocksRaycasts = false;
            // The water keeps taking taps while the controls around it are hidden.
            waterGroup = transform.Find("Water").gameObject.AddComponent<CanvasGroup>();
            waterGroup.ignoreParentGroups = true;
            foreach (var button in GetComponentsInChildren<Button>(true)) button.onClick.AddListener(() => Touch());
            touchedAt = Time.unscaledTime;
        }

        // The player touched the screen. True when that only brought the controls back.
        public bool Touch()
        {
            bool woke = Watching;
            touchedAt = Time.unscaledTime;
            if (woke) hintSince = touchedAt;
            return woke;
        }

        bool PlayerNeeded => !state.firstMeal || game.Simulation.Guiding ||
            (LessonShowing && game.Simulation.Chomper.Phase != ChomperPhase.Idle) || state.fish.Count == 0 ||
            state.crab.held > 0 || StarveHint(out _);

        void DrawQuiet(string standing)
        {
            float now = Time.unscaledTime, dt = Time.unscaledDeltaTime;
            bool needed = PlayerNeeded;
            if (AtStart || game.Simulation.Paused || game.Shopping || needed) touchedAt = now;
            bool rest = now - touchedAt > WatchAfter;
            quiet = AtStart ? 0 : Mathf.MoveTowards(quiet, rest ? 1 : 0, dt / (rest ? FadeOut : FadeIn));
            controls.alpha = AtStart ? 0 : 1 - quiet;
            controls.blocksRaycasts = !AtStart && !Watching;
            waterGroup.blocksRaycasts = !AtStart;

            // A countdown is one hint, not a new one every second.
            string key = standing == growth ? "growth" : standing;
            if (key != standingHint)
            {
                standingHint = key;
                hintSince = now;
            }
            bool notified = now < noticeUntil;
            // The lesson panel sits in the same place and shows notices itself (#245).
            bool speaks = lesson == null && (notified || needed || (!rest && now - hintSince < HintStay));
            // The last words stay on the bar while it fades.
            if (speaks) hint.text = notified ? notice : standing;
            hintGroup.alpha = AtStart || lesson != null ? 0 : Mathf.MoveTowards(hintGroup.alpha, speaks ? 1 : 0, dt / (speaks ? FadeIn : 1));
        }
    }
}
