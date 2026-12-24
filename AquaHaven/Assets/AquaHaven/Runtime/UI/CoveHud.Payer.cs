using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // Who pays for research (#353): one button per saved aquarium with its picture, name and coins. The gold one pays, and a
    // tap chooses another.
    public sealed partial class CoveHud
    {
        const float PayerY = 242, PayerStep = 236;
        static readonly GameMode[] PayerOrder = { GameMode.Adventure, GameMode.Forest, GameMode.Kingdom, GameMode.Cove };
        readonly Button[] payers = new Button[PayerOrder.Length];
        readonly Text[] payerCoins = new Text[PayerOrder.Length];
        Color payerPlain;

        public int PayersShown => System.Array.FindAll(payers, p => p.gameObject.activeSelf).Length;
        public void PressPayer(GameMode mode) => payers[System.Array.IndexOf(PayerOrder, mode)].onClick.Invoke();

        void BuildPayers(Transform plate)
        {
            for (int i = 0; i < payers.Length; i++)
            {
                var mode = PayerOrder[i];
                ShareButton(plate, "Payer", 226, 74, 0, PayerY, () => game.ChoosePayer(mode));
                var payer = payers[i] = plate.GetChild(plate.childCount - 1).GetComponent<Button>();
                payer.name = "Payer " + mode;
                var face = payer.transform.Find("Face").GetComponent<Image>();
                payerPlain = face.color;
                var coins = payerCoins[i] = payer.GetComponentInChildren<Text>();
                Place(coins, 42, -14, 118, 34, 28);
                coins.alignment = TextAnchor.MiddleLeft;
                var name = Caption(payer.transform, "", 27, 16, 158, 30, 23);
                name.text = TankName(mode);
                name.color = new Color(coins.color.r, coins.color.g, coins.color.b, 1);
                name.alignment = TextAnchor.MiddleLeft;
                name.resizeTextForBestFit = true;
                name.resizeTextMaxSize = 23;
                name.resizeTextMinSize = 15;
                name.fontStyle = FontStyle.Bold;
                Picture("Coin", payer.transform, Picture(Pic.Coin), -36, -14, 28, 28);
                // The relaxed Cove shares its painting with Sunlit Cove, so it shows the fish of its card.
                if (mode == GameMode.Cove)
                {
                    Picture("Picture", payer.transform, Picture(Pic.Goldie), -79, 0, 50, 50).preserveAspect = true;
                    continue;
                }
                var frame = Picture("Frame", payer.transform, face.sprite, -80, 0, 48, 48);
                frame.type = face.type;
                frame.pixelsPerUnitMultiplier = face.pixelsPerUnitMultiplier * 2;
                frame.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                var painting = view.Painting(mode);
                Picture("Painting", frame.transform, painting, 0, 0, painting ? 50 * painting.rect.width / painting.rect.height : 48, 50);
            }
        }

        // The chosen one shakes its coins when they do not reach.
        void DrawPayers(bool shown, float lacking)
        {
            int count = 0, slot = 0;
            foreach (var mode in PayerOrder) if (game.Purse(mode) != Purses.None) count++;
            for (int i = 0; i < payers.Length; i++)
            {
                int coins = game.Purse(PayerOrder[i]);
                bool here = shown && coins != Purses.None, chosen = game.Payer == PayerOrder[i];
                if (payers[i].gameObject.activeSelf != here) payers[i].gameObject.SetActive(here);
                if (!here) continue;
                ((RectTransform)payers[i].transform).anchoredPosition = new Vector2((slot++ - (count - 1) * .5f) * PayerStep, PayerY);
                payers[i].transform.Find("Face").GetComponent<Image>().color = chosen ? researchGold : payerPlain;
                Set(payerCoins[i], coins.ToString("N0", Numbers));
                float shake = chosen && !state.reducedMotion ? 9 * lacking * Mathf.Sin(Time.unscaledTime * 55) : 0;
                payerCoins[i].rectTransform.anchoredPosition = new Vector2(42 + shake, -14);
            }
        }
    }
}
