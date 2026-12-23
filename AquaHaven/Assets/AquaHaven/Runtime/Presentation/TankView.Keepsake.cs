using UnityEngine;

namespace AquaHaven
{
    // The keepsake from the daily shell (#254): it stands on the seabed behind the fish and coins. Only for show.
    public sealed partial class TankView
    {
        [Tooltip("Daily shell: closed, half open, open")]
        [SerializeField] Sprite[] shells;
        [Tooltip("In the order of DailyShell.Names")]
        [SerializeField] Sprite[] keepsakes;
        const float KeepsakeX = 3.1f, KeepsakeY = -3.05f, KeepsakeSize = 1.15f;
        SpriteRenderer keepsakeView;

        // The keepsake on show, or DailyShell.None.
        public int Keepsake { get; set; } = DailyShell.None;
        public Sprite Shell(int pose) => shells[pose];
        public Sprite KeepsakeSprite(int index) => keepsakes[index];

        void DrawKeepsake()
        {
            bool shows = Keepsake >= 0 && Keepsake < keepsakes.Length;
            if (!keepsakeView)
            {
                if (!shows) return;
                keepsakeView = new GameObject("Keepsake").AddComponent<SpriteRenderer>();
                keepsakeView.transform.SetParent(transform, false);
                keepsakeView.sortingLayerID = background.sortingLayerID;
                keepsakeView.sortingOrder = PlantOrder + 1;
            }
            keepsakeView.enabled = shows;
            if (!shows) return;
            keepsakeView.sprite = keepsakes[Keepsake];
            var at = World(new Vector2(KeepsakeX, KeepsakeY));
            at.z = 0;
            keepsakeView.transform.position = at;
            keepsakeView.transform.localScale = Vector3.one * (KeepsakeSize / keepsakeView.sprite.bounds.size.y);
        }
    }
}
