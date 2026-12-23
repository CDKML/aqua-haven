using System;
using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The daily shell (#254) sits beside Relaxed Cove on the start screen, once the player has an aquarium. Its window opens
    // the shell, shows the keepsake and the coins, and the row below shows what has been found and what comes tomorrow.
    public sealed partial class CoveHud
    {
        const float ShellCard = 670, CoveBarWidth = 860, OpenHalf = .15f, OpenFull = .75f, OpenDone = 1.35f;
        static readonly Color Silhouette = new Color(0, 0, 0, .55f);
        GameObject shellPanel;
        Button shellCard, shellOpen, shellDone;
        Text shellNote, shellWords;
        Image shellPose, shellNext, shellPicture, shellFind;
        Text[] slotNotes;
        Button[] slots;
        float openedAt = -100;
        int shellGift;

        public bool ShellShowing => shellPanel && shellPanel.activeSelf;
        public bool ShellOffered => shellCard && shellCard.gameObject.activeSelf;

        void BuildShell(Text title)
        {
            shellCard = Instantiate(cove, start.transform);
            shellCard.name = "Daily shell";
            shellCard.onClick = new Button.ButtonClickedEvent();
            shellCard.onClick.AddListener(() => { game.Sound.Click(); ShowShell(true); });
            Shape(shellCard, ShellCard, 118, 0, -230);
            var texts = shellCard.GetComponentsInChildren<Text>(true);
            texts[0].text = Say("Daily shell");
            Place(texts[0], 20, 22, 400, 48, 36);
            shellNote = texts[1];
            Place(shellNote, 20, -22, 400, 36, 25);
            texts[2].gameObject.SetActive(false);
            var face = shellCard.targetGraphic.transform;
            shellPose = Picture("Shell", face, null, -258, 4, 122, 122);
            shellNext = Picture("Next keepsake", face, null, 272, 0, 88, 88);
            shellNext.color = Silhouette;

            var plate = Question("Daily shell window", title, "Daily shell", "", 850, 368, 0, 10);
            shellPanel = plate.parent.gameObject;
            shellPicture = Picture("Shell", plate, null, 0, 172, 330, 330);
            shellFind = Picture("Find", plate, null, 0, 172, 170, 170);
            shellWords = Caption(plate, "", 0, -32, 880, 84, 33);
            slots = new Button[DailyShell.Names.Length];
            slotNotes = new Text[slots.Length];
            for (int i = 0; i < slots.Length; i++)
            {
                int keepsake = i;
                float x = (i - (slots.Length - 1) * .5f) * 130;
                ShareButton(plate, "Keepsake " + (i + 1), 122, 122, x, -156, () => PickKeepsake(keepsake));
                slots[i] = plate.GetChild(plate.childCount - 1).GetComponent<Button>();
                slots[i].GetComponentInChildren<Text>().text = "";
                Picture("Picture", slots[i].transform, view.KeepsakeSprite(i), 0, 0, 92, 92);
                slotNotes[i] = Caption(plate, "", x, -240, 128, 34, 23);
            }
            ShareButton(plate, "Open it!", 420, 112, 0, -334, OpenShell);
            Gold(plate);
            shellOpen = plate.GetChild(plate.childCount - 1).GetComponent<Button>();
            ShareButton(plate, "Got it", 300, 100, 0, -334, () => { game.Sound.Click(); ShowShell(false); });
            shellDone = plate.GetChild(plate.childCount - 1).GetComponent<Button>();
        }

        public void ShowShell(bool active)
        {
            openedAt = -100;
            shellGift = 0;
            ShowQuestion(shellPanel, active);
            DrawShell();
        }

        void OpenShell()
        {
            shellGift = game.OpenShell();
            if (shellGift == 0) return;
            openedAt = Time.unscaledTime;
            DrawShell();
        }

        void PickKeepsake(int keepsake)
        {
            game.ShowKeepsake(keepsake);
            shellGift = 0;
            DrawShell();
        }

        // The Relaxed Cove bar makes room for the shell, and the two together are as wide as the cards above.
        void PlaceShell(bool offered, float fit)
        {
            shellCard.gameObject.SetActive(offered);
            var bar = (RectTransform)cove.transform;
            var card = (RectTransform)shellCard.transform;
            float row = 2 * CardStep + CardWidth;
            bar.localScale = card.localScale = Vector3.one * (offered ? fit : 1);
            bar.anchoredPosition = new Vector2(offered ? (CoveBarWidth - row) * .5f * fit : 0, bar.anchoredPosition.y);
            card.anchoredPosition = new Vector2((row - ShellCard) * .5f * fit, bar.anchoredPosition.y);
        }

        void DrawShell()
        {
            if (!AtStart || !ShellOffered) return;
            var shell = game.Shell;
            bool ready = shell.Ready(DailyShell.DayOf(DateTime.Now)), still = state.reducedMotion;
            float wiggle = still ? 0 : Mathf.Max(0, Mathf.Sin(Time.unscaledTime * 1.6f)) * 7 * Mathf.Sin(Time.unscaledTime * 18);
            shellPose.sprite = view.Shell(ready ? 0 : 2);
            shellPose.transform.localRotation = Quaternion.Euler(0, 0, ready ? wiggle : 0);
            string note = ready ? Say("Something is waiting inside!") : Say("The next one opens tomorrow");
            if (shellNote.text != note) shellNote.text = note;
            shellNext.enabled = !shell.Complete;
            if (!shell.Complete) shellNext.sprite = view.KeepsakeSprite(shell.Found);
            if (!ShellShowing) return;

            float since = still ? OpenDone : Time.unscaledTime - openedAt;
            bool opening = since < OpenDone, open = !ready && since >= OpenFull;
            shellPicture.sprite = view.Shell(ready || since < OpenHalf ? 0 : open ? 2 : 1);
            shellPicture.transform.localRotation = Quaternion.Euler(0, 0, ready ? wiggle * .5f : 0);
            bool onShow = shell.Shown != DailyShell.None;
            shellFind.enabled = open && onShow;
            if (shellFind.enabled)
            {
                float rise = Mathf.SmoothStep(0, 1, (since - OpenFull) / (OpenDone - OpenFull));
                shellFind.sprite = view.KeepsakeSprite(shell.Shown);
                shellFind.rectTransform.anchoredPosition = new Vector2(0, Mathf.Lerp(110, 176, rise));
                shellFind.transform.localScale = Vector3.one * Mathf.Lerp(.5f, 1, rise);
            }
            string words = "";
            if (ready) words = Say("Every day it holds a gift for your aquarium");
            else if (open)
            {
                words = onShow ? Say(DailyShell.Names[shell.Shown]) + ": " + CoveGame.PowerOf((Keepsake)shell.Shown)
                    : Say("Tap a keepsake to put it in your aquariums");
                if (shellGift > 0) words = Say("{0} coins go to the next aquarium you enter", shellGift) + "\n" + words;
                else if (onShow) words += "\n" + Say("Tap it in your aquarium when it glows");
            }
            if (shellWords.text != words) shellWords.text = words;
            for (int i = 0; i < slots.Length; i++)
            {
                // The new keepsake joins the row once it has risen from the shell.
                bool found = i < shell.Found && !(opening && i == shell.Found - 1);
                slots[i].interactable = found;
                slots[i].transform.Find("Picture").GetComponent<Image>().color = found ? Color.white : Silhouette;
                string under = found && i == shell.Shown ? Say("On show") : i != shell.Found || opening ? ""
                    : ready ? Say("Today") : Say("Tomorrow");
                if (slotNotes[i].text != under) slotNotes[i].text = under;
            }
            if (shellOpen.gameObject.activeSelf != ready) shellOpen.gameObject.SetActive(ready);
            bool done = !ready && !opening;
            if (shellDone.gameObject.activeSelf != done) shellDone.gameObject.SetActive(done);
        }
    }
}
