using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The next round (#332): a restored aquarium begins again with one of three permanent upgrades. The window says what
    // stays, what is new and how much there still is to choose, and nothing restarts until a card is tapped.
    public sealed partial class CoveHud
    {
        const float BoonStep = 312;
        GameObject roundPanel;
        Text roundHeading, roundKept;
        Button[] boonCards;
        Image[] boonPictures;
        Text[] boonNotes;
        List<Boon> offered;

        public bool RoundShowing => roundPanel && roundPanel.activeSelf;
        public string BoonText(int card) => boonCards[card].GetComponentInChildren<Text>().text + " | " + boonNotes[card].text;
        public string KeptText => roundKept.text;
        public void PressBoon(int card) => game.StartRound(offered[card]);

        void BuildRound(Text title)
        {
            var plate = Question("Next round", title, "Restart", "Your aquarium begins again and keeps every permanent upgrade. " +
                "Enemies are a little stronger each round. Choose one more:", 850, 358, 262, 116);
            roundPanel = plate.parent.gameObject;
            roundHeading = plate.Find("Heading").GetComponent<Text>();
            int cards = AquariumSimulation.BoonsOffered;
            boonCards = new Button[cards];
            boonPictures = new Image[cards];
            boonNotes = new Text[cards];
            for (int i = 0; i < cards; i++)
            {
                int card = i;
                float x = (i - (cards - 1) * .5f) * BoonStep;
                ShareButton(plate, "Upgrade", 296, 330, x, 34, () => PressBoon(card));
                var button = boonCards[i] = plate.GetChild(plate.childCount - 1).GetComponent<Button>();
                button.name = "Permanent upgrade " + (i + 1);
                boonPictures[i] = Picture("Picture", button.transform, null, 0, 76, 130, 130);
                boonPictures[i].preserveAspect = true;
                var name = button.GetComponentInChildren<Text>();
                Place(name, 0, -20, 256, 46, 32);
                boonNotes[i] = Caption(button.transform, "", 0, -94, 260, 92, 27);
                boonNotes[i].color = name.color;
            }
            roundKept = Caption(plate, "", 0, -196, 900, 84, 27);
            ShareButton(plate, "Not now", 360, 96, 0, -334, () => { game.Sound.Click(); ShowRound(false); });
        }

        // The restart buttons lead here once the aquarium is restored. True when it opened.
        bool OfferRound()
        {
            if (!game.Simulation.RoundReady || CoveGame.Practicing) return false;
            game.Sound.Click();
            ShowRound(true);
            return true;
        }

        // What a restart button says: a plain restart, or the next round.
        string RestartWords(string plain) => game.Simulation.RoundReady && !CoveGame.Practicing
            ? Say("Start round {0}", game.Simulation.Round + 1) : Say(plain);

        public void ShowRound(bool active)
        {
            if (active)
            {
                var sim = game.Simulation;
                offered = sim.BoonOffer();
                roundHeading.text = Say("Round {0}", sim.Round + 1);
                for (int i = 0; i < boonCards.Length; i++)
                {
                    boonCards[i].gameObject.SetActive(i < offered.Count);
                    if (i >= offered.Count) continue;
                    int level = sim.BoonLevel(offered[i]) + 1;
                    ((RectTransform)boonCards[i].transform).anchoredPosition = new Vector2((i - (offered.Count - 1) * .5f) * BoonStep, 34);
                    boonPictures[i].sprite = Picture(BoonPicture(offered[i]));
                    boonCards[i].GetComponentInChildren<Text>().text = BoonName(offered[i], level);
                    boonNotes[i].text = BoonDetail(offered[i], level);
                }
                var kept = new List<string>();
                int have = 0;
                for (int i = 0; i < AquariumSimulation.BoonCount; i++)
                {
                    have += sim.BoonLevel((Boon)i);
                    if (sim.BoonLevel((Boon)i) > 0) kept.Add(BoonName((Boon)i, sim.BoonLevel((Boon)i)));
                }
                roundKept.text = (kept.Count > 0 ? Say("You keep: {0}", string.Join(", ", kept)) + "\n" : "") +
                    Say("You pick 1 each round. You have {0} of {1} permanent upgrades.", have, have + sim.BoonsLeft);
            }
            ShowQuestion(roundPanel, active);
        }

        static Pic BoonPicture(Boon boon) => boon switch
        {
            Boon.Savings => Pic.Coin,
            Boon.Shoal => Pic.Grown,
            Boon.Koro => Pic.Koro,
            Boon.Lumi => Pic.Lumi,
            Boon.Bloo => Pic.Bloo,
            Boon.Momo => Pic.Momo,
            Boon.Scales => Pic.FullGrown,
            Boon.Bellies => Pic.Pellet,
            _ => Pic.Chomper,
        };

        // Upgrades with several levels carry theirs.
        static string BoonName(Boon boon, int level)
        {
            string name = boon switch
            {
                Boon.Savings => Say("Savings"),
                Boon.Shoal => Say("First shoal"),
                Boon.Scales => Say("Golden scales"),
                Boon.Bellies => Say("Big bellies"),
                Boon.Taps => Say("Strong taps"),
                _ => boon.ToString(),
            };
            return AquariumSimulation.BoonTop(boon) > 1 ? name + " " + level : name;
        }

        static string BoonDetail(Boon boon, int level)
        {
            float value = AquariumSimulation.BoonValue(boon, level);
            return boon switch
            {
                Boon.Savings => Say("Start with {0} more coins", Number(value)),
                Boon.Shoal => Say("Grown Goldies from the start: {0}", Number(value)),
                Boon.Scales => Say("Coins are worth {0} more", Percent(value)),
                Boon.Bellies => Say("Fish stay full {0} longer", Percent(value)),
                Boon.Taps => Say("Each tap on Chomper counts as {0}", Number(value)),
                _ => Say("With you from the start"),
            };
        }
    }
}
