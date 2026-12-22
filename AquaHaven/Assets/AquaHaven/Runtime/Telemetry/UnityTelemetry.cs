using System;
using System.Collections.Generic;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.UnityConsent;

namespace AquaHaven
{
    // Unity Analytics behind the player's answer (#216). Unity treats a missing answer as permission, so consent is
    // refused before the first scene loads, and Unity's services start only once the player has said yes.
    // In the Editor the answer is kept but nothing is ever sent.
    public sealed class UnityTelemetry : ITelemetry
    {
        const string ChoiceKey = "AquaHaven.ShareData", AgeKey = "AquaHaven.AgeAnswer", ErasureKey = "AquaHaven.ShareErasure";
        // Whether earlier data has to be erased: nothing was ever shared, some was, or the request has been made.
        const int NothingShared = 0, Shared = 1, Requested = 2;
        // Where Unity's SDK keeps its own progress. If a later SDK renames it, the services just start as before.
        const string UnityErasureKey = "unity.services.analytics.data_deletion_status";
        const int ErasureConfirmed = 2;
        const int MaxWaiting = 32;
        readonly List<CustomEvent> waiting = new List<CustomEvent>();
        bool starting, ready;

        public ShareChoice Choice { get; private set; }
        public AgeAnswer Age { get; private set; }

        public UnityTelemetry()
        {
            Age = SavedAge();
            Choice = Saved();
            if (NeedsServices(Choice, PlayerPrefs.GetInt(ErasureKey), PlayerPrefs.GetInt(UnityErasureKey))) StartServices();
        }

        // Someone who shared and then stopped needs the services only until Unity has confirmed the erasure request, which
        // may have failed, for example offline.
        public static bool NeedsServices(ShareChoice choice, int erasure, int unityStatus) => choice == ShareChoice.Yes ||
            erasure == Shared || erasure == Requested && unityStatus != ErasureConfirmed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void SetConsentAtLaunch()
        {
            if (!Application.isEditor) SetConsent(Saved() == ShareChoice.Yes);
        }

        static ShareChoice Saved()
        {
            int saved = PlayerPrefs.GetInt(ChoiceKey);
            return Allowed(saved == (int)ShareChoice.Yes ? ShareChoice.Yes : saved == 0 ? ShareChoice.Unasked : ShareChoice.No,
                SavedAge());
        }

        static AgeAnswer SavedAge()
        {
            int saved = PlayerPrefs.GetInt(AgeKey);
            return saved == (int)AgeAnswer.SixteenOrOver ? AgeAnswer.SixteenOrOver : saved == 0 ? AgeAnswer.Unasked : AgeAnswer.Under16;
        }

        // A yes holds only with an age of 16 or over: without an age it is asked again, and under 16 it is a no.
        public static ShareChoice Allowed(ShareChoice saved, AgeAnswer age) => age == AgeAnswer.Under16 ? ShareChoice.No :
            saved == ShareChoice.Yes && age != AgeAnswer.SixteenOrOver ? ShareChoice.Unasked : saved;

        static void SetConsent(bool share)
        {
            var consent = EndUserConsent.GetConsentState();
            consent.AnalyticsIntent = share ? ConsentStatus.Granted : ConsentStatus.Denied;
            consent.AdsIntent = ConsentStatus.Denied;
            EndUserConsent.SetConsentState(consent);
        }

        public void AnswerAge(bool sixteenOrOver)
        {
            Age = sixteenOrOver ? AgeAnswer.SixteenOrOver : AgeAnswer.Under16;
            PlayerPrefs.SetInt(AgeKey, (int)Age);
            PlayerPrefs.Save();
            if (!sixteenOrOver) Choose(false);
        }

        public void Choose(bool share)
        {
            if (share && Age != AgeAnswer.SixteenOrOver) return;
            Choice = share ? ShareChoice.Yes : ShareChoice.No;
            PlayerPrefs.SetInt(ChoiceKey, (int)Choice);
            if (share) PlayerPrefs.SetInt(ErasureKey, Shared);
            PlayerPrefs.Save();
            waiting.Clear();
            if (Application.isEditor) return;
            SetConsent(share);
            if (share) StartServices();
            else EraseIfShared();
        }

        public void Record(string name, params (string key, object value)[] values)
        {
            if (Choice != ShareChoice.Yes || Application.isEditor) return;
            var recorded = new CustomEvent(name);
            foreach (var (key, value) in values) recorded.Add(key, value);
            if (ready) AnalyticsService.Instance.RecordEvent(recorded);
            else if (waiting.Count < MaxWaiting) waiting.Add(recorded);
        }

        public void Flush()
        {
            if (ready && Choice == ShareChoice.Yes) AnalyticsService.Instance.Flush();
        }

        // Telemetry must never stop the game, so a failure is only logged.
        async void StartServices()
        {
            if (starting || ready || Application.isEditor) return;
            starting = true;
            try
            {
                await UnityServices.InitializeAsync();
                ready = true;
                // The answer may have changed while the services were starting.
                if (Choice == ShareChoice.Yes)
                    foreach (var recorded in waiting) AnalyticsService.Instance.RecordEvent(recorded);
                else EraseIfShared();
                waiting.Clear();
            }
            catch (Exception e)
            {
                Debug.LogWarning("Play data unavailable: " + e.Message);
            }
            starting = false;
        }

        void EraseIfShared()
        {
            if (!ready || PlayerPrefs.GetInt(ErasureKey) != Shared) return;
            try
            {
                AnalyticsService.Instance.RequestDataDeletion();
                PlayerPrefs.SetInt(ErasureKey, Requested);
                PlayerPrefs.Save();
            }
            catch (Exception e)
            {
                // Still marked as shared, so the next launch asks again.
                Debug.LogWarning("Could not request erasure: " + e.Message);
            }
        }
    }
}
