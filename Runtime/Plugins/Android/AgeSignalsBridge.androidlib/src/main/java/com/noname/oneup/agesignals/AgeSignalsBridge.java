package com.noname.oneup.agesignals;

import android.app.Activity;

import com.google.android.play.agesignals.AgeSignalsManager;
import com.google.android.play.agesignals.AgeSignalsManagerFactory;
import com.google.android.play.agesignals.AgeSignalsRequest;
import com.google.android.play.agesignals.model.AgeSignalsVerificationStatus;
import com.unity3d.player.UnityPlayer;

import org.json.JSONException;
import org.json.JSONObject;

import java.util.Date;

public final class AgeSignalsBridge {

    private AgeSignalsBridge() {
    }

    public static void checkAgeSignals(String gameObject, String successMethod, String errorMethod) {
        Activity activity = UnityPlayer.currentActivity;
        if (activity == null) {
            sendError(gameObject, errorMethod, "NO_ACTIVITY", "Unity activity unavailable");
            return;
        }

        AgeSignalsManager manager = AgeSignalsManagerFactory.create(activity.getApplicationContext());
        manager.checkAgeSignals(AgeSignalsRequest.builder().build())
                .addOnSuccessListener(result -> {
                    try {
                        JSONObject json = new JSONObject();
                        json.put("status", statusName(result.userStatus()));
                        putNullable(json, "ageLower", result.ageLower());
                        putNullable(json, "ageUpper", result.ageUpper());
                        putNullable(json, "installId", result.installId());
                        Date approval = result.mostRecentApprovalDate();
                        putNullable(json, "mostRecentApprovalEpochMs", approval != null ? approval.getTime() : null);
                        UnityPlayer.UnitySendMessage(gameObject, successMethod, json.toString());
                    } catch (JSONException error) {
                        sendError(gameObject, errorMethod, error.getClass().getSimpleName(), "Age Signals result unreadable");
                    }
                })
                .addOnFailureListener(error -> sendError(
                        gameObject,
                        errorMethod,
                        error.getClass().getSimpleName(),
                        error.getMessage() != null ? error.getMessage() : "Age Signals request failed"));
    }

    private static String statusName(Integer status) {
        if (status == null) {
            return "NULL_OR_NOT_APPLICABLE";
        }
        switch (status) {
            case AgeSignalsVerificationStatus.VERIFIED:
                return "VERIFIED";
            case AgeSignalsVerificationStatus.DECLARED:
                return "DECLARED";
            case AgeSignalsVerificationStatus.SUPERVISED:
                return "SUPERVISED";
            case AgeSignalsVerificationStatus.SUPERVISED_APPROVAL_PENDING:
                return "PENDING";
            case AgeSignalsVerificationStatus.SUPERVISED_APPROVAL_DENIED:
                return "DENIED";
            case AgeSignalsVerificationStatus.UNKNOWN:
                return "UNKNOWN";
            default:
                return "NULL_OR_NOT_APPLICABLE";
        }
    }

    private static void putNullable(JSONObject json, String key, Object value) throws JSONException {
        json.put(key, value != null ? value : JSONObject.NULL);
    }

    private static void sendError(String gameObject, String method, String code, String message) {
        JSONObject json = new JSONObject();
        try {
            json.put("code", code);
            json.put("message", message);
        } catch (JSONException ignored) {
        }
        UnityPlayer.UnitySendMessage(gameObject, method, json.toString());
    }
}
