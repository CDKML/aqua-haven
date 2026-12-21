using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // One goal on the board (#201): its picture, a few words, how far it is and what it brings. CoveHud fills it.
    public sealed class GoalCard : MonoBehaviour
    {
        [SerializeField] Image face, picture, badge, gift, need;
        [SerializeField] CanvasGroup body;
        [SerializeField] Text label, reward, needLabel;
        [SerializeField] GameObject coin, tick;
        [SerializeField] GoalMeter meter;
        static readonly Color Open = new Color(.13f, .36f, .43f), Done = new Color(.16f, .48f, .43f),
            Later = new Color(.09f, .25f, .32f);

        public string Label => label.text;
        public string Needs => need.gameObject.activeSelf ? needLabel.text : "";
        public bool Ticked => tick.activeSelf;
        public GoalMeter Meter => meter;

        public void Name(string words, Sprite main, Sprite extra)
        {
            label.text = words;
            picture.sprite = main;
            badge.gameObject.SetActive(extra);
            if (extra) badge.sprite = extra;
        }

        // missing is the helper it still waits for, or null.
        public void Progress(bool done, Sprite missing, string needs, int have, int steps, Sprite pip)
        {
            tick.SetActive(done);
            bool waits = !done && missing;
            face.color = done ? Done : waits ? Later : Open;
            body.alpha = waits ? .5f : 1;
            need.gameObject.SetActive(waits);
            needLabel.gameObject.SetActive(waits);
            if (waits)
            {
                need.sprite = missing;
                needLabel.text = needs;
            }
            if (done || waits) meter.Hide();
            else meter.Show(have, steps, pip);
        }

        // Coins, a helper for the shop, or both side by side.
        public void Reward(int coins, Sprite helper)
        {
            coin.SetActive(coins > 0);
            reward.gameObject.SetActive(coins > 0);
            reward.text = "+" + coins;
            gift.gameObject.SetActive(helper);
            if (helper) gift.sprite = helper;
            float shift = coins > 0 && helper ? -24 : 0;
            Place((RectTransform)coin.transform, shift - 28);
            Place(reward.rectTransform, shift + 20);
            Place(gift.rectTransform, coins > 0 ? 52 : 0);
        }

        static void Place(RectTransform r, float x) => r.anchoredPosition = new Vector2(x, r.anchoredPosition.y);
    }
}
