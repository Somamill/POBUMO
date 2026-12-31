package com.somamill.pobumo.widget;

import android.app.PendingIntent;
import android.appwidget.AppWidgetManager;
import android.appwidget.AppWidgetProvider;
import android.content.Context;
import android.content.Intent;
import android.widget.RemoteViews;

/** A generic launch action. Does not inspect or start the game in the receiver. */
public final class PlayWidget extends AppWidgetProvider {
    @Override public void onUpdate(Context context, AppWidgetManager manager, int[] ids) {
        // Resolve the actual merged Unity launcher (Activity or GameActivity).
        Intent launch = context.getPackageManager().getLaunchIntentForPackage(context.getPackageName());
        PendingIntent open = null;
        if (launch != null) {
            launch.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_CLEAR_TOP
                    | Intent.FLAG_ACTIVITY_SINGLE_TOP);
            open = PendingIntent.getActivity(context, 0, launch,
                    PendingIntent.FLAG_UPDATE_CURRENT | PendingIntent.FLAG_IMMUTABLE);
        }
        for (int id : ids) {
            RemoteViews card = new RemoteViews(context.getPackageName(), R.layout.pobumo_play_widget);
            card.setBoolean(R.id.pobumo_play, "setEnabled", launch != null);
            card.setOnClickPendingIntent(R.id.pobumo_play, open);
            manager.updateAppWidget(id, card);
        }
    }
}
