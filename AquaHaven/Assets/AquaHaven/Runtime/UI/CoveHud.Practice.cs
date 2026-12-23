using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // The end of the practice aquarium (#304).
    public sealed partial class CoveHud
    {
        GameObject practised;

        public bool PractisedShowing => practised && practised.activeSelf;

        void BuildPractised(Text title)
        {
            var plate = Question("Practice done", title, "Well done!",
                "You know everything you need. Your own aquariums are just as you left them.", 440, 136, 36, 90);
            practised = plate.parent.gameObject;
            ShareButton(plate, "Once more", 400, 104, -215, -110, game.Practice);
            ShareButton(plate, "To the aquariums", 400, 104, 215, -110, game.EndPractice);
            Gold(plate);
        }

        public void ShowPractised(bool active) => ShowQuestion(practised, active);
    }
}
