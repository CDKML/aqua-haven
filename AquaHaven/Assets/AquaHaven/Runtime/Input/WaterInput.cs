using UnityEngine;
using UnityEngine.EventSystems;

namespace AquaHaven
{
    // Behind the HUD in the canvas. A press on a button can never start a water gesture.
    public sealed class WaterInput : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] CoveGame game;
        int? pointer;
        Vector2 start, previous;
        bool consumed, waking;

        public void OnPointerDown(PointerEventData e)
        {
            if (pointer.HasValue || e.button != PointerEventData.InputButton.Left || game.Simulation.Paused ||
                game.Shopping) return;
            pointer = e.pointerId;
            start = previous = e.position;
            // A tap that only brings the controls back never feeds, but still hits a visitor or takes a coin (#204).
            waking = game.Touch();
            // Touch priority (GAME_DESIGN): UI, handled by the HUD above, then Chomper, then coins, then the keepsake, then empty water.
            // A press on Chomper is used up: no coin, and no food on release. Drags only ever collect (#44).
            consumed = game.Strike(previous) || game.Collect(previous, previous) || game.TapKeepsake(previous);
        }

        public void OnDrag(PointerEventData e)
        {
            if (pointer != e.pointerId) return;
            game.Touch();
            consumed |= game.Collect(previous, e.position);
            previous = e.position;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (pointer != e.pointerId) return;
            OnDrag(e);
            pointer = null;
            if (!consumed && !waking && !e.dragging && (e.position - start).magnitude < Screen.height * .025f)
                game.Drop(e.position);
        }

        public void Cancel() => pointer = null;
        void OnDisable() => Cancel();
    }
}
