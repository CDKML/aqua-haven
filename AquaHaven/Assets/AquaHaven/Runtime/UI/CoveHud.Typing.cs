using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // A phone's keyboard covers the lower half of a landscape screen. While a username is typed, its window moves up so
    // that the box and the buttons under it stay in sight (#351).
    public sealed partial class CoveHud
    {
        // The box's middle from the top edge, how fast the window moves, and how long it stays up after typing. The wait
        // lets a tap on a button land before the window moves away from under the finger.
        const float TypingTop = 70, TypingSpeed = 3000, TypingAfter = .2f;
        // Set by tests, which have no keyboard on screen.
        public static bool? ScreenKeyboard;
        float typingLeft;

        public void LiftForKeyboard(float dt)
        {
            Lift(joinPanel, joinName, dt);
            Lift(namePanel, newName, dt);
        }

        void Lift(GameObject panel, InputField field, float dt)
        {
            if (!Shows(panel)) return;
            var box = (RectTransform)field.transform;
            var plate = (RectTransform)box.parent;
            var finger = UnityEngine.InputSystem.Pointer.current;
            bool touching = finger != null && finger.press.isPressed;
            if (field.isFocused && (ScreenKeyboard ?? TouchScreenKeyboard.isSupported)) typingLeft = TypingAfter;
            else if (!touching) typingLeft -= dt;
            float up = typingLeft > 0 ? ((RectTransform)panel.transform).rect.height / 2 - TypingTop - box.anchoredPosition.y : 0;
            float y = game.Simulation.State.reducedMotion ? up : Mathf.MoveTowards(plate.anchoredPosition.y, up, TypingSpeed * dt);
            plate.anchoredPosition = new Vector2(0, y);
        }
    }
}
