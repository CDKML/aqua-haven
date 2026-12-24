using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // "A new version is ready!" (#291), a small window on the start screen. Google's own screen does the updating.
    public sealed partial class CoveHud
    {
        public const string UpdateTitle = "A new version is ready!";
        public const string UpdateText = "Update AquaHaven on Google Play. You keep your aquariums.";
        GameObject updatePanel;

        public bool UpdateShowing => updatePanel && updatePanel.activeSelf;

        // The start screen with nothing open over it.
        public bool StartIsQuiet => AtStart && !UpdateShowing && !AgeShowing && !ShareShowing && !HelpShowing && !StoryShowing
            && !LanguagesShowing && !ShellShowing && !ResearchShowing && !StartMenuShowing && !LeaderboardShowing;

        void BuildUpdate(Text title)
        {
            var plate = Question("Update question", title, UpdateTitle, UpdateText, 440, 136, 36, 90);
            updatePanel = plate.parent.gameObject;
            ShareButton(plate, "Later", 400, 104, -215, -110, () => game.AnswerUpdate(false));
            ShareButton(plate, "Update now", 400, 104, 215, -110, () => game.AnswerUpdate(true));
            Gold(plate);
        }

        public void ShowUpdate(bool active) => ShowQuestion(updatePanel, active);
    }
}
