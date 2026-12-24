using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // Adventure goals (#84, board since #109), told with pictures since #201. The pill under the fish counter shows the
    // goal closest to done; tapping it opens the board, a card per goal, and tapping a card spells that goal out. A
    // finished goal opens a window with what was achieved and what it brings, and one tap takes it (#282). In Adventure the pill replaces the old "Raise 3 Goldies" goal chip; the Cove
    // keeps the chip.
    public sealed partial class CoveHud
    {
        // The pictures goals are told with, in the order of goalPictures.
        enum Pic { Goldie, Grown, FullGrown, Lumi, Koro, Bloo, Chomper, Coin, Pellet, Reef, Momo }

        [Header("Goals (#84, #201)")]
        [SerializeField] Button missionPill;
        [SerializeField] Image pillPicture, pillCoin;
        [SerializeField] Text pillLabel, pillReward;
        [SerializeField] GoalMeter pillMeter;
        [SerializeField] GameObject missionList, missionDone;
        [SerializeField] GoalCard goalCard;
        [SerializeField] Text goalHeading;
        [SerializeField] Button closeMissions, continueMission;
        [SerializeField] Image doneCoin;
        [SerializeField] Text doneGoal, doneReward, doneTip;
        [SerializeField] Image[] donePortraits;
        [SerializeField] Text[] doneNames, doneNotes;
        [SerializeField] Sprite[] goalPictures;
        [Tooltip("What grows back first in Emerald Forest and the Forgotten Kingdom")]
        [SerializeField] Texture2D[] regrowCutouts;
        static readonly Color Celebration = new Color(.96f, .78f, .3f, 1), CelebrationText = new Color(.07f, .22f, .29f, 1);
        const float CelebrateSeconds = 2.6f, PillRefresh = .25f;
        const int GoalsPerRow = 4;
        static readonly Vector2 GoalStep = new Vector2(232, 272);
        static readonly MissionUnlock[] Arrivals = { MissionUnlock.Lumi, MissionUnlock.Koro, MissionUnlock.Bloo, MissionUnlock.Momo, MissionUnlock.Chomper };
        Image pillFace;
        Color pillColor, pillTextColor;
        bool pillGolden;
        readonly List<GoalCard> cards = new List<GoalCard>();
        Sprite regrow;
        float pillDrawnAt = -10, celebrateUntil = -10;
        int celebrated = -1;
        // The goal in the window, or -1.
        public int MissionShown { get; private set; } = -1;
        Text doneWhat;

        public bool MissionShowing => missionDone && missionDone.activeSelf;
        public bool MissionListShowing => missionList && missionList.activeSelf;
        public bool MissionPillShowing => missionPill && missionPill.gameObject.activeSelf;
        public bool MissionCelebrating => Time.unscaledTime < celebrateUntil;
        // What the pill, the board and the window say (test hooks).
        public string MissionPillText => !pillLabel ? "" : pillLabel.text + " | " +
            (pillReward.gameObject.activeSelf ? pillReward.text : pillMeter.Summary);
        public IReadOnlyList<GoalCard> GoalCards => cards;
        public string GoalHeading => goalHeading.text;
        public string MissionDoneText
        {
            get
            {
                var said = new List<string> { doneGoal.text, doneWhat.text };
                if (doneReward.gameObject.activeSelf) said.Add(doneReward.text);
                for (int i = 0; i < doneNames.Length; i++)
                    if (doneNames[i].gameObject.activeSelf) said.Add(doneNames[i].text + ": " + doneNotes[i].text);
                if (doneTip.gameObject.activeSelf) said.Add(doneTip.text);
                said.Add(continueMission.GetComponentInChildren<Text>(true).text);
                return string.Join(" | ", said);
            }
        }

        bool HasMissions => game.Simulation.Missions != null;

        void BindMissions()
        {
            if (!missionPill) return;
            pillFace = (Image)missionPill.targetGraphic;
            pillColor = pillFace.color;
            pillTextColor = pillLabel.color;
            missionPill.onClick.AddListener(() => { if (!game.OpenReward()) ShowMissionList(true); });
            doneWhat = Instantiate(doneTip, doneTip.transform.parent);
            doneWhat.name = "What was achieved";
            Place(doneWhat, 0, 212);
            Shape(continueMission, 460, 108, 0, -240);
            closeMissions.onClick.AddListener(() => ShowMissionList(false));
            continueMission.onClick.AddListener(game.ContinueMission);
            goalCard.gameObject.SetActive(false);
            missionList.SetActive(false);
            missionDone.SetActive(false);
        }

        Sprite Picture(Pic pic) => goalPictures[(int)pic];

        // This tank's own scenery, for goals that restore it.
        Sprite Regrow
        {
            get
            {
                if (!InForest && !InKingdom) return Picture(Pic.Reef);
                if (regrow) return regrow;
                var art = regrowCutouts[InForest ? 0 : 1];
                return regrow = Sprite.Create(art, new Rect(0, 0, art.width, art.height), Vector2.one * .5f);
            }
        }

        // The main picture, a small one that says what happens to it, and the picture its steps are counted in.
        (Sprite main, Sprite extra, Sprite pip) GoalArt(Mission m) => m.kind switch
        {
            MissionGoal.OwnGoldies => (Picture(Pic.Goldie), null, Picture(Pic.Goldie)),
            MissionGoal.GrowGoldie or MissionGoal.GrownUp => (Picture(Pic.Grown), Picture(Pic.Pellet), Picture(Pic.Grown)),
            MissionGoal.FirstLink => (Picture(Pic.Lumi), Picture(Pic.Pellet), null),
            MissionGoal.DriveOffChomper => (Picture(Pic.Chomper), null, Picture(Pic.Chomper)),
            MissionGoal.BlooShove => (Picture(Pic.Bloo), Picture(Pic.Chomper), null),
            MissionGoal.KoroCatch => (Picture(Pic.Koro), Picture(Pic.Coin), null),
            MissionGoal.Regrow => (Regrow, null, Regrow),
            MissionGoal.FullTank => (Regrow, Picture(Pic.FullGrown), null),
            _ => (Picture(Pic.FullGrown), null, null),
        };

        // A few words under the picture.
        public static string GoalLabel(Mission m) => m.kind switch
        {
            MissionGoal.OwnGoldies => Say("Own {0} Goldies", m.count),
            MissionGoal.GrowGoldie => Say("Grow one up"),
            MissionGoal.GrownUp => Say("Grow up {0}", m.count),
            MissionGoal.FirstLink => Say("Feed in the glow"),
            MissionGoal.DriveOffChomper => Say("Chase him off"),
            MissionGoal.BlooShove => Say("Shove Chomper"),
            MissionGoal.KoroCatch => Say("Koro gets {0}", m.count),
            MissionGoal.Regrow => m.count > 1 ? Say("Restore {0}", m.count) : Say("Restore one"),
            MissionGoal.FullTank => Say("Restore and fill"),
            _ => Say("Fill the tank"),
        };

        Sprite Portrait(MissionUnlock who) => Picture(who == MissionUnlock.Lumi ? Pic.Lumi : who == MissionUnlock.Koro
            ? Pic.Koro : who == MissionUnlock.Bloo ? Pic.Bloo : who == MissionUnlock.Momo ? Pic.Momo : Pic.Chomper);

        // In the aquarium since the round began (#332).
        bool Here(MissionUnlock who) => who == MissionUnlock.Lumi ? state.lumi : who == MissionUnlock.Koro ? state.koro
            : who == MissionUnlock.Bloo ? state.bloo : who == MissionUnlock.Momo && state.momo;

        // The first thing a goal waits for: buying a helper, or Chomper's visits.
        static MissionUnlock First(MissionUnlock some)
        {
            foreach (var who in Arrivals) if ((some & who) != 0) return who;
            return MissionUnlock.None;
        }

        static string NeedLabel(MissionUnlock who) => who == MissionUnlock.Chomper ? Say("Later") : Say("First");

        // A coin goal done: the pill turns gold with its picture and reward, then returns to the closest goal.
        public void CelebrateMission(int index)
        {
            if (!missionPill) return;
            celebrated = index;
            celebrateUntil = Time.unscaledTime + CelebrateSeconds;
            pillDrawnAt = -10;
            Touch();
        }

        void DrawMissionPill()
        {
            if (!missionPill) return;
            bool show = HasMissions && !AtStart && (!game.Simulation.Guiding || game.Simulation.Guide == GuideStep.Goals);
            if (missionPill.gameObject.activeSelf != show) missionPill.gameObject.SetActive(show);
            if (!show) return;
            float now = Time.unscaledTime;
            // Gold for a moment after a goal, and for as long as a reward waits (#282).
            int owed = game.Simulation.FirstOwed;
            if (owed >= 0 && celebrated != owed) pillDrawnAt = -10;
            if (owed >= 0) celebrated = owed;
            bool party = owed >= 0 || now < celebrateUntil;
            float glow = owed >= 0 ? 1 : party ? Mathf.Clamp01((celebrateUntil - now) / .6f) : 0;
            pillFace.color = Color.Lerp(pillColor, Celebration, glow);
            // Dark text while the pill is gold, the usual cream otherwise.
            bool golden = glow > .5f;
            if (golden != pillGolden)
            {
                pillGolden = golden;
                pillLabel.color = pillReward.color = golden ? CelebrationText : pillTextColor;
            }
            missionPill.transform.localScale = Vector3.one *
                (1 + (party ? Coach.Pulse(now, .06f, state.reducedMotion) : 0));
            // The goal changes only when progress does: refresh a few times a second, not every frame.
            if (now - pillDrawnAt < PillRefresh) return;
            pillDrawnAt = now;
            var sim = game.Simulation;
            var list = sim.Missions;
            int index = party ? celebrated : sim.ClosestMission;
            bool coins = party && list[index].reward > 0;
            pillCoin.gameObject.SetActive(coins);
            pillReward.gameObject.SetActive(coins);
            if (index < 0)
            {
                pillPicture.sprite = Picture(Pic.FullGrown);
                pillLabel.text = Say("All goals done");
                pillMeter.Hide();
            }
            else
            {
                var m = list[index];
                var (main, _, pip) = GoalArt(m);
                pillPicture.sprite = main;
                pillLabel.text = party ? Say("Goal done!") : GoalLabel(m);
                if (coins) pillReward.text = "+" + m.reward;
                if (party) pillMeter.Hide();
                else Measure(pillMeter, m, pip);
            }
            // A label with nothing under it sits in the middle.
            var at = pillLabel.rectTransform.anchoredPosition;
            pillLabel.rectTransform.anchoredPosition = new Vector2(at.x, coins || pillMeter.Showing ? 17 : 0);
        }

        public void ShowMissionList(bool active)
        {
            if (!missionList) return;
            game.Sound.Click();
            missionList.SetActive(active);
            game.Simulation.Paused = active || menu.activeSelf;
            if (active) FillGoalCards();
            else game.Simulation.GoalsSeen();
        }

        void FillGoalCards()
        {
            var sim = game.Simulation;
            var list = sim.Missions;
            goalHeading.text = Say("GOALS  {0}/{1}", sim.DoneCount, list.Count);
            var top = ((RectTransform)goalCard.transform).anchoredPosition;
            for (int i = 0; i < list.Count; i++)
            {
                if (i == cards.Count)
                {
                    var made = Instantiate(goalCard, goalCard.transform.parent);
                    made.name = "Goal " + (i + 1);
                    int index = i;
                    made.GetComponent<Button>().onClick.AddListener(() => ExplainGoal(index));
                    cards.Add(made);
                }
                var card = cards[i];
                card.gameObject.SetActive(true);
                // Rows of four, each centered.
                int row = i / GoalsPerRow, inRow = Mathf.Min(GoalsPerRow, list.Count - row * GoalsPerRow);
                ((RectTransform)card.transform).anchoredPosition = new Vector2(
                    (i % GoalsPerRow - (inRow - 1) * .5f) * GoalStep.x, top.y - row * GoalStep.y);
                var m = list[i];
                var (main, extra, pip) = GoalArt(m);
                var missing = First(sim.Missing(m));
                card.Name(GoalLabel(m), main, extra);
                card.Progress(sim.IsDone(i), missing == MissionUnlock.None ? null : Portrait(missing), NeedLabel(missing));
                if (!sim.IsDone(i) && missing == MissionUnlock.None) Measure(card.Meter, m, pip);
                var helper = First(m.grants);
                card.Reward(m.reward, helper == MissionUnlock.None ? null : Portrait(helper));
            }
        }

        // Fish and reef are two jobs, so the last goal counts them apart (#276).
        void Measure(GoalMeter meter, Mission m, Sprite pip)
        {
            var sim = game.Simulation;
            if (m.kind == MissionGoal.FullTank)
            {
                meter.ShowPair(Mathf.Min(sim.GrownCount, rules.Capacity), rules.Capacity, Picture(Pic.FullGrown),
                    sim.ReefStages, AquariumSimulation.ReefStageCount, Regrow);
                return;
            }
            var (have, steps) = sim.MissionSteps(m);
            meter.Show(have, steps, pip);
        }

        // The whole sentence, for a card the pictures don't make clear.
        public void ExplainGoal(int index)
        {
            var sim = game.Simulation;
            var m = sim.Missions[index];
            game.Sound.Click();
            bool waits = !sim.IsDone(index) && sim.Missing(m) != MissionUnlock.None;
            goalHeading.text = waits ? $"{Say(m.goal)}  ·  {sim.MissionProgressText(m)}" : Say(m.goal);
        }

        // The window for a goal that brought a new creature: who came, and one tip. index < 0 closes it.
        public void ShowMission(int index)
        {
            if (!missionDone) return;
            missionDone.SetActive(index >= 0);
            MissionShown = index;
            if (index < 0)
            {
                pillDrawnAt = -10;
                return;
            }
            menu.SetActive(false);
            var m = game.Simulation.Missions[index];
            doneGoal.text = Say("Goal done!");
            doneWhat.text = Say(m.goal);
            // The heap stands in for the single coin (#292).
            doneCoin.gameObject.SetActive(false);
            doneReward.gameObject.SetActive(m.reward > 0);
            doneReward.text = "+" + m.reward;
            doneTip.text = Say(m.tip);
            // Without a new creature the goal's own picture stands above its coins.
            bool arrives = m.grants != MissionUnlock.None;
            doneTip.gameObject.SetActive(arrives);
            Place(doneTip, 0, m.reward > 0 ? -160 : -136);
            doneReward.rectTransform.localScale = Vector3.one * (arrives ? 1 : 1.9f);
            doneReward.color = EarnedColor;
            Place(doneReward, arrives ? 76 : 158, arrives ? -120 : -96);
            BuildHeap(m.reward, arrives, arrives ? new Vector2(-60, -120) : new Vector2(-80, -138));
            string helper = null;
            foreach (var who in Arrivals) if (who != MissionUnlock.Chomper && (m.grants & who) != 0 && !Here(who)) helper ??= who.ToString();
            continueMission.GetComponentInChildren<Text>(true).text = !game.Simulation.Owed(index) ? Say("Continue")
                : helper != null ? Say("Unlock {0}", helper) : m.reward > 0 ? Say("Collect {0} coins", m.reward) : Say("Continue");
            int came = 0, slot = 0;
            foreach (var who in Arrivals) if ((m.grants & who) != 0) came++;
            foreach (var who in Arrivals)
            {
                if ((m.grants & who) == 0 || slot >= donePortraits.Length) continue;
                float x = (slot - (came - 1) * .5f) * 300;
                donePortraits[slot].sprite = Portrait(who);
                doneNames[slot].text = who.ToString();
                doneNotes[slot].text = who == MissionUnlock.Chomper ? Say("Watch out!") : Here(who) ? Say("Already with you") : Say("Now in the shop");
                foreach (var part in new Graphic[] { donePortraits[slot], doneNames[slot], doneNotes[slot] })
                    part.rectTransform.anchoredPosition = new Vector2(x, part.rectTransform.anchoredPosition.y);
                slot++;
            }
            for (int i = 0; i < donePortraits.Length; i++)
            {
                donePortraits[i].gameObject.SetActive(i < slot);
                doneNames[i].gameObject.SetActive(i < slot);
                doneNotes[i].gameObject.SetActive(i < slot);
            }
            if (arrives) return;
            donePortraits[0].gameObject.SetActive(true);
            donePortraits[0].sprite = GoalArt(m).main;
            Place(donePortraits[0], 0, donePortraits[0].rectTransform.anchoredPosition.y);
        }
    }
}
