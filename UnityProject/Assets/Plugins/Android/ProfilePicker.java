package com.koffi.valley;

import android.app.Activity;
import android.app.Fragment;
import android.content.Intent;
import android.net.Uri;
import java.io.*;
import java.nio.ByteBuffer;
import java.nio.charset.StandardCharsets;

public final class ProfilePicker extends Fragment {
    private static volatile String result;
    private String data;

    public static String take() {
        String value = result;
        if (value != null) result = null;
        return value;
    }

    public static void open(Activity activity, String payload) {
        result = null;
        activity.runOnUiThread(() -> {
            try {
                ProfilePicker picker = new ProfilePicker();
                picker.data = payload;
                activity.getFragmentManager().beginTransaction().add(picker, "valleyFiles").commitNow();
                Intent intent = new Intent(payload.isEmpty() ? Intent.ACTION_OPEN_DOCUMENT : Intent.ACTION_CREATE_DOCUMENT);
                intent.addCategory(Intent.CATEGORY_OPENABLE);
                intent.setType(payload.isEmpty() ? "*/*" : "application/json");
                if (!payload.isEmpty()) intent.putExtra(Intent.EXTRA_TITLE, "Vallee.json");
                picker.startActivityForResult(intent, 61);
            } catch (RuntimeException e) { result = "error"; }
        });
    }

    @Override public void onActivityResult(int code, int status, Intent intent) {
        Activity activity = getActivity();
        getFragmentManager().beginTransaction().remove(this).commitAllowingStateLoss();
        if (status != Activity.RESULT_OK || intent == null || intent.getData() == null) {
            result = "cancel";
            return;
        }
        Uri uri = intent.getData();
        if (data == null || !"content".equals(uri.getScheme())) { result = "error"; return; }
        new Thread(() -> {
            try {
                if (!data.isEmpty()) {
                    try (OutputStream out = activity.getContentResolver().openOutputStream(uri, "wt")) {
                        out.write(data.getBytes(StandardCharsets.UTF_8));
                    }
                    result = "saved";
                } else {
                    try (InputStream in = activity.getContentResolver().openInputStream(uri)) {
                        byte[] bytes = new byte[65537];
                        int n = 0, read;
                        while (n < bytes.length && (read = in.read(bytes,n,bytes.length-n)) > 0) n += read;
                        result = n == bytes.length ? "error" : "read" +
                            StandardCharsets.UTF_8.newDecoder().decode(ByteBuffer.wrap(bytes,0,n)).toString();
                    }
                }
            } catch (IOException | RuntimeException e) { result = "error"; }
        }).start();
    }
}
