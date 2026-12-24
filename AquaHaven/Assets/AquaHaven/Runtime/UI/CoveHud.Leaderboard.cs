using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The leaderboard window (#300). Whoever has not joined first reads what Google gets, and both answers look the same.
    // After that it opens Google's own boards, and is the place to leave again.
    public sealed partial class CoveHud
    {
        public const string JoinText =
            "Compare your best times with other players, for each aquarium you restore.\n\n" +
            "Your player name, picture and best times go to Google Play Games. Your profile there decides who sees them. " +
            "Google also collects how its service is used and technical details.\n\n" +
            "The game is the same either way. You can leave here whenever you like.";
        public const string JoinedText =
            "When you beat your best time, it goes to Google Play Games.\n\n" +
            "If you leave, no more times are sent. Those already there stay until you delete them in your Google Play Games profile.";
        public const string BoardProblem = "Google Play Games can't be reached right now. Please try again later.";
        GameObject joinPanel, boardPanel;
        Button leaderboard, winLeaderboard;

        public bool LeaderboardShowing => (joinPanel && joinPanel.activeSelf) || (boardPanel && boardPanel.activeSelf);

        void BuildLeaderboard(Text title)
        {
            var plate = Question("Join leaderboard", title, "Join the leaderboard?", JoinText, PlateHeight, 272, 62, 330);
            joinPanel = plate.parent.gameObject;
            ShareButton(plate, "No thanks", 400, 104, -215, -166, CloseLeaderboard);
            ShareButton(plate, "Join", 400, 104, 215, -166, game.JoinLeaderboard);
            ShareButton(plate, "Read the privacy policy", 480, 84, 0, -276, OpenPrivacyPolicy);

            plate = Question("Leaderboard window", title, "Leaderboard", JoinedText, 560, 200, 72, 200);
            boardPanel = plate.parent.gameObject;
            ShareButton(plate, "Leave", 280, 104, -315, -190, game.LeaveLeaderboard);
            ShareButton(plate, "Back", 280, 104, -5, -190, CloseLeaderboard);
            ShareButton(plate, "See the times", 300, 104, 315, -190, game.JoinLeaderboard);
            Gold(plate);

            if (!win) return;
            winLeaderboard = Instantiate(restartTank, restartTank.transform.parent);
            winLeaderboard.name = "Win leaderboard";
            winLeaderboard.onClick = new Button.ButtonClickedEvent();
            winLeaderboard.onClick.AddListener(OpenLeaderboard);
            winLeaderboard.GetComponentInChildren<Text>().text = Say("Leaderboard");
            Shape(winLeaderboard, 270, 76, 455, 330);
        }

        void OpenLeaderboard()
        {
            game.Sound.Click();
            ShowLeaderboard(true);
        }

        void CloseLeaderboard()
        {
            game.Sound.Click();
            game.Leaderboard.Cancel();
            ShowLeaderboard(false);
        }

        public void ShowLeaderboard(bool active)
        {
            ShowQuestion(joinPanel, active && !game.Leaderboard.Joined);
            ShowQuestion(boardPanel, active && game.Leaderboard.Joined);
            DrawLeaderboard();
        }

        // Google answers in its own time, so the window follows along.
        public void DrawLeaderboard()
        {
            if (!LeaderboardShowing) return;
            bool joined = boardPanel.activeSelf;
            var plate = (joined ? boardPanel : joinPanel).transform.Find("Plate");
            var board = game.Leaderboard;
            plate.Find("Explanation").GetComponent<Text>().text =
                Say(board.Waiting ? "Connecting…" : board.Problem ? BoardProblem : joined ? JoinedText : JoinText);
            plate.Find(joined ? "See the times" : "Join").GetComponent<Button>().interactable = !board.Waiting;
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
