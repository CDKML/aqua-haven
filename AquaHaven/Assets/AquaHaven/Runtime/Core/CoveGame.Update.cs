using System;
using UnityEngine;

namespace AquaHaven
{
    // A newer version on Google Play (#291) is offered on the start screen only, never over another question, and at most
    // once a day: whoever says Later is left alone until tomorrow.
    public sealed partial class CoveGame
    {
        const string UpdateAskedKey = "updateAsked";
        const float UpdateLook = .5f;
        public static IUpdates Updates;
        static int updateAsked = -1;
        float updateLookIn;

        // Tests start from a day on which nothing was asked.
        public static void ForgetUpdateAsked() => updateAsked = -1;

        void LookForUpdate()
        {
            if (store != null)
            {
                Updates ??= new PlayUpdates();
                updateAsked = PlayerPrefs.GetInt(UpdateAskedKey, -1);
            }
            Updates?.Check();
        }

        void OfferUpdate()
        {
            if (Updates == null || !hud.StartIsQuiet || (updateLookIn -= Time.unscaledDeltaTime) > 0) return;
            updateLookIn = UpdateLook;
            int today = DailyShell.DayOf(DateTime.Now);
            if (updateAsked == today || !Updates.Available) return;
            updateAsked = today;
            if (store != null)
            {
                PlayerPrefs.SetInt(UpdateAskedKey, today);
                PlayerPrefs.Save();
            }
            hud.ShowUpdate(true);
        }

        public void AnswerUpdate(bool now)
        {
            sound.Click();
            hud.ShowUpdate(false);
            if (now) Updates?.Begin();
        }
    }
}
