package com.cdkgames.aquahaven;

import android.app.Activity;
import android.content.Intent;
import android.net.Uri;
import android.util.Log;

import com.google.android.play.core.appupdate.AppUpdateInfo;
import com.google.android.play.core.appupdate.AppUpdateManager;
import com.google.android.play.core.appupdate.AppUpdateManagerFactory;
import com.google.android.play.core.appupdate.AppUpdateOptions;
import com.google.android.play.core.install.model.AppUpdateType;
import com.google.android.play.core.install.model.UpdateAvailability;

// Asks Google Play whether a newer version is out, and opens Google's own update screen (#291).
// PlayUpdates.cs calls it by name. A copy that did not come from Google Play is simply never told of an update.
public final class PlayUpdate {
    private static final String TAG = "PlayUpdate";
    private static volatile AppUpdateInfo found;

    private PlayUpdate() { }

    public static void check(final Activity activity) {
        activity.runOnUiThread(() -> {
            try {
                AppUpdateManagerFactory.create(activity.getApplicationContext()).getAppUpdateInfo()
                    .addOnSuccessListener(info -> {
                        int state = info.updateAvailability();
                        // An update the player left halfway can be picked up again too.
                        boolean waiting = state == UpdateAvailability.UPDATE_AVAILABLE
                            || state == UpdateAvailability.DEVELOPER_TRIGGERED_UPDATE_IN_PROGRESS;
                        found = waiting && info.isUpdateTypeAllowed(AppUpdateType.IMMEDIATE) ? info : null;
                    })
                    .addOnFailureListener(e -> Log.i(TAG, "No update information: " + e.getMessage()));
            } catch (RuntimeException e) {
                Log.i(TAG, "Updates unavailable: " + e.getMessage());
            }
        });
    }

    public static boolean isAvailable() {
        return found != null;
    }

    public static void start(final Activity activity) {
        final AppUpdateInfo info = found;
        // Each answer from Google Play can start one update only.
        found = null;
        if (info == null) return;
        activity.runOnUiThread(() -> {
            try {
                AppUpdateManager manager = AppUpdateManagerFactory.create(activity.getApplicationContext());
                manager.startUpdateFlow(info, activity, AppUpdateOptions.defaultOptions(AppUpdateType.IMMEDIATE))
                    .addOnFailureListener(e -> openStore(activity));
            } catch (RuntimeException e) {
                openStore(activity);
            }
        });
    }

    // Google's update screen would not open: the game's page in the store has the same button.
    private static void openStore(Activity activity) {
        try {
            activity.startActivity(new Intent(Intent.ACTION_VIEW,
                Uri.parse("market://details?id=" + activity.getPackageName())));
        } catch (RuntimeException e) {
            Log.i(TAG, "Google Play did not open: " + e.getMessage());
        }
    }
}
