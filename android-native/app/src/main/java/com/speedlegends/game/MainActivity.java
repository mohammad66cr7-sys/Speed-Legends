package com.speedlegends.game;

import android.app.Activity;
import android.os.Bundle;\nimport android.hardware.Sensor;\nimport android.hardware.SensorEvent;\nimport android.hardware.SensorEventListener;\nimport android.hardware.SensorManager;
import android.graphics.Color;
import android.view.Gravity;
import android.view.MotionEvent;
import android.view.View;
import android.widget.Button;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.TextView;

public class MainActivity extends Activity implements SensorEventListener {\n    private SensorManager sensorManager;\n    private Sensor accelerometer;\n    private float tiltFiltered=0f;
    private RacingView game;
    private TextView title;
    private TextView speed;
    private boolean menuVisible = true;

    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        getWindow().getDecorView().setSystemUiVisibility(
            View.SYSTEM_UI_FLAG_FULLSCREEN | View.SYSTEM_UI_FLAG_HIDE_NAVIGATION |
            View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY | View.SYSTEM_UI_FLAG_LAYOUT_STABLE |
            View.SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION | View.SYSTEM_UI_FLAG_LAYOUT_FULLSCREEN);
        sensorManager=(SensorManager)getSystemService(SENSOR_SERVICE);\n        if(sensorManager!=null) accelerometer=sensorManager.getDefaultSensor(Sensor.TYPE_ACCELEROMETER);\n        FrameLayout root = new FrameLayout(this);
        game = new RacingView(this);
        root.addView(game);
        title = new TextView(this);
        title.setText("SPEED LEGENDS");
        title.setTextColor(Color.WHITE);
        title.setTextSize(26);
        title.setGravity(Gravity.CENTER);
        title.setBackgroundColor(0x99000000);
        FrameLayout.LayoutParams tp = new FrameLayout.LayoutParams(-1, 64, Gravity.TOP);
        root.addView(title, tp);

        speed = new TextView(this);
        speed.setTextColor(Color.WHITE);
        speed.setTextSize(16);
        speed.setText("0 KM/H");
        speed.setPadding(18, 10, 18, 10);
        speed.setBackgroundColor(0x99000000);
        FrameLayout.LayoutParams sp = new FrameLayout.LayoutParams(-2, -2, Gravity.TOP | Gravity.LEFT);
        sp.topMargin = 72;
        root.addView(speed, sp);

        LinearLayout left = new LinearLayout(this);
        left.setOrientation(LinearLayout.HORIZONTAL);
        addHoldButton(left, "◀", RacingView.LEFT);
        addHoldButton(left, "▶", RacingView.RIGHT);
        FrameLayout.LayoutParams lp = new FrameLayout.LayoutParams(-2, 76, Gravity.BOTTOM | Gravity.LEFT);
        lp.leftMargin = 16; lp.bottomMargin = 14;
        root.addView(left, lp);

        LinearLayout right = new LinearLayout(this);
        right.setOrientation(LinearLayout.HORIZONTAL);
        addHoldButton(right, "BRAKE", RacingView.BRAKE);
        addHoldButton(right, "GAS", RacingView.GAS);
        addHoldButton(right, "NITRO", RacingView.NITRO);
        FrameLayout.LayoutParams rp = new FrameLayout.LayoutParams(-2, 76, Gravity.BOTTOM | Gravity.RIGHT);
        rp.rightMargin = 16; rp.bottomMargin = 14;
        root.addView(right, rp);

        Button camera = new Button(this);
        camera.setText("CAMERA");
        camera.setOnClickListener(v -> game.nextCamera());
        FrameLayout.LayoutParams cp = new FrameLayout.LayoutParams(-2, 54, Gravity.TOP | Gravity.RIGHT);
        cp.topMargin = 70; cp.rightMargin = 12;
        root.addView(camera, cp);

        Button menu = new Button(this);
        menu.setText("MENU / START");
        menu.setOnClickListener(v -> {
            menuVisible = !menuVisible;
            game.setPaused(menuVisible);
            title.setText(menuVisible ? "SPEED LEGENDS  •  TAP MENU / START TO DRIVE" : "SPEED LEGENDS");
        });
        FrameLayout.LayoutParams mp = new FrameLayout.LayoutParams(-2, 54, Gravity.TOP | Gravity.CENTER_HORIZONTAL);
        mp.topMargin = 70;
        root.addView(menu, mp);
        setContentView(root);
        game.setPaused(true);
    }

    private void addHoldButton(LinearLayout row, String text, int control) {
        Button b = new Button(this);
        b.setText(text);
        b.setTextSize(12);
        b.setOnTouchListener((v, e) -> {
            if (e.getAction() == MotionEvent.ACTION_DOWN) game.setControl(control, 1f);
            if (e.getAction() == MotionEvent.ACTION_UP || e.getAction() == MotionEvent.ACTION_CANCEL) game.setControl(control, 0f);
            return true;
        });
        row.addView(b, new LinearLayout.LayoutParams(94, -1));
    }

    @Override protected void onPause() { super.onPause(); if (game != null) game.onPause(); }
    @Override protected void onResume() { super.onResume(); if (game != null) game.onResume(); }
}
