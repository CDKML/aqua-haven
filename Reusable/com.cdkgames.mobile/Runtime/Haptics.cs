using UnityEngine;

namespace CDKGames.Mobile
{
    // Short phone vibrations. Handheld.Vibrate buzzes for about half a second, far too long for a tap,
    // so on Android this asks the system vibrator for a one-shot of a chosen length and strength.
    // Elsewhere it only counts, so tests can see a pulse was requested.
    public static class Haptics
    {
        public static int Sent { get; private set; }

        // milliseconds: length; strength: 1..255 where the phone supports it.
        public static void Pulse(int milliseconds, int strength)
        {
            if (milliseconds <= 0) return;
            Sent++;
#if CDK_MOBILE_HAPTICS && UNITY_ANDROID && !UNITY_EDITOR
            if (!Ready()) return;
            try
            {
                if (sdk >= 26)
                {
                    using var shot = effects.CallStatic<AndroidJavaObject>("createOneShot", (long)milliseconds, Mathf.Clamp(strength, 1, 255));
                    vibrator.Call("vibrate", shot);
                }
                else vibrator.Call("vibrate", (long)milliseconds);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Vibration unavailable: " + e.Message);
                vibrator = null;
            }
#endif
        }

#if CDK_MOBILE_HAPTICS && UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject vibrator;
        static AndroidJavaClass effects;
        static int sdk;
        static bool tried;

        static bool Ready()
        {
            if (tried) return vibrator != null;
            tried = true;
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                using var version = new AndroidJavaClass("android.os.Build$VERSION");
                sdk = version.GetStatic<int>("SDK_INT");
                if (sdk >= 26) effects = new AndroidJavaClass("android.os.VibrationEffect");
                if (vibrator != null && !vibrator.Call<bool>("hasVibrator")) vibrator = null;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Vibration unavailable: " + e.Message);
                vibrator = null;
            }
            // Never true: Unity adds the VIBRATE permission to the manifest only when it finds Handheld.Vibrate in code.
            if (sdk < 0) Handheld.Vibrate();
            return vibrator != null;
        }
#endif
    }
}
