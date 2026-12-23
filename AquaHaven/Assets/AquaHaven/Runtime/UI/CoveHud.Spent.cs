using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // Coins spent, as easy to see as coins earned (#245): the price drops out of the balance in coral, and the balance itself
    // turns coral for a moment. Taking coins turns it gold.
    public sealed partial class CoveHud
    {
        const float SpentTime = 1.2f;
        static readonly Color SpentColor = new Color(1, .5f, .42f), EarnedColor = new Color(1, .84f, .35f);
        Text spent;
        Color walletColor;
        float spentAt = -10;
        int spentSum;
        // The same label in gold, rising, for coins that reached the purse (#292).
        bool gained;

        // What the last purchase shows, for tests.
        public string SpentText => spent && spent.enabled ? spent.text : null;

        void BuildSpent()
        {
            walletColor = wallet.color;
            spent = Instantiate(wallet, balance);
            spent.name = "Spent";
            spent.alignment = TextAnchor.MiddleLeft;
            spent.raycastTarget = false;
            var box = spent.rectTransform;
            box.anchorMin = box.anchorMax = new Vector2(1, .5f);
            box.pivot = new Vector2(0, .5f);
            box.sizeDelta = new Vector2(150, 60);
            spent.enabled = false;
        }

        void Spent(int amount)
        {
            // Purchases in quick succession add up.
            spentSum = !gained && Time.unscaledTime - spentAt < .5f ? spentSum + amount : amount;
            spentAt = Time.unscaledTime;
            spent.text = "-" + spentSum;
            gained = false;
        }

        void Gained(int amount)
        {
            spentAt = Time.unscaledTime;
            spent.text = "+" + amount;
            gained = true;
        }

        void DrawSpent()
        {
            float now = Time.unscaledTime, t = (now - spentAt) / SpentTime, earned = (now - rewardAt) / SpentTime;
            spent.enabled = t < 1;
            if (t < 1)
            {
                var color = gained ? EarnedColor : SpentColor;
                color.a = Mathf.Clamp01((1 - t) * 3);
                spent.color = color;
                spent.rectTransform.anchoredPosition = new Vector2(14, state.reducedMotion ? 0 : (gained ? 26 : -26) * t);
            }
            bool lost = !gained && spentAt >= rewardAt;
            wallet.color = Color.Lerp(lost ? SpentColor : EarnedColor, walletColor, Mathf.Clamp01(lost ? t : earned));
        }
    }
}
