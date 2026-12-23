using UnityEngine;

namespace AquaHaven
{
    // Whether a newer version is out (#291). Tests use their own.
    public interface IUpdates
    {
        bool Available { get; }
        // Asks in the background; the answer shows up in Available, if at all.
        void Check();
        void Begin();
    }

    // Google Play in-app updates, through Plugins/Android/PlayUpdate.java. Finds nothing in the Editor, offline, or in a
    // copy that was not installed from Google Play.
    public sealed class PlayUpdates : IUpdates
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        const string Bridge = "com.cdkgames.aquahaven.PlayUpdate";
        bool broken;

        public bool Available
        {
            get
            {
                if (broken) return false;
                try
                {
                    using var play = new AndroidJavaClass(Bridge);
                    return play.CallStatic<bool>("isAvailable");
                }
                catch (System.Exception e) { return Fail(e); }
            }
        }

        public void Check() => Ask("check");
        public void Begin() => Ask("start");

        void Ask(string what)
        {
            if (broken) return;
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var play = new AndroidJavaClass(Bridge);
                play.CallStatic(what, activity);
            }
            catch (System.Exception e) { Fail(e); }
        }

        bool Fail(System.Exception e)
        {
            Debug.LogWarning("Update check unavailable: " + e.Message);
            broken = true;
            return false;
        }
#else
        public bool Available => false;
        public void Check() { }
        public void Begin() { }
#endif
    }
}
