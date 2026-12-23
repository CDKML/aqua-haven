using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // How far a goal has come, without words (#201): up to six small pictures that light up one by one, or a bar with a
    // short count for longer goals. A goal of a single step shows nothing.
    public sealed class GoalMeter : MonoBehaviour
    {
        public const int MostPips = 6;
        [SerializeField] Image[] pips;
        [SerializeField] RectTransform track, fill;
        [SerializeField] Text count;
        [SerializeField] float step = 30;
        [SerializeField] bool centered = true;
        static readonly Color Unlit = new Color(1, 1, 1, .22f);

        // "2/3", or empty for a single step.
        public string Summary { get; private set; } = "";
        public bool Showing => Summary.Length > 0;

        // Two things counted side by side, each with its own picture (#276).
        readonly Text[] pair = new Text[2];

        public void ShowPair(int have, int need, Sprite picture, int have2, int need2, Sprite picture2)
        {
            Hide();
            Half(0, have, need, picture, centered ? -82 : 0);
            Half(1, have2, need2, picture2, centered ? 24 : 106);
            Summary = $"{have}/{need} Â· {have2}/{need2}";
        }

        void Half(int i, int have, int need, Sprite picture, float left)
        {
            var image = pips[i];
            image.gameObject.SetActive(true);
            image.sprite = picture;
            image.color = Color.white;
            image.rectTransform.anchoredPosition = new Vector2(left + step * .5f, 0);
            if (!pair[i])
            {
                pair[i] = Instantiate(count, count.transform.parent);
                pair[i].name = "Count " + (i + 1);
                pair[i].alignment = TextAnchor.MiddleLeft;
                var box = pair[i].rectTransform;
                box.anchorMin = box.anchorMax = image.rectTransform.anchorMin;
                box.pivot = new Vector2(0, .5f);
            }
            pair[i].gameObject.SetActive(true);
            pair[i].text = $"{have}/{need}";
            pair[i].rectTransform.anchoredPosition = new Vector2(left + step + 6, 0);
        }

        public void Show(int have, int need, Sprite pip)
        {
            foreach (var text in pair) if (text) text.gameObject.SetActive(false);
            bool dots = need > 1 && need <= MostPips, bar = need > MostPips;
            for (int i = 0; i < pips.Length; i++)
            {
                bool used = dots && i < need;
                pips[i].gameObject.SetActive(used);
                if (!used) continue;
                pips[i].sprite = pip;
                pips[i].color = i < have ? Color.white : Unlit;
                float x = centered ? (i - (need - 1) * .5f) * step : (i + .5f) * step;
                pips[i].rectTransform.anchoredPosition = new Vector2(x, 0);
            }
            track.gameObject.SetActive(bar);
            count.gameObject.SetActive(bar);
            if (bar) fill.anchorMax = new Vector2(Mathf.Clamp01((float)have / need), 1);
            Summary = need > 1 ? $"{have}/{need}" : "";
            count.text = Summary;
        }

        public void Hide() => Show(0, 0, null);
    }
}
