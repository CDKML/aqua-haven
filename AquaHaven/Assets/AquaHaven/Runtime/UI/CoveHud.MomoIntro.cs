using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The first time Momo joins (#344), a window shows what she does: a small scene in which a hungry fish asks for food and
    // Momo throws it a pellet, over and over. "Show me" closes it, and she does the same for a real fish. Reduced motion
    // keeps one still picture of the throw.
    public sealed partial class CoveHud
    {
        const float SceneTime = 3.4f, SceneThrow = 1.1f, SceneLands = 1.8f;
        GameObject momoIntro;
        Image sceneMomo, sceneFish, scenePellet, sceneBubble, sceneCheer;
        float sceneFrom;

        public bool MomoIntroShowing => momoIntro && momoIntro.activeSelf;

        void BuildMomoIntro(Text title)
        {
            var plate = Question("Meet Momo", title, "Meet Momo!", "", 660, 262, 0, 10);
            momoIntro = plate.parent.gameObject;
            var stage = Picture("Scene", plate, plate.GetComponent<Image>().sprite, 0, 88, 760, 250);
            stage.type = Image.Type.Sliced;
            stage.pixelsPerUnitMultiplier = plate.GetComponent<Image>().pixelsPerUnitMultiplier;
            stage.color = new Color(.16f, .47f, .6f);
            sceneMomo = Picture("Momo", stage.transform, view.MomoPortrait, -210, 0, 230, 230);
            sceneFish = Picture("Fish", stage.transform, Picture(Pic.Goldie), 190, -28, 160, 160);
            // Facing Momo.
            sceneFish.transform.localScale = new Vector3(-1, 1, 1);
            sceneBubble = Picture("Hungry", stage.transform, bubbleSkin ? bubbleSkin : bubbleSkin = Disc(96), 276, 62, 92, 92);
            Picture("Food", sceneBubble.transform, Picture(Pic.Pellet), 0, 0, 52, 52).preserveAspect = true;
            scenePellet = Picture("Pellet", stage.transform, Picture(Pic.Pellet), 0, 0, 50, 50);
            sceneCheer = Picture("Fed", stage.transform, Picture(Pic.Coin), 276, 62, 84, 84);
            sceneMomo.preserveAspect = sceneFish.preserveAspect = scenePellet.preserveAspect = sceneCheer.preserveAspect = true;
            Caption(plate, "When a fish gets very hungry, Momo feeds it by herself.", 0, -82, 880, 50, 34);
            var price = Caption(plate, "Each meal costs {0} coins, the same as when you feed them", 0, -138, 880, 44, 27);
            price.text = Say("Each meal costs {0} coins, the same as when you feed them", rules.Food);
            ShareButton(plate, "Show me", 360, 100, 0, -238, () => game.MetMomo());
        }

        static Sprite bubbleSkin;

        // A soft white disc for the thought of food.
        static Sprite Disc(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float r = size * .5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = new Vector2(x + .5f - r, y + .5f - r).magnitude;
                pixels[y * size + x] = new Color32(255, 248, 232, (byte)(240 * Mathf.Clamp01(r - d)));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size);
        }

        public void ShowMomoIntro(bool active)
        {
            sceneFrom = Time.unscaledTime;
            ShowQuestion(momoIntro, active);
            if (active) DrawMomoIntro();
        }

        void DrawMomoIntro()
        {
            if (!MomoIntroShowing) return;
            bool calm = state.reducedMotion;
            float t = calm ? (SceneThrow + SceneLands) * .5f : Mathf.Repeat(Time.unscaledTime - sceneFrom, SceneTime);
            bool flies = t >= SceneThrow && t < SceneLands, fed = t >= SceneLands;
            sceneMomo.sprite = view.MomoScene(t < SceneThrow - .3f ? 0 : t < SceneThrow ? 1 : 2);
            float bob = calm ? 0 : Mathf.Sin(Time.unscaledTime * 2.6f) * 7;
            // She comes closer, then leans into the throw.
            float near = Mathf.SmoothStep(-260, -190, t / (SceneThrow - .3f)) - (fed ? Mathf.SmoothStep(0, 70, (t - SceneLands - .7f) / .8f) : 0);
            sceneMomo.rectTransform.anchoredPosition = new Vector2(calm ? -190 : near, bob);
            sceneMomo.transform.localRotation = Quaternion.Euler(0, 0, calm ? 0 : t < SceneThrow ? 12 * Mathf.Clamp01((t - SceneThrow + .3f) / .3f)
                : -14 * (1 - Mathf.Clamp01((t - SceneThrow) / .4f)));
            float fly = Mathf.Clamp01((t - SceneThrow) / (SceneLands - SceneThrow));
            scenePellet.enabled = flies;
            scenePellet.rectTransform.anchoredPosition = Vector2.Lerp(new Vector2(-110, -34), new Vector2(128, -34), fly) + Vector2.up * (300 * fly * (1 - fly));
            sceneBubble.gameObject.SetActive(!fed);
            sceneBubble.transform.localScale = Vector3.one * (calm ? 1 : Mathf.Clamp01(t / .25f) * (1 + .06f * Mathf.Sin(Time.unscaledTime * 7)));
            // Fed: a hop, and a coin to come.
            float joy = fed ? Mathf.Clamp01((t - SceneLands) / .9f) : 0;
            sceneFish.rectTransform.anchoredPosition = new Vector2(190, -28 - bob * .6f + 34 * Mathf.Abs(Mathf.Sin(joy * 2 * Mathf.PI)));
            sceneFish.color = Color.Lerp(new Color(.78f, .8f, .86f), Color.white, fed ? joy * 4 : 0);
            sceneCheer.enabled = fed && joy > .25f;
            sceneCheer.rectTransform.anchoredPosition = new Vector2(276, 30 + 50 * joy);
            sceneCheer.color = new Color(1, 1, 1, Mathf.Clamp01((SceneTime - t) * 3));
        }
    }
}
