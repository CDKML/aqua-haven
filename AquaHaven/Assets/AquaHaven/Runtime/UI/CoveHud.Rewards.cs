using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // Every pickup shows its own amount where it was taken (#272), so two coins at once read as two.
    public sealed partial class CoveHud
    {
        const float RewardTime = .8f, RewardRise = 80;
        // Closer than this, a new amount moves up to stay readable.
        static readonly Vector2 RewardRoom = new Vector2(100, 46);
        readonly List<Text> rewards = new List<Text>();
        readonly List<float> rewardTimes = new List<float>();
        float rewardAt = -10;

        // Amounts on screen now (test hook).
        public int RewardsShowing
        {
            get
            {
                int count = 0;
                foreach (var text in rewards) if (text.enabled) count++;
                return count;
            }
        }

        public void Reward(Vector2 p, int amount)
        {
            rewardAt = Time.unscaledTime;
            if (rewards.Count == 0) AddReward(reward);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(safe, view.ToScreen(p), uiCamera, out Vector2 at);
            for (int i = 0; i < rewards.Count; i++)
            {
                if (!rewards[i].enabled) continue;
                var away = rewards[i].rectTransform.anchoredPosition - at;
                if (Mathf.Abs(away.x) >= RewardRoom.x || Mathf.Abs(away.y) >= RewardRoom.y - .5f) continue;
                at.y += away.y + RewardRoom.y;
                // It only moves up, so looking again from the start always ends.
                i = -1;
            }
            int slot = rewards.FindIndex(text => !text.enabled);
            if (slot < 0)
            {
                var copy = Instantiate(reward, reward.transform.parent);
                copy.transform.SetSiblingIndex(reward.transform.GetSiblingIndex());
                slot = rewards.Count;
                AddReward(copy);
            }
            rewardTimes[slot] = rewardAt;
            rewards[slot].enabled = true;
            rewards[slot].text = "+" + amount;
            rewards[slot].rectTransform.anchoredPosition = at;
        }

        void AddReward(Text text)
        {
            text.enabled = false;
            rewards.Add(text);
            rewardTimes.Add(-10);
        }

        void DrawRewards()
        {
            if (rewards.Count == 0) AddReward(reward);
            for (int i = 0; i < rewards.Count; i++)
            {
                if (!rewards[i].enabled) continue;
                rewards[i].enabled = Time.unscaledTime - rewardTimes[i] < RewardTime;
                if (!state.reducedMotion) rewards[i].rectTransform.anchoredPosition += Vector2.up * (Time.unscaledDeltaTime * RewardRise);
            }
            // The purse's coin bounces with the latest one.
            float t = (Time.unscaledTime - rewardAt) / RewardTime;
            coin.localScale = Vector3.one * (state.reducedMotion || t > .4f ? 1 : 1 + .26f * Mathf.Sin(t * 7.85f));
        }
    }
}
