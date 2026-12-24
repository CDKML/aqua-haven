using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // Teaches the game (#245). A new player first sees what the game is about in three pictures, then plays the first steps
    // with a speech panel and a hand that taps the thing to touch (#287). Later the same panel teaches Lumi's glow and Chomper the first
    // time each one matters. "How to play" keeps it all on one page, open from the start screen and the pause menu.
    // Built from the pause menu's pieces, so the HUD prefab needs no rebuild.
    public sealed partial class CoveHud
    {
        const float LessonWidth = 860, LessonHeight = 122, LessonSides = 340;
        static Sprite pointer;
        GameObject story, help;
        RectTransform lessonPlate, arrow;
        Text lessonText;
        Image lessonPicture;
        Button skipGuide;
        // The spot is only for looking at, so an arrow points there instead of the hand.
        bool lookOnly;
        // What the panel teaches now, or null when it is hidden.
        string lesson;

        public bool StoryShowing => story && story.activeSelf;
        public bool HelpShowing => help && help.activeSelf;
        public bool LessonShowing => lessonPlate && lessonPlate.gameObject.activeSelf;
        public string LessonText => LessonShowing ? lessonText.text : null;
        public bool ArrowShowing => arrow && arrow.gameObject.activeSelf;

        void BuildGuide()
        {
            Text title = null;
            foreach (Transform child in settingsPlate) if (!title) child.TryGetComponent(out title);
            BuildStory(title);
            BuildHelp(title);
            BuildMomoIntro(title);
            BuildLanguages(title);
            BuildStartMenu(title);
            BuildOnward(title);
            BuildShell(title);
            BuildResearch(title);

            var source = mainPlate.GetComponent<Image>();
            var plate = Picture("Lesson", transform, source.sprite, 0, 0, LessonWidth, LessonHeight);
            plate.type = source.type;
            plate.pixelsPerUnitMultiplier = source.pixelsPerUnitMultiplier;
            plate.color = source.color;
            lessonPlate = plate.rectTransform;
            lessonPlate.anchorMin = lessonPlate.anchorMax = lessonPlate.pivot = new Vector2(.5f, 0);
            lessonPlate.anchoredPosition = new Vector2(0, 30);
            lessonPicture = Picture("Who", plate.transform, null, -360, 0, 100, 92);
            lessonPicture.preserveAspect = true;
            lessonText = Caption(plate.transform, "", 0, 0, 0, LessonHeight - 14, 33);
            lessonText.alignment = TextAnchor.MiddleLeft;
            skipGuide = Instantiate(sound, plate.transform);
            skipGuide.name = "Skip";
            skipGuide.onClick = new Button.ButtonClickedEvent();
            skipGuide.GetComponentInChildren<Text>().text = Say("Skip");
            skipGuide.onClick.AddListener(game.SkipGuide);
            Shape(skipGuide, 136, 78, 344, 0);

            arrow = Picture("Arrow", transform, pointer ? pointer : pointer = Pointer(96), 0, 0, 88, 88).rectTransform;
            // Its tip is what touches the target.
            arrow.pivot = new Vector2(.5f, 0);
            lessonPlate.gameObject.SetActive(false);
            arrow.gameObject.SetActive(false);
            BuildHand();
        }

        Text Caption(Transform parent, string words, float x, float y, float width, float height, int size)
        {
            var text = Instantiate(motionNote, parent);
            text.name = "Caption";
            text.text = Say(words);
            text.color = Cream;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            Place(text, x, y, width, height, size);
            text.resizeTextForBestFit = true;
            return text;
        }

        // What the game is about, in three pictures.
        void BuildStory(Text title)
        {
            var plate = Question("Story", title, "Welcome to AquaHaven!", "", 620, 236, 0, 10);
            story = plate.parent.gameObject;
            var pictures = new[] { Pic.Goldie, Pic.Coin, Pic.Reef };
            var words = new[] { "Feed your fish", "They grow and make coins", "Bring the reef back to life" };
            for (int i = 0; i < pictures.Length; i++)
            {
                float x = (i - 1) * 310;
                Picture("Picture", plate, Picture(pictures[i]), x, 78, 150, 150).preserveAspect = true;
                Caption(plate, words[i], x, -52, 280, 84, 31);
                if (i > 0) Picture("Then", plate, pointer ? pointer : pointer = Pointer(96), x - 155, 78, 56, 56)
                    .transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            ShareButton(plate, "I know how to play", 400, 104, -215, -212, () => game.BeginGuide(false));
            ShareButton(plate, "Show me how", 400, 104, 215, -212, () => game.BeginGuide(true));
        }

        void BuildHelp(Text title)
        {
            var plate = Question("How to play page", title, "How to play", "", 830, 358, 0, 10);
            help = plate.parent.gameObject;
            // Reefcrab's picture comes from the tank (#321).
            var rows = new (Pic? picture, string words)[]
            {
                (Pic.Pellet, "Tap the water to drop food. Fish swim to it by themselves, but only when they are hungry: a bubble shows it."),
                (Pic.Grown, "Fish grow as they eat. Once grown, they make coins."),
                (Pic.Coin, "Tap the coins, or swipe over them, before they fade."),
                (Pic.Reef, "Spend coins on more fish, helpers and upgrades, and bring the tank back to life."),
                (Pic.Lumi, "Lumi: fish inside her light make coins faster. They carry a small coin sign."),
                (Pic.Koro, "Koro: picks up the coins you miss."),
                (Pic.Bloo, "Bloo: pushes Chomper away from your fish."),
                (Pic.Momo, "Momo: feeds fish that are very hungry. Each meal costs the usual price."),
                (Pic.Chomper, "Chomper scares your fish and steals coins. Tap him again and again to drive him off."),
                (null, "Reefcrab holds a gate with two claws. Hit one, then the other right away, until he flees. If he has a fish, hit that claw first."),
            };
            for (int i = 0; i < rows.Length; i++)
            {
                float x = i < 5 ? -245 : 245, y = 244 - i % 5 * 114;
                var picture = rows[i].picture.HasValue ? Picture(rows[i].picture.Value) : view.Visitor(GameMode.Kingdom);
                Picture("Picture", plate, picture, x - 180, y, 88, 88).preserveAspect = true;
                var words = Caption(plate, rows[i].words, x + 56, y, 350, 112, 24);
                words.alignment = TextAnchor.MiddleLeft;
            }
            bool again = !CoveGame.Practicing;
            ShareButton(plate, "Got it", 300, 88, again ? -245 : 0, -346, () => { game.Sound.Click(); ShowHelp(false); });
            // The lessons in an aquarium of their own, for whoever missed them (#304).
            if (again) ShareButton(plate, "Play the tutorial", 400, 88, 195, -346, game.Practice);
        }

        public void ShowStory(bool active) => ShowQuestion(story, active);

        public void ShowHelp(bool active) => ShowQuestion(help, active);

        void OpenHelp()
        {
            game.Sound.Click();
            ShowHelp(true);
        }

        // Runs before the hint bar, which stays quiet while the panel speaks.
        void DrawGuide()
        {
            var sim = game.Simulation;
            Sprite who = null;
            Vector2? spot = null;
            RectTransform control = null;
            lookOnly = false;
            handSide = 1;
            lesson = AtStart || sim.Paused || game.Shopping || state.fish.Count == 0 ? null
                : sim.Guiding ? FirstSteps(sim, out who, out spot, out control) : Meeting(sim, out who, out spot, out control);
            bool speaks = lesson != null;
            if (lessonPlate.gameObject.activeSelf != speaks) lessonPlate.gameObject.SetActive(speaks);
            bool points = speaks && (spot.HasValue || control);
            if (arrow.gameObject.activeSelf != (points && lookOnly)) arrow.gameObject.SetActive(points && lookOnly);
            ShowHand(points && !lookOnly);
            if (!speaks) return;
            // Between the Feed and Upgrades buttons, smaller on narrow screens.
            lessonPlate.localScale = Vector3.one * Mathf.Clamp((safe.rect.width - 2 * LessonSides) / LessonWidth, .5f, 1);
            lessonPicture.sprite = who;
            string said = Time.unscaledTime < noticeUntil ? notice : lesson;
            if (lessonText.text != said) lessonText.text = said;
            bool skips = sim.Guiding;
            if (skipGuide.gameObject.activeSelf != skips) skipGuide.gameObject.SetActive(skips);
            float left = -290, right = skips ? 262 : 412;
            lessonText.rectTransform.sizeDelta = new Vector2(right - left, lessonText.rectTransform.sizeDelta.y);
            lessonText.rectTransform.anchoredPosition = new Vector2((left + right) * .5f, 0);
            if (!points) return;
            if (control)
            {
                // On the lower part of the control, so its words stay readable.
                var box = control.rect;
                PlaceHand(safe.InverseTransformPoint(control.TransformPoint(new Vector3(box.center.x, Mathf.Lerp(box.yMin, box.yMax, .2f)))));
            }
            else if (RectTransformUtility.ScreenPointToLocalPointInRectangle(safe, view.ToScreen(spot.Value), uiCamera, out var at))
            {
                if (lookOnly) arrow.localPosition = at + Vector2.up * (state.reducedMotion ? 0 : 12 * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4)));
                else PlaceHand(at);
            }
        }

        string FirstSteps(AquariumSimulation sim, out Sprite who, out Vector2? spot, out RectTransform control)
        {
            var first = state.fish[0];
            who = Picture(first.stage > 0 ? Pic.Grown : Pic.Goldie);
            spot = null;
            control = null;
            bool food = sim.FoodInWater > 0;
            if (sim.Guide == GuideStep.Collect || sim.Guide == GuideStep.Earn || (sim.Guide == GuideStep.Buy && !sim.CanBuy))
                spot = LooseCoin();
            else if ((sim.Guide == GuideStep.Feed || sim.Guide == GuideStep.Grow) && !food)
                spot = BesideFish(first);
            switch (sim.Guide)
            {
                case GuideStep.Feed:
                    return food ? Say("Goldie swims to the food by himself") : Say("Goldie is hungry! Tap the water near him to drop food");
                case GuideStep.Collect:
                    who = Picture(Pic.Coin);
                    return Say("He made a coin! Tap it to pick it up");
                case GuideStep.Grow:
                    return sim.GuideLeft == 1 ? Say("Feed him once more and he will grow")
                        : Say("Fish grow as they eat. Feed him {0} more times", sim.GuideLeft);
                case GuideStep.Earn:
                    return sim.GuideLeft == 1 ? Say("Grown Goldies make coins on their own. Take 1 more")
                        : Say("Grown Goldies make coins on their own. Take {0}", sim.GuideLeft);
                case GuideStep.Buy:
                    if (!sim.CanBuy) return Say("Take a few more coins to buy another Goldie");
                    control = (RectTransform)buy.transform;
                    return Say("More fish, more coins! Buy another Goldie up here");
                default:
                    who = Picture(Pic.Reef);
                    control = missionPill ? (RectTransform)missionPill.transform : null;
                    return Say("These are your goals. Each one brings something new. Tap to see them");
            }
        }

        // The first time a creature matters: Lumi until her glow has been used once, Chomper until he is driven off once.
        string Meeting(AquariumSimulation sim, out Sprite who, out Vector2? spot, out RectTransform control)
        {
            who = null;
            spot = null;
            control = null;
            if (StarveHint(out _)) return null;
            var c = sim.Chomper;
            if (state.drivenOff == 0 && (c.Phase == ChomperPhase.Warning || c.Phase == ChomperPhase.Active))
            {
                who = Picture(Pic.Chomper);
                if (c.Phase == ChomperPhase.Warning) return Say("Chomper is coming! He scares your fish and steals coins");
                spot = c.pos;
                handSide = c.pos.x > 4 ? -1 : 1;
                return Say("Tap Chomper again and again until he flees!");
            }
            // Reefcrab on his first visit (#321).
            var crab = sim.Crab;
            if (crab.count == 0 && (crab.Phase == CrabPhase.Approaching || crab.Phase == CrabPhase.Gripping))
            {
                who = view.Visitor(GameMode.Kingdom);
                if (crab.Phase == CrabPhase.Approaching) return Say("Reefcrab wants the shell gate! Once he grabs it, he catches fish that swim by");
                if (crab.stagger > 0) return Say("Both claws are off! He grabs on again, so get ready");
                spot = sim.CrabClaw(crab.held > 0 ? crab.heldBy : crab.LeftHolds ? -1 : 1);
                handSide = -1;
                return crab.held > 0 ? Say("He has a Goldie! Keep hitting that claw until it opens")
                    : crab.LeftHolds && crab.RightHolds ? Say("Hit one claw, then the other right away. {0} more times and he flees", sim.CrabGrips - crab.broken)
                    : Say("Quick, the other claw, before the first one grabs again!");
            }
            if (state.momo && state.momoLesson < AquariumSimulation.MomoKnown && sim.MomoLessonQuiet)
            {
                who = Picture(Pic.Momo);
                return MomoLesson(sim, out spot, out control);
            }
            if (CoveGame.Practicing && sim.LumiUnlocked && !state.lumi)
            {
                who = Picture(Pic.Lumi);
                control = (RectTransform)lumi.transform;
                return Say("Lumi is here! Tap to bring her in");
            }
            if (!state.lumi || state.linkSeen || sim.Eel.Phase != EelPhase.Idle) return null;
            who = Picture(Pic.Lumi);
            bool grown = false;
            foreach (var f in state.fish)
            {
                if (f.stage == 0) continue;
                grown = true;
                if (f.boost <= 0) continue;
                // A big fish is in the light right now: this is the moment.
                spot = BesideFish(f);
                return Say("Now! Drop food for the Goldie inside Lumi's light");
            }
            if (!grown) return Say("Fish inside Lumi's light make coins faster. Grow a Goldie up first");
            spot = state.lumiPos + Vector2.up * .8f;
            lookOnly = true;
            return Say("Fish inside Lumi's light make coins faster. Wait for a big Goldie to swim in");
        }

        Vector2? LooseCoin()
        {
            foreach (var coin in state.coins) if (coin.active)
            {
                handSide = coin.pos.x > 4 ? -1 : 1;
                return coin.pos;
            }
            return null;
        }

        // A gold arrow pointing down, with a dark outline: a stem and a head.
        static Sprite Pointer(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            Color fill = new Color(1, .82f, .3f), edge = new Color(.04f, .14f, .2f);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                // In units of the picture's height; the tip is near the bottom.
                float px = Mathf.Abs((x + .5f) / size - .5f), py = (y + .5f) / size;
                float head = Mathf.Max((px * 1.25f - (py - .07f)) * .62f, py - .5f);
                float stem = Mathf.Max(px - .14f, Mathf.Abs(py - .66f) - .26f);
                float shape = Mathf.Min(head, stem);
                var color = Color.Lerp(edge, fill, Mathf.Clamp01(.5f - (shape + .035f) * size));
                color.a = Mathf.Clamp01(.5f - (shape - .015f) * size);
                pixels[y * size + x] = color;
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size);
        }
    }
}
