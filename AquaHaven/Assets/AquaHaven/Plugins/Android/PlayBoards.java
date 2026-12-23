package com.cdkgames.aquahaven;

import android.app.Activity;
import android.util.Log;

import com.google.android.gms.games.GamesSignInClient;
import com.google.android.gms.games.PlayGames;
import com.google.android.gms.games.PlayGamesSdk;

import java.util.concurrent.ConcurrentHashMap;

// Google Play Games leaderboards (#300). PlayBoards.cs calls it by name, and only after the player has joined: nothing
// here runs before that, so Google's library stays asleep for everyone else.
public final class PlayBoards {
    private static final String TAG = "PlayBoards";
    // The same numbers as BoardStatus in C#.
    private static final int IDLE = 0, JOINING = 1, READY = 2, FAILED = 3;
    private static final int SHOW_BOARDS = 9004;
    private static volatile int status = IDLE;
    private static boolean started;
    // The last time each board accepted, in milliseconds.
    private static final ConcurrentHashMap<String, Long> accepted = new ConcurrentHashMap<>();

    private PlayBoards() { }

    // ask: the player just tapped Join, so Google may show its own sign-in. Otherwise it only looks, quietly.
    public static void join(final Activity activity, final boolean ask) {
        status = JOINING;
        // Perhaps another profile this time.
        if (ask) accepted.clear();
        activity.runOnUiThread(() -> {
            try {
                if (!started) {
                    PlayGamesSdk.initialize(activity.getApplicationContext());
                    started = true;
                }
                final GamesSignInClient client = PlayGames.getGamesSignInClient(activity);
                client.isAuthenticated().addOnCompleteListener(look -> {
                    if (look.isSuccessful() && look.getResult().isAuthenticated()) status = READY;
                    else if (!ask) status = FAILED;
                    else client.signIn().addOnCompleteListener(answer ->
                        status = answer.isSuccessful() && answer.getResult().isAuthenticated() ? READY : FAILED);
                });
            } catch (RuntimeException e) {
                fail("Play Games unavailable", e);
            }
        });
    }

    public static int status() {
        return status;
    }

    public static void send(final Activity activity, final String board, final long milliseconds) {
        activity.runOnUiThread(() -> {
            try {
                PlayGames.getLeaderboardsClient(activity).submitScoreImmediate(board, milliseconds)
                    .addOnSuccessListener(done -> accepted.put(board, milliseconds))
                    .addOnFailureListener(e -> Log.i(TAG, "Time not sent: " + e.getMessage()));
            } catch (RuntimeException e) {
                Log.i(TAG, "Time not sent: " + e.getMessage());
            }
        });
    }

    public static long accepted(String board) {
        Long time = accepted.get(board);
        return time == null ? 0 : time;
    }

    public static void open(final Activity activity) {
        activity.runOnUiThread(() -> {
            try {
                PlayGames.getLeaderboardsClient(activity).getAllLeaderboardsIntent()
                    // Google needs the ForResult form to know which game asks.
                    .addOnSuccessListener(intent -> activity.startActivityForResult(intent, SHOW_BOARDS))
                    .addOnFailureListener(e -> fail("Boards did not open", e));
            } catch (RuntimeException e) {
                fail("Boards did not open", e);
            }
        });
    }

    private static void fail(String what, Exception e) {
        Log.i(TAG, what + ": " + e.getMessage());
        status = FAILED;
    }
}
