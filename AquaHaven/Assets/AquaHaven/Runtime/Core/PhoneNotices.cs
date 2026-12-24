using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using Unity.Notifications.Android;
#endif

namespace AquaHaven
{
    // The one message the game can leave on the phone (#366). Tests use their own.
    public interface INotices
    {
        // Asks for permission where the phone wants it, once; a no is final.
        void Ask();
        // Replaces the message planned before.
        void Plan(string channel, string title, string text, long seconds);
        // Takes back the planned message, or the one already on show.
        void Cancel();
    }

    // Planned on the phone itself, so it needs no server and works offline. The phone picks the exact moment, which spares
    // the exact alarm permission, and shows nothing while the game is on screen. Restarting the phone drops the message
    // until the game is opened again. Does nothing in the Editor.
    public sealed class PhoneNotices : INotices
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        // The icon is drawn by the editor's NoticeIcon.
        const string Channel = "research", Icon = "notice_fish";
        const int Id = 366;
        static readonly Color Gold = new Color(.95f, .6f, .2f);
        bool broken;

        public void Ask() => Try(() =>
        {
            if (AndroidNotificationCenter.UserPermissionToPost == PermissionStatus.NotRequested) new PermissionRequest();
        });

        public void Plan(string channel, string title, string text, long seconds) => Try(() =>
        {
            // The name shows in the phone's own settings, so it follows the language.
            AndroidNotificationCenter.RegisterNotificationChannel(
                new AndroidNotificationChannel(Channel, channel, channel, Importance.Default));
            AndroidNotificationCenter.CancelNotification(Id);
            var notice = new AndroidNotification(title, text, System.DateTime.Now.AddSeconds(seconds))
            {
                SmallIcon = Icon, Color = Gold, ShouldAutoCancel = true, ShowInForeground = false,
            };
            AndroidNotificationCenter.SendNotificationWithExplicitID(notice, Channel, Id);
        });

        public void Cancel() => Try(() => AndroidNotificationCenter.CancelNotification(Id));

        // A phone that refuses must never stop the game.
        void Try(System.Action what)
        {
            if (broken) return;
            try { what(); }
            catch (System.Exception e)
            {
                Debug.LogWarning("Notifications unavailable: " + e.Message);
                broken = true;
            }
        }
#else
        public void Ask() { }
        public void Plan(string channel, string title, string text, long seconds) { }
        public void Cancel() { }
#endif
    }
}
