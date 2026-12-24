using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Exceptions;
using UnityEngine;

namespace AquaHaven
{
    // Unity Leaderboards (#324) with an anonymous sign-in. Leaderboard decides when it runs: only after the player joins.
    // Starting Unity's services does not turn on play data, which has its own answer (UnityTelemetry).
    public sealed class UnityScoreboard : IScoreboard
    {
        // Test builds have it. Play builds wait for the policy, Data safety and content rating (LEADERBOARD_SETUP.md).
        public static readonly bool OpenToPlayers = false;
        // Both: highest score first, the best one is kept, never reset. Test builds have their own table.
        const string Table = "scores", TestTable = "scores_test";
        static string Id => Debug.isDebugBuild ? TestTable : Table;

        public bool Available => !Application.isEditor && (Debug.isDebugBuild || OpenToPlayers);

        public async Task<string> Join()
        {
            if (UnityServices.State != ServicesInitializationState.Initialized) await UnityServices.InitializeAsync();
            var player = AuthenticationService.Instance;
            if (!player.IsSignedIn) await player.SignInAnonymouslyAsync();
            return player.PlayerId;
        }

        public Task Rename(string name) => AuthenticationService.Instance.UpdatePlayerNameAsync(name);

        public Task Send(long score) => LeaderboardsService.Instance.AddPlayerScoreAsync(Id, score);

        public async Task<List<ScoreRow>> Top(int count)
        {
            var page = await LeaderboardsService.Instance.GetScoresAsync(Id, new GetScoresOptions { Limit = count });
            var rows = new List<ScoreRow>();
            foreach (var entry in page.Results) rows.Add(Row(entry));
            return rows;
        }

        public async Task<ScoreRow?> Mine()
        {
            try { return Row(await LeaderboardsService.Instance.GetPlayerScoreAsync(Id)); }
            catch (LeaderboardsException e) when (e.Reason == LeaderboardsExceptionReason.EntryNotFound) { return null; }
        }

        // The service counts from 0.
        static ScoreRow Row(Unity.Services.Leaderboards.Models.LeaderboardEntry entry) =>
            new ScoreRow(entry.Rank + 1, entry.PlayerId, entry.PlayerName, (long)entry.Score);
    }
}
