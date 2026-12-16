using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // Adventure missions (#84). A pill under the fish counter names the current mission and its progress; tapping it
    // opens the list (done, current, still to come). Finishing one pauses play behind a Mission complete window with
    // what was achieved, what it unlocked and what comes next, dismissed with one tap. In Adventure the pill replaces
    // the old "Raise 3 Goldies" goal chip, which was the first mission; the Cove keeps the chip.
    public sealed partial class CoveHud
    {
        [Header("Missions (#84)")]
        [SerializeField] Button missionPill;
        [SerializeField] GameObject missionList, missionDone;
        [SerializeField] RectTransform missionRow;
        [SerializeField] Button closeMissions, continueMission;
        static readonly Color DoneMark = new Color(.49f, .84f, .76f, 1), CurrentMark = new Color(.96f, .78f, .3f, 1),
            LaterMark = new Color(.55f, .6f, .64f, 1);
        Text pillTitle, pillProgress, doneTitle, doneAchieved, doneUnlocked, doneNext;
        readonly List<RectTransform> rows = new List<RectTransform>();
        int pillMission = -1;
        string pillText;

        public bool MissionShowing => missionDone && missionDone.activeSelf;
        public bool MissionListShowing => missionList && missionList.activeSelf;
        public bool MissionPillShowing => missionPill && missionPill.gameObject.activeSelf;
        public string MissionPillText => pillTitle ? pillTitle.text + " | " + pillProgress.text : "";
        public string MissionDoneText => doneTitle
            ? string.Join(" | ", doneTitle.text, doneAchieved.text, doneUnlocked.text, doneNext.text) : "";

        bool HasMissions => game.Simulation.Missions != null;

        void BindMissions()
        {
            if (!missionPill) return;
            pillTitle = missionPill.transform.Find("Title").GetComponent<Text>();
            pillProgress = missionPill.transform.Find("Progress").GetComponent<Text>();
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

        void DrawMissionPill()
        {
            if (!missionPill) return;
            bool show = HasMissions && !AtStart;
            if (missionPill.gameObject.activeSelf != show) missionPill.gameObject.SetActive(show);
            if (!show) return;
            var sim = game.Simulation;
            var m = sim.CurrentMission;
            int index = state.mission;
            string progress = m == null ? "" : sim.MissionProgressText(m);
            if (index == pillMission && progress == pillText) return;
            pillMission = index;
            pillText = progress;
            pillTitle.text = m == null ? "Adventure complete" : $"{index + 1}/{sim.Missions.Count}  {m.title}";
            pillProgress.text = progress;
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
                bool done = i < state.mission, current = i == state.mission;
                row.Find("Mark").GetComponent<Image>().color = done ? DoneMark : current ? CurrentMark : LaterMark;
                row.Find("Mark/Number").GetComponent<Text>().text = (i + 1).ToString();
                var title = row.Find("Title").GetComponent<Text>();
                var goal = row.Find("Goal").GetComponent<Text>();
                var status = row.Find("Status").GetComponent<Text>();
                title.text = m.title;
                goal.text = m.goal;
                status.text = done ? "Done" : current ? sim.MissionProgressText(m) : "";
                float alpha = done || current ? 1 : .5f;
                title.color = new Color(title.color.r, title.color.g, title.color.b, alpha);
                goal.color = new Color(goal.color.r, goal.color.g, goal.color.b, alpha * .85f);
            }
        }

        // index < 0 closes the window.
        public void ShowMission(int index)
        {
            if (!missionDone) return;
            missionDone.SetActive(index >= 0);
            if (index < 0) return;
            menu.SetActive(false);
            var list = game.Simulation.Missions;
            var m = list[index];
            doneTitle.text = m.title;
            doneAchieved.text = m.goal;
            string reward = m.reward > 0 ? $"+{m.reward} coins" : "";
            doneUnlocked.text = string.IsNullOrEmpty(m.unlocks) ? reward
                : string.IsNullOrEmpty(reward) ? m.unlocks : $"{m.unlocks}  ·  {reward}";
            var next = index + 1 < list.Count ? list[index + 1] : null;
            doneNext.text = next == null ? "Nothing left: enjoy your cove" : $"{next.title}: {next.goal}";
        }
    }
}
