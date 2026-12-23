using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // A goal's coins (#292): a heap in its window, and on the tap each coin flies to the purse, which counts up as they
    // land. The coins are the player's from the tap on; only the number shown waits for them. With Reduced motion the heap
    // stays still and the amount appears beside the purse at once.
    public sealed partial class CoveHud
    {
        const int HeapMost = 15, HeapFew = 6, HeapRow = 5, CoinsEach = 3;
        const float CoinFlight = .6f, CoinGap = .06f, HeapDrop = .28f, HeapGap = .045f;

        struct FlyingCoin
        {
            public Image picture;
            public Vector2 from, bend;
            public float start, size;
            public int worth;
        }

        readonly List<Image> heap = new List<Image>();
        readonly List<Vector2> heapPlaces = new List<Vector2>();
        readonly List<FlyingCoin> flying = new List<FlyingCoin>();
        readonly Stack<Image> restingCoins = new Stack<Image>();
        int heapSize, incoming, incomingSum;
        float heapFall;
        float heapAt;

        // Test hooks.
        public int CoinsFlying => flying.Count;
        public int HeapCoins => heapSize;
        public string WalletText => wallet.text;

        // More coins for a bigger reward, up to fifteen. Beside a new creature they lie in one short row.
        void BuildHeap(int reward, bool row, Vector2 middle)
        {
            heapSize = reward <= 0 ? 0 : Mathf.Clamp(Mathf.RoundToInt(reward / (float)CoinsEach), 3, row ? HeapFew : HeapMost);
            heapPlaces.Clear();
            float size = row ? 46 : 74, step = size * .68f;
            int left = heapSize, wide = row ? heapSize : HeapRow;
            // The bottom row holds the most, so a small heap still looks like one.
            if (!row) while (wide > 2 && Triangle(wide - 1) >= heapSize) wide--;
            for (int level = 0; left > 0; level++, wide = Mathf.Max(1, wide - 1))
            {
                int here = Mathf.Min(wide, left);
                for (int i = 0; i < here; i++)
                    heapPlaces.Add(middle + new Vector2((i - (here - 1) * .5f) * step, level * size * .42f));
                left -= here;
            }
            while (heap.Count < heapSize) heap.Add(Picture("Heap coin", doneCoin.transform.parent, doneCoin.sprite, 0, 0, 0, 0));
            for (int i = 0; i < heap.Count; i++)
            {
                heap[i].gameObject.SetActive(i < heapSize);
                if (i >= heapSize) continue;
                heap[i].rectTransform.sizeDelta = Vector2.one * size;
                heap[i].rectTransform.anchoredPosition = heapPlaces[i];
            }
            // A short row falls less, so it never crosses the names above it.
            heapFall = row ? 18 : 90;
            heapAt = Time.unscaledTime;
            DrawHeap();
        }

        static int Triangle(int n) => n * (n + 1) / 2;

        // The coins drop into place one after another.
        void DrawHeap()
        {
            if (!MissionShowing) return;
            for (int i = 0; i < heapSize; i++)
            {
                float t = state.reducedMotion ? 1 : Mathf.Clamp01((Time.unscaledTime - heapAt - i * HeapGap) / HeapDrop);
                heap[i].rectTransform.anchoredPosition = heapPlaces[i] + Vector2.up * (heapFall * (1 - t) * (1 - t));
                heap[i].color = new Color(1, 1, 1, Mathf.Clamp01(t * 3));
            }
        }

        // Sends the heap to the purse, or coins from the goal pill when there was no window.
        public void FlyCoins(int amount, bool fromHeap)
        {
            if (amount <= 0) return;
            if (state.reducedMotion)
            {
                game.Sound.CoinLands();
                rewardAt = Time.unscaledTime;
                Gained(amount);
                return;
            }
            int count = fromHeap && heapSize > 0 ? heapSize : Mathf.Clamp(amount / CoinsEach, 3, HeapFew);
            count = Mathf.Min(count, amount);
            for (int i = 0; i < count; i++)
            {
                // The top of the heap leaves first.
                var source = fromHeap && heapSize > 0 ? heap[heapSize - 1 - i].rectTransform : pillCoin.rectTransform;
                var picture = restingCoins.Count > 0 ? restingCoins.Pop() : Picture("Flying coin", safe, doneCoin.sprite, 0, 0, 0, 0);
                picture.gameObject.SetActive(true);
                picture.transform.SetAsLastSibling();
                Vector2 from = safe.InverseTransformPoint(source.position);
                float side = (i % 2 == 0 ? 1 : -1) * (60 + 25 * (i % 4));
                flying.Add(new FlyingCoin
                {
                    picture = picture, from = from, bend = from + new Vector2(side, 170 + 30 * (i % 3)),
                    start = Time.unscaledTime + i * CoinGap, size = Mathf.Max(40, source.rect.width),
                    worth = amount * (i + 1) / count - amount * i / count
                });
            }
            incoming += amount;
            incomingSum += amount;
            DrawFlyingCoins();
        }

        void DrawFlyingCoins()
        {
            Vector2 purse = safe.InverseTransformPoint(coin.position);
            float purseSize = ((RectTransform)coin).rect.width;
            for (int i = flying.Count - 1; i >= 0; i--)
            {
                var c = flying[i];
                float t = Mathf.Clamp01((Time.unscaledTime - c.start) / CoinFlight), e = t * t * (3 - 2 * t);
                var box = c.picture.rectTransform;
                box.sizeDelta = Vector2.one * Mathf.Lerp(c.size, purseSize, e);
                box.localPosition = (1 - e) * (1 - e) * c.from + 2 * (1 - e) * e * c.bend + e * e * purse;
                // It turns over once on the way.
                box.localScale = new Vector3(Mathf.Max(.15f, Mathf.Abs(Mathf.Cos(e * Mathf.PI * 2))), 1, 1);
                if (t < 1) continue;
                c.picture.gameObject.SetActive(false);
                restingCoins.Push(c.picture);
                flying.RemoveAt(i);
                incoming -= c.worth;
                rewardAt = Time.unscaledTime;
                game.Sound.CoinLands();
                if (flying.Count > 0) continue;
                Gained(incomingSum);
                incoming = incomingSum = 0;
            }
        }

        // What the purse shows: coins still in the air are not in it yet.
        int WalletShown => Mathf.Max(0, state.balance - incoming);
    }
}
