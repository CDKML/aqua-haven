using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // Adventure goals (#84, board since #109). A pill under the fish counter shows how many goals are done and the one
    // closest to done; tapping it opens the board with every goal and what each still needs. A coin goal celebrates on
    // the pill (gold, "+25") while play carries on; a goal that brings a new creature opens an introduction window
    // (what was achieved, what joined, a tip), dismissed with one tap. In Adventure the pill replaces the old
    // "Raise 3 Goldies" goal chip; the Cove keeps the chip.
    public sealed partial class CoveHud
    {
        [Header("Missions (#84)")]
        [SerializeField] Button missionPill;
        [SerializeField] GameObject missionList, missionDone;
        [SerializeField] RectTransform missionRow;
        [SerializeField] Button closeMissions, continueMission;
        static readonly Color DoneMark = new Color(.49f, .84f, .76f, 1), OpenMark = new Color(.96f, .78f, .3f, 1),
            LaterMark = new Color(.55f, .6f, .64f, 1), Celebration = new Color(.96f, .78f, .3f, 1);
        const float CelebrateSeconds = 2.6f, PillRefresh = .25f;
        Text pillTitle, pillProgress, doneTitle, doneAchieved, doneUnlocked, doneNext;
        Image pillFace;
        Color pillColor, pillTitleColor, pillProgressColor;
        bool pillGolden;
        static readonly Color CelebrationText = new Color(.07f, .22f, .29f, 1);
        readonly List<RectTransform> rows = new List<RectTransform>();
        float pillDrawnAt = -10, celebrateUntil = -10;
        int celebrated = -1;

        public bool MissionShowing => missionDone && missionDone.activeSelf;
        public bool MissionListShowing => missionList && missionList.activeSelf;
        public bool MissionPillShowing => missionPill && missionPill.gameObject.activeSelf;
        public bool MissionCelebrating => Time.unscaledTime < celebrateUntil;
        public string MissionPillText => pillTitle ? pillTitle.text + " | " + pillProgress.text : "";
        public string MissionDoneText => doneTitle
            ? string.Join(" | ", doneTitle.text, doneAchieved.text, doneUnlocked.text, doneNext.text) : "";

        bool HasMissions => game.Simulation.Missions != null;

        void BindMissions()
        {
            if (!missionPill) return;
            pillTitle = missionPill.transform.Find("Title").GetComponent<Text>();
            pillProgress = missionPill.transform.Find("Progress").GetComponent<Text>();
            pillFace = (Image)missionPill.targetGraphic;
            pillColor = pillFace.color;
            pillTitleColor = pillTitle.color;
            pillProgressColor = pillProgress.color;
            var plate = missionDone.transform.Find("Mission plate");
            doneTitle = plate.Find("Title").GetComponent<Text>();
            doneAchieved = plate.Find("Achieved").GetComponent<Text>();
            doneUnlocked = plate.Find("Unlocked").GetComponent<Text>();
            doneNext = plate.Find("Next").GetComponent<Text>();
            missionPill.onClick.AddListener(() => ShowMissionList(true));
            closeMissions.onClick.AddListener(() => ShowMissionList(false));
            continueMission.onClick.AddListener(game.ContinueMission);
            missionRow.gameObject.SetActive(false);
            missionList.SetActive(false);
            missionDone.SetActive(false);
        }

        // A coin goal done: the pill turns gold and names it with its reward, then returns to the closest goal.
        public void CelebrateMission(int index)
        {
            if (!missionPill) return;
            celebrated = index;
            celebrateUntil = Time.unscaledTime + CelebrateSeconds;
            pillDrawnAt = -10;
        }

        void DrawMissionPill()
        {
            if (!missionPill) return;
            bool show = HasMissions && !AtStart;
            if (missionPill.gameObject.activeSelf != show) missionPill.gameObject.SetActive(show);
            if (!show) return;
            float now = Time.unscaledTime;
            bool party = now < celebrateUntil;
            float glow = party ? Mathf.Clamp01((celebrateUntil - now) / .6f) : 0;
            pillFace.color = Color.Lerp(pillColor, Celebration, glow);
            // Dark text while the pill is gold, the usual cream and gold otherwise.
            bool golden = glow > .5f;
            if (golden != pillGolden)
            {
                pillGolden = golden;
                pillTitle.color = golden ? CelebrationText : pillTitleColor;
                pillProgress.color = golden ? CelebrationText : pillProgressColor;
            }
            missionPill.transform.localScale = Vector3.one *
                (1 + (party ? Coach.Pulse(now, .06f, state.reducedMotion) : 0));
            // The text changes only when progress does: refresh a few times a second, not every frame.
            if (now - pillDrawnAt < PillRefresh) return;
            pillDrawnAt = now;
            var sim = game.Simulation;
            var list = sim.Missions;
            if (party)
            {
                var done = list[celebrated];
                pillTitle.text = $"Goal done!  {done.title}";
                pillProgress.text = done.reward > 0 ? $"+{done.reward} coins" : done.goal;
                return;
            }
            int closest = sim.ClosestMission;
            string title = closest < 0 ? "Adventure complete" : $"{sim.DoneCount}/{list.Count}  {list[closest].title}";
            string progress = closest < 0 ? "Every goal done" : sim.MissionProgressText(list[closest]);
            if (pillTitle.text != title) pillTitle.text = title;
            if (pillProgress.text != progress) pillProgress.text = progress;
        }

        public void ShowMissionList(bool active)
        {
            if (!missionList) return;
            game.Sound.Click();
            missionList.SetActive(active);
            game.Simulation.Paused = active || menu.activeSelf;
            if (active) FillMissionRows();
        }

        void FillMissionRows()
        {
            var sim = game.Simulation;
            var list = sim.Missions;
            for (int i = 0; i < list.Count; i++)
            {
                if (i == rows.Count)
                {
                    var made = Instantiate(missionRow, missionRow.parent);
                    made.name = "Mission " + (i + 1);
                    rows.Add(made);
                }
                var row = rows[i];
                row.gameObject.SetActive(true);
                row.anchoredPosition = missionRow.anchoredPosition + Vector2.down * (i * missionRow.sizeDelta.y);
                var m = list[i];
                bool done = sim.IsDone(i), open = !done && sim.Missing(m) == MissionUnlock.None;
                row.Find("Mark").GetComponent<Image>().color = done ? DoneMark : open ? OpenMark : LaterMark;
                row.Find("Mark/Number").GetComponent<Text>().text = (i + 1).ToString();
                var title = row.Find("Title").GetComponent<Text>();
                var goal = row.Find("Goal").GetComponent<Text>();
                var status = row.Find("Status").GetComponent<Text>();
                title.text = m.title;
                goal.text = m.reward > 0 ? $"{m.goal}  ·  +{m.reward}" : m.goal;
                status.text = done ? "Done" : sim.MissionProgressText(m);
                float alpha = done || open ? 1 : .55f;
                title.color = new Color(title.color.r, title.color.g, title.color.b, alpha);
                goal.color = new Color(goal.color.r, goal.color.g, goal.color.b, alpha * .85f);
                status.color = new Color(status.color.r, status.color.g, status.color.b, alpha);
            }
        }

        // The introduction window for a goal that brought a new creature; index < 0 closes it.
        public void ShowMission(int index)
        {
            if (!missionDone) return;
            missionDone.SetActive(index >= 0);
            if (index < 0) return;
            menu.SetActive(false);
            var m = game.Simulation.Missions[index];
            doneTitle.text = m.title;
            doneAchieved.text = m.goal;
            string reward = m.reward > 0 ? $"+{m.reward} coins" : "";
            doneUnlocked.text = string.IsNullOrEmpty(m.unlocks) ? reward
                : string.IsNullOrEmpty(reward) ? m.unlocks : $"{m.unlocks}  ·  {reward}";
            doneNext.text = m.tip;
        }
    }
}
