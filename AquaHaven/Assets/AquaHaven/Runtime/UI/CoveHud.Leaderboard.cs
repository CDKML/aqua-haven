using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The leaderboard (#324): one table of names and scores, inside the game and as wide as the screen is. Whoever has not
    // joined first reads what is sent, and both answers look the same. A username is optional, and any other player's
    // name can be hidden and reported from its row.
    public sealed partial class CoveHud
    {
        public const string JoinText =
            "See your score next to other players'. If you join, your score, a random player number and your username, if you " +
            "write one, go to Unity, who run the table for us, and everyone on it can see them. Unity also receives your IP address.\n" +
            "You can leave whenever you like. That removes your username; write to us to delete your score too.";
        public const string ScoreText = "{0} points for each finished round, plus up to {0} for speed";
        public const string NameText = "{0} to {1} letters or numbers. Please don't use your real name. Leave it empty to stay anonymous.";
        public const string NameRefused = "Please choose another username.";
        public const string ReportText = "You will no longer see this player's username. If you also report it, its player number is copied " +
            "and our contact page opens, so you can paste it into a message to us.";
        public const string BoardProblem = "The leaderboard can't be reached right now. Please try again later.";
        const float RowHeight = 62, TableWidth = 920, TableHeight = 434;
        static readonly Color OwnRow = new Color(.96f, .78f, .3f, .28f), EvenRow = new Color(1, 1, 1, .05f), OddRow = new Color(1, 1, 1, 0);
        GameObject joinPanel, boardPanel, namePanel, reportPanel;
        Button leaderboard, winLeaderboard, leaveBoard;
        InputField joinName, newName;
        Text boardNotice, nameNote, joinNote, nameCode, reportName;
        RectTransform tableRows;
        Row ownRow;
        readonly List<Row> rows = new List<Row>();
        string reported = "";
        bool confirmLeave;

        sealed class Row
        {
            public Image back;
            public Text rank, name, score;
            public Button report;
            public string id;
        }

        public bool LeaderboardShowing => Shows(joinPanel) || Shows(boardPanel) || Shows(namePanel) || Shows(reportPanel);
        static bool Shows(GameObject panel) => panel && panel.activeSelf;
        public string RowText(int row) => $"{rows[row].rank.text} | {rows[row].name.text} | {rows[row].score.text}";
        public string OwnRowText => ownRow.back.gameObject.activeSelf ? $"{ownRow.rank.text} | {ownRow.name.text} | {ownRow.score.text}" : "";
        public int RowsShown => rows.FindAll(r => r.back.gameObject.activeSelf).Count;
        public void PressReport(int row) => rows[row].report.onClick.Invoke();

        void BuildLeaderboard(Text title)
        {
            var plate = Question("Join leaderboard", title, "Join the leaderboard?", JoinText, 850, 362, 176, 280);
            joinPanel = plate.parent.gameObject;
            joinName = NameField(plate, "Username (optional)", -28);
            joinNote = Caption(plate, "", 0, -100, 880, 44, 26);
            ShareButton(plate, "No thanks", 400, 104, -215, -196, CloseLeaderboard);
            ShareButton(plate, "Join", 400, 104, 215, -196, JoinBoard);
            ShareButton(plate, "Read the privacy policy", 480, 84, 0, -326, OpenPrivacyPolicy);

            plate = Question("Leaderboard window", title, "Leaderboard", "", 880, 386, 332, 44);
            boardPanel = plate.parent.gameObject;
            var how = plate.Find("Explanation").GetComponent<Text>();
            how.text = Say(ScoreText, PlayerPoints.PerRound.ToString("N0", Numbers));
            how.fontSize = 24;
            BuildTable(plate);
            ownRow = MakeRow(plate);
            ownRow.back.rectTransform.anchoredPosition = new Vector2(0, -196);
            ownRow.back.color = OwnRow;
            boardNotice = Caption(plate, "", 0, 82, 800, 160, 32);
            ShareButton(plate, "Leave", 280, 96, -310, -350, LeaveBoard);
            leaveBoard = plate.GetChild(plate.childCount - 1).GetComponent<Button>();
            ShareButton(plate, "Username", 280, 96, 0, -350, () => { game.Sound.Click(); ShowName(true); });
            ShareButton(plate, "Back", 280, 96, 310, -350, CloseLeaderboard);
            Gold(plate);

            plate = Question("Username window", title, "Your username", "", 620, 240, 142, 90);
            namePanel = plate.parent.gameObject;
            plate.Find("Explanation").GetComponent<Text>().text = Say(NameText, PlayerNames.Shortest, PlayerNames.Longest);
            newName = NameField(plate, "Username (optional)", 40);
            nameNote = Caption(plate, "", 0, -36, 880, 44, 26);
            nameCode = Caption(plate, "", 0, -96, 880, 40, 24);
            ShareButton(plate, "Back", 400, 104, -215, -204, () => { game.Sound.Click(); ShowName(false); });
            ShareButton(plate, "Save", 400, 104, 215, -204, SaveName);

            plate = Question("Report window", title, "Hide this username?", ReportText, 600, 226, 30, 170);
            reportPanel = plate.parent.gameObject;
            reportName = Caption(plate, "", 0, 152, 880, 56, 38);
            ShareButton(plate, "Back", 280, 104, -310, -190, () => { game.Sound.Click(); ShowQuestion(reportPanel, false); });
            ShareButton(plate, "Hide", 280, 104, 0, -190, () => HideName(false));
            ShareButton(plate, "Hide and report", 280, 104, 310, -190, () => HideName(true));

            if (!win) return;
            winLeaderboard = Instantiate(restartTank, restartTank.transform.parent);
            winLeaderboard.name = "Win leaderboard";
            winLeaderboard.onClick = new Button.ButtonClickedEvent();
            winLeaderboard.onClick.AddListener(OpenLeaderboard);
            winLeaderboard.GetComponentInChildren<Text>().text = Say("Leaderboard");
            Shape(winLeaderboard, 270, 76, 455, 330);
        }

        // A list that scrolls under the finger.
        void BuildTable(Transform plate)
        {
            // Invisible, but it takes the drag.
            var window = Picture("Table", plate, null, 0, 80, TableWidth, TableHeight);
            window.color = Color.clear;
            window.raycastTarget = true;
            window.gameObject.AddComponent<RectMask2D>();
            tableRows = new GameObject("Rows", typeof(RectTransform)).GetComponent<RectTransform>();
            tableRows.SetParent(window.transform, false);
            tableRows.anchorMin = new Vector2(0, 1);
            tableRows.anchorMax = tableRows.pivot = new Vector2(.5f, 1);
            tableRows.anchorMin = new Vector2(.5f, 1);
            var scroll = window.gameObject.AddComponent<ScrollRect>();
            scroll.content = tableRows;
            scroll.viewport = window.rectTransform;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = RowHeight;
        }

        Row MakeRow(Transform parent)
        {
            var row = new Row { back = Picture("Row", parent, null, 0, 0, TableWidth, RowHeight - 4) };
            var line = row.back.transform;
            row.rank = Caption(line, "", -400, 0, 100, 46, 32);
            row.name = Caption(line, "", -70, 0, 520, 46, 32);
            row.name.alignment = TextAnchor.MiddleLeft;
            row.score = Caption(line, "", 270, 0, 180, 46, 32);
            row.score.alignment = TextAnchor.MiddleRight;
            var report = Caption(line, "Report", 412, 0, 88, 46, 22);
            report.raycastTarget = true;
            report.color = new Color(Cream.r, Cream.g, Cream.b, .65f);
            row.report = report.gameObject.AddComponent<Button>();
            row.report.onClick.AddListener(() => AskReport(row));
            return row;
        }

        InputField NameField(Transform plate, string hint, float y)
        {
            var box = Picture("Username field", plate, null, 0, y, 560, 78);
            var face = resume.transform.Find("Face").GetComponent<Image>();
            box.sprite = face.sprite;
            box.type = face.type;
            box.pixelsPerUnitMultiplier = face.pixelsPerUnitMultiplier;
            box.color = Cream;
            box.raycastTarget = true;
            var ink = new Color(.08f, .2f, .28f, 1);
            var words = Caption(box.transform, "", 0, 0, 500, 50, 34);
            var empty = Caption(box.transform, hint, 0, 0, 500, 50, 34);
            words.color = ink;
            empty.color = new Color(ink.r, ink.g, ink.b, .55f);
            words.supportRichText = words.resizeTextForBestFit = false;
            words.horizontalOverflow = HorizontalWrapMode.Overflow;
            var field = box.gameObject.AddComponent<InputField>();
            field.targetGraphic = box;
            field.textComponent = words;
            field.placeholder = empty;
            field.characterLimit = PlayerNames.Longest;
            field.lineType = InputField.LineType.SingleLine;
            field.onValidateInput += (_, _, typed) => PlayerNames.Letter(typed) ? typed : '\0';
            return field;
        }

        void OpenLeaderboard()
        {
            game.Sound.Click();
            ShowLeaderboard(true);
        }

        void CloseLeaderboard()
        {
            game.Sound.Click();
            ShowLeaderboard(false);
        }

        public void ShowLeaderboard(bool active)
        {
            bool joined = game.Leaderboard.Joined;
            confirmLeave = false;
            joinNote.text = "";
            ShowQuestion(namePanel, false);
            ShowQuestion(reportPanel, false);
            // Someone who stops while it is still joining has not joined.
            if (!active && !joined && game.Leaderboard.Busy) game.Leaderboard.Leave();
            ShowQuestion(joinPanel, active && !joined);
            ShowQuestion(boardPanel, active && joined);
            if (active && joined)
            {
                tableRows.anchoredPosition = Vector2.zero;
                game.Leaderboard.Open();
            }
            DrawLeaderboard();
        }

        // Back leads out of the window on top.
        public void BackFromLeaderboard()
        {
            if (Shows(reportPanel)) ShowQuestion(reportPanel, false);
            else if (Shows(namePanel)) ShowName(false);
            else ShowLeaderboard(false);
        }

        void JoinBoard()
        {
            game.Sound.Click();
            bool accepted = game.Leaderboard.Join(joinName.text);
            joinNote.text = accepted ? "" : Say(NameRefused);
            DrawLeaderboard();
        }

        void ShowName(bool active)
        {
            nameNote.text = "";
            newName.text = game.Leaderboard.Name;
            nameCode.text = Say("Your player number: {0}", game.Leaderboard.Id);
            ShowQuestion(namePanel, active);
        }

        void SaveName()
        {
            game.Sound.Click();
            if (game.Leaderboard.Rename(newName.text)) ShowName(false);
            else nameNote.text = Say(game.Leaderboard.Busy ? "Connecting…" : NameRefused);
            DrawLeaderboard();
        }

        void LeaveBoard()
        {
            game.Sound.Click();
            if (confirmLeave) game.LeaveLeaderboard();
            else confirmLeave = true;
            DrawLeaderboard();
        }

        void AskReport(Row row)
        {
            game.Sound.Click();
            reported = row.id;
            reportName.text = row.name.text;
            ShowQuestion(reportPanel, true);
        }

        void HideName(bool report)
        {
            game.Sound.Click();
            game.Leaderboard.Hide(reported);
            ShowQuestion(reportPanel, false);
            DrawLeaderboard();
            if (!report) return;
            GUIUtility.systemCopyBuffer = reported;
            if (!Application.isEditor) Application.OpenURL("https://cdkml.github.io/aquahaven-privacy/");
        }

        // The service answers in its own time, so the window follows along.
        public void DrawLeaderboard()
        {
            if (!LeaderboardShowing) return;
            var board = game.Leaderboard;
            if (joinPanel.activeSelf)
            {
                if (board.Joined)
                {
                    ShowQuestion(joinPanel, false);
                    ShowQuestion(boardPanel, true);
                }
                else
                {
                    joinPanel.transform.Find("Plate/Join").GetComponent<Button>().interactable = !board.Busy;
                    if (board.Busy) joinNote.text = Say("Connecting…");
                    else if (board.Problem) joinNote.text = Say(BoardProblem);
                    return;
                }
            }
            Set(leaveBoard.GetComponentInChildren<Text>(), Say(confirmLeave ? "Tap to confirm" : "Leave"));
            int count = board.Rows.Count;
            for (int i = 0; i < Mathf.Max(count, rows.Count); i++)
            {
                if (i == rows.Count)
                {
                    rows.Add(MakeRow(tableRows));
                    var box = rows[i].back.rectTransform;
                    box.anchorMin = box.anchorMax = box.pivot = new Vector2(.5f, 1);
                    box.anchoredPosition = new Vector2(0, -i * RowHeight);
                }
                rows[i].back.gameObject.SetActive(i < count);
                if (i < count) Fill(rows[i], board.Rows[i], i);
            }
            tableRows.sizeDelta = new Vector2(TableWidth, count * RowHeight);
            // The player's own place stays in sight below the list.
            ownRow.back.gameObject.SetActive(board.Mine != null);
            if (board.Mine is ScoreRow mine) Fill(ownRow, mine, -1);
            Set(boardNotice, count > 0 && !board.Problem ? "" : board.Busy ? Say("Connecting…") : board.Problem ? Say(BoardProblem) :
                Say("No scores yet. Finish a round to be the first!"));
            // A problem with an older table still on show is not worth covering it.
            if (count > 0) Set(boardNotice, "");
        }

        void Fill(Row row, ScoreRow data, int place)
        {
            var board = game.Leaderboard;
            bool own = data.Id == board.Id;
            string name = board.NameOf(data);
            row.id = data.Id;
            row.back.color = own ? OwnRow : place % 2 == 0 ? EvenRow : OddRow;
            Set(row.rank, data.Rank.ToString("N0", Numbers));
            Set(row.name, name == "" ? own ? Say("You") : Say("Player {0}", PlayerNames.Digits(data.Name)) : own ? name + "  ·  " + Say("You") : name);
            Set(row.score, data.Score.ToString("N0", Numbers));
            // Nothing to report about a player without a name.
            row.report.gameObject.SetActive(!own && name != "");
        }

        // The buttons under the aquariums, side by side; narrow screens shrink them together.
        void PlaceFooter(float width)
        {
            const float step = 330;
            leaderboard.gameObject.SetActive(game.OffersLeaderboard);
            // With the first aquarium, like the daily shell.
            research.gameObject.SetActive(System.Array.IndexOf(tanksSaved, true) >= 0);
            int shown = 0, at = 0;
            foreach (var button in footer) if (button.gameObject.activeSelf) shown++;
            float fit = width > 0 ? Mathf.Min(1, width / (shown * step - 20)) : 1;
            foreach (var button in footer)
            {
                if (!button.gameObject.activeSelf) continue;
                var box = (RectTransform)button.transform;
                box.localScale = Vector3.one * fit;
                box.anchoredPosition = new Vector2((at++ - (shown - 1) * .5f) * step * fit, -350);
            }
        }
    }
}
