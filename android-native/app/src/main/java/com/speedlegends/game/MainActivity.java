package com.speedlegends.game;

import android.app.Activity;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.graphics.Color;
import android.graphics.Typeface;
import android.graphics.drawable.GradientDrawable;
import android.hardware.Sensor;
import android.hardware.SensorEvent;
import android.hardware.SensorEventListener;
import android.hardware.SensorManager;
import android.view.Gravity;
import android.view.MotionEvent;
import android.view.View;
import android.widget.Button;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.TextView;
import android.media.AudioManager;
import android.media.ToneGenerator;

public class MainActivity extends Activity implements SensorEventListener {
    private SensorManager sensorManager;
    private Sensor accelerometer;
    private float tiltFiltered=0f;
    private boolean tiltEnabled=false;
    private Button tiltButton;
    private RacingView game;
    private FrameLayout root;
    private LinearLayout overlay;
    private TextView title, carName;
    private int selectedCar=0;
    private final GameSession session=new GameSession();
    private final Handler handler=new Handler(Looper.getMainLooper());
    private TextView raceInfo, speedInfo, nitroInfo;
    private ToneGenerator tones;
    private int lastCountdown=-1;
    private int nextCheckpoint=0;
    private boolean currentRace=false;
    private long raceStartMs=0;
    private long pausedAtMs=0;
    private long totalPausedMs=0;
    private final Runnable raceTicker=new Runnable(){ public void run(){ updateRace(); if(session.mode()==GameSession.Mode.COUNTDOWN||session.mode()==GameSession.Mode.RACE) handler.postDelayed(this,100); }};
    private final Runnable hudTicker=new Runnable(){ public void run(){ if(game!=null && speedInfo!=null){ speedInfo.setText((game.getSpeed()<0?"R ":"")+((int)Math.abs(game.getSpeed()))+" KM/H"); if(nitroInfo!=null) nitroInfo.setText("NITRO  "+(int)(game.getNitroRemaining()/2.4f*100f)+"%"); } if(session.mode()==GameSession.Mode.FREE_DRIVE || session.mode()==GameSession.Mode.COUNTDOWN || session.mode()==GameSession.Mode.RACE) handler.postDelayed(this,150); }};

    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        getWindow().getDecorView().setSystemUiVisibility(
            View.SYSTEM_UI_FLAG_FULLSCREEN | View.SYSTEM_UI_FLAG_HIDE_NAVIGATION |
            View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY | View.SYSTEM_UI_FLAG_LAYOUT_STABLE |
            View.SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION | View.SYSTEM_UI_FLAG_LAYOUT_FULLSCREEN);
        try { tones=new ToneGenerator(AudioManager.STREAM_MUSIC,55); } catch(Exception ignored) { tones=null; }
        sensorManager=(SensorManager)getSystemService(SENSOR_SERVICE);
        if(sensorManager!=null) accelerometer=sensorManager.getDefaultSensor(Sensor.TYPE_ACCELEROMETER);
        root=new FrameLayout(this);
        game=new RacingView(this);
        root.addView(game);
        addDrivingHud();
        showMainMenu();
        setContentView(root);
        game.setPaused(true);
    }

    private TextView label(String text,int size) {
        TextView t=new TextView(this);
        t.setText(text); t.setTextColor(Color.WHITE); t.setTextSize(size);
        t.setGravity(Gravity.CENTER); t.setTypeface(Typeface.DEFAULT,Typeface.BOLD);
        return t;
    }
    private Button button(String text,Runnable action) {
        Button b=new Button(this);
        b.setText(text);
        b.setTextSize(14);
        b.setTextColor(Color.WHITE);
        b.setAllCaps(false);
        b.setPadding(16,8,16,8);
        GradientDrawable skin=new GradientDrawable(GradientDrawable.Orientation.LEFT_RIGHT,new int[]{0xff182b40,0xff263d55});
        skin.setCornerRadius(18f); skin.setStroke(1,0xffa98749); b.setBackground(skin); b.setElevation(5f);
        b.setOnClickListener(v->action.run());
        return b;
    }
    private void showOverlay(String heading) {
        if(overlay!=null) root.removeView(overlay);
        overlay=new LinearLayout(this);
        overlay.setOrientation(LinearLayout.VERTICAL);
        overlay.setGravity(Gravity.CENTER);
        overlay.setPadding(28,12,28,12);
        GradientDrawable panel=new GradientDrawable(GradientDrawable.Orientation.TL_BR,new int[]{0xf20a1726,0xf20b2638,0xf20a1420});
        panel.setCornerRadius(26f); panel.setStroke(2,0xffb68a3a); overlay.setBackground(panel);
        TextView h=label(heading,25);
        overlay.addView(h,new LinearLayout.LayoutParams(-1,58));
        FrameLayout.LayoutParams p=new FrameLayout.LayoutParams(-1,-1,Gravity.CENTER);
        p.setMargins(24,18,24,18); root.addView(overlay,p);
    }
    private void addMenuButton(String text,Runnable action) {
        Button b=button(text,action);
        LinearLayout.LayoutParams p=new LinearLayout.LayoutParams(-1,52);
        p.setMargins(0,5,0,5); overlay.addView(b,p);
    }
    private void showMainMenu() {
        session.returnToMenu(); game.setPaused(true); game.clearControls();
        showOverlay("SPEED LEGENDS");
        TextView subtitle=label("MOUNTAIN RACING  •  ANDROID",12);
        subtitle.setTextColor(0xffd9bd82);
        overlay.addView(subtitle,new LinearLayout.LayoutParams(-1,34));
        TextView selected=label("CURRENT CAR  •  "+CarCatalog.CARS[selectedCar].name,14);
        selected.setTextColor(0xfff0d9a5);
        overlay.addView(selected,new LinearLayout.LayoutParams(-1,38));
        addMenuButton("GARAGE  /  10 CARS",()->showGarage());
        addMenuButton("FREE DRIVE",()->startFreeDrive());
        addMenuButton("RACE 1  •  BEGINNER",()->startRace(0));
        addMenuButton("RACE 2  •  ADVANCED",()->startRace(1));
        addMenuButton("RACE 3  •  EXPERT",()->startRace(2));
    }
    private void showGarage() {
        session.openGarage();
        showOverlay("GARAGE");
        TextView counter=label("CAR  "+(selectedCar+1)+"  /  "+CarCatalog.CARS.length,12);
        counter.setTextColor(0xffd9bd82);
        overlay.addView(counter,new LinearLayout.LayoutParams(-1,28));
        carName=label("",21);
        carName.setTextColor(0xffffe3a1);
        overlay.addView(carName,new LinearLayout.LayoutParams(-1,54));
        refreshCarName();
        TextView hint=label("CHOOSE A CAR FOR YOUR NEXT DRIVE",11);
        hint.setTextColor(0xffaebbc8);
        overlay.addView(hint,new LinearLayout.LayoutParams(-1,30));
        LinearLayout row=new LinearLayout(this);
        row.setGravity(Gravity.CENTER);
        row.addView(button("‹  PREVIOUS",()->changeCar(-1)),new LinearLayout.LayoutParams(0,54,1));
        row.addView(button("NEXT  ›",()->changeCar(1)),new LinearLayout.LayoutParams(0,54,1));
        overlay.addView(row,new LinearLayout.LayoutParams(-1,58));
        addMenuButton("CONFIRM CAR",()->{game.selectCar(selectedCar);showMainMenu();});
        addMenuButton("BACK TO MENU",()->showMainMenu());
    }
    private void changeCar(int delta) {
        selectedCar=(selectedCar+delta+CarCatalog.CARS.length)%CarCatalog.CARS.length;
        session.selectCar(selectedCar); refreshCarName();
        game.selectCar(selectedCar);
    }
    private void refreshCarName() {
        if(carName!=null) carName.setText(CarCatalog.CARS[selectedCar].name);
        if(overlay!=null && overlay.getChildCount()>1 && overlay.getChildAt(1) instanceof TextView) {
            TextView counter=(TextView)overlay.getChildAt(1);
            if(counter.getText().toString().startsWith("CAR"))
                counter.setText("CAR  "+(selectedCar+1)+"  /  "+CarCatalog.CARS.length);
        }
    }
    private void startFreeDrive() {
        handler.removeCallbacks(raceTicker); currentRace=false; session.startFreeDrive(); game.resetRun(); game.selectCar(selectedCar); game.setPaused(false);
        if(raceInfo!=null) raceInfo.setText("FREE DRIVE");
        handler.removeCallbacks(hudTicker);
        handler.post(hudTicker);
        if(overlay!=null){root.removeView(overlay);overlay=null;}
    }
    private void startRace(int index) {
        handler.removeCallbacks(raceTicker); currentRace=true; session.startRace(index,System.currentTimeMillis());
        nextCheckpoint=0; raceStartMs=0; pausedAtMs=0; totalPausedMs=0; game.resetRun(); game.setRaceIndex(index); game.selectCar(selectedCar); game.setPaused(true);
        if(raceInfo!=null) raceInfo.setText("3");
        lastCountdown=-1;
        handler.removeCallbacks(hudTicker);
        handler.post(hudTicker);
        handler.post(raceTicker);
        if(overlay!=null){root.removeView(overlay);overlay=null;}
    }
    private void addDrivingHud() {
        raceInfo=label("READY",18); raceInfo.setBackgroundColor(0x99000000);
        speedInfo=label("0 KM/H",16); speedInfo.setBackgroundColor(0x99000000);
        FrameLayout.LayoutParams si=new FrameLayout.LayoutParams(150,42,Gravity.TOP|Gravity.LEFT); si.topMargin=52; si.leftMargin=8; root.addView(speedInfo,si);
        nitroInfo=label("NITRO  100%",13); nitroInfo.setBackgroundColor(0x99000000);
        FrameLayout.LayoutParams ni=new FrameLayout.LayoutParams(150,34,Gravity.TOP|Gravity.LEFT); ni.topMargin=98; ni.leftMargin=8; root.addView(nitroInfo,ni);
        FrameLayout.LayoutParams ri=new FrameLayout.LayoutParams(260,48,Gravity.TOP|Gravity.CENTER_HORIZONTAL); ri.topMargin=4; root.addView(raceInfo,ri);
        LinearLayout left=new LinearLayout(this);
        left.addView(holdButton("◀",RacingView.LEFT));
        left.addView(holdButton("▶",RacingView.RIGHT));
        FrameLayout.LayoutParams lp=new FrameLayout.LayoutParams(-2,68,Gravity.BOTTOM|Gravity.LEFT);
        lp.leftMargin=12;lp.bottomMargin=12;root.addView(left,lp);
        LinearLayout right=new LinearLayout(this);
        right.addView(holdButton("BRAKE",RacingView.BRAKE));
        right.addView(holdButton("GAS",RacingView.GAS));
        right.addView(holdButton("REVERSE",RacingView.REVERSE));
        right.addView(holdButton("NITRO",RacingView.NITRO));
        FrameLayout.LayoutParams rp=new FrameLayout.LayoutParams(-2,68,Gravity.BOTTOM|Gravity.RIGHT);
        rp.rightMargin=12;rp.bottomMargin=12;root.addView(right,rp);
        tiltButton=button("STEERING: TOUCH",()->{
            tiltEnabled=!tiltEnabled;
            tiltFiltered=0f;
            game.setTiltInput(0f);
            tiltButton.setText(tiltEnabled?"STEERING: TILT":"STEERING: TOUCH");
        });
        FrameLayout.LayoutParams tp=new FrameLayout.LayoutParams(-2,44,Gravity.TOP|Gravity.LEFT);
        tp.topMargin=140;tp.leftMargin=8;root.addView(tiltButton,tp);
        Button camera=button("CAMERA",()->game.nextCamera());
        FrameLayout.LayoutParams cp=new FrameLayout.LayoutParams(-2,48,Gravity.TOP|Gravity.RIGHT);
        cp.topMargin=50;root.addView(camera,cp);
        Button menu=button("PAUSE / MENU",()->{game.setPaused(true);showPauseMenu();});
        FrameLayout.LayoutParams mp=new FrameLayout.LayoutParams(-2,48,Gravity.TOP|Gravity.CENTER_HORIZONTAL);
        mp.topMargin=52;root.addView(menu,mp);
    }
    private Button holdButton(String text,int control) {
        Button b=new Button(this);
        b.setText(text);
        b.setTextSize(11);
        b.setTextColor(Color.WHITE);
        b.setAllCaps(false);
        b.setPadding(6,4,6,4);
        b.setMinWidth(64);
        GradientDrawable skin=new GradientDrawable(GradientDrawable.Orientation.TOP_BOTTOM,new int[]{0xff1e4058,0xff102436});
        skin.setCornerRadius(16f); skin.setStroke(1,0xff7c8d9c); b.setBackground(skin); b.setElevation(4f);
        b.setOnTouchListener((v,e)->{
            int action=e.getActionMasked();
            if(action==MotionEvent.ACTION_DOWN || action==MotionEvent.ACTION_POINTER_DOWN)
                game.setControl(control,1f);
            else if(action==MotionEvent.ACTION_UP || action==MotionEvent.ACTION_POINTER_UP ||
                    action==MotionEvent.ACTION_CANCEL)
                game.setControl(control,0f);
            return true;
        });
        return b;
    }
    private void showPauseMenu() {
        session.pause(); game.clearControls(); game.setTiltInput(0f); tiltFiltered=0f; if(currentRace && raceStartMs>0) pausedAtMs=System.currentTimeMillis(); handler.removeCallbacks(raceTicker);
        showOverlay("PAUSED");
        addMenuButton("RESUME",()->{if(overlay!=null)root.removeView(overlay);overlay=null; if(session.mode()==GameSession.Mode.PAUSED) session.resume(currentRace); game.setPaused(session.mode()==GameSession.Mode.COUNTDOWN); if(currentRace && pausedAtMs>0){totalPausedMs+=System.currentTimeMillis()-pausedAtMs;pausedAtMs=0;} if(raceInfo!=null)raceInfo.setText(currentRace?"RACE RESUMED":"FREE DRIVE"); if(currentRace)handler.post(raceTicker);});
        addMenuButton("MAIN MENU",()->showMainMenu());
    }
    private void updateRace() {
        long now=System.currentTimeMillis();
        if(session.mode()==GameSession.Mode.COUNTDOWN) {
            int n=session.countdownNumber(now);
            if(n>0) { raceInfo.setText(String.valueOf(n)); game.setPaused(true); if(lastCountdown!=n){ tone(ToneGenerator.TONE_PROP_BEEP,110); lastCountdown=n; } }
            else { raceInfo.setText("GO!"); game.setPaused(false); if(lastCountdown!=0){raceStartMs=now; tone(ToneGenerator.TONE_PROP_ACK,220);lastCountdown=0;} }
            return;
        }
        if(session.mode()==GameSession.Mode.RACE) {
            float distance=game.getDistance();
            while(nextCheckpoint<10 && distance>=(nextCheckpoint+1)*100f) { session.passCheckpoint(nextCheckpoint%5); nextCheckpoint++; }
            if(session.mode()==GameSession.Mode.RESULTS) {
                game.setPaused(true); handler.removeCallbacks(raceTicker); showResults(Math.max(0,now-raceStartMs-totalPausedMs)); return;
            }
            raceInfo.setText("RACE "+(session.raceIndex()+1)+"   LAP "+Math.min(session.lap(),2)+"/2   CP "+(session.checkpoint()+1)+"/5");
        }
    }
    private void tone(int type,int duration) { if(tones!=null) tones.startTone(type,duration); }
    private void showResults(long elapsed) {
        showOverlay("RACE COMPLETE");
        overlay.addView(label("TIME  "+(elapsed/1000)+" s",20));
        if (session.raceIndex() < GameSession.RACE_COUNT - 1) {
            addMenuButton("NEXT RACE",()->startRace(session.raceIndex()+1));
        } else {
            addMenuButton("FINISH",()->showMainMenu());
        }
        addMenuButton("MAIN MENU",()->showMainMenu());
    }
    @Override public void onSensorChanged(SensorEvent event) {
        if(event.sensor.getType()!=Sensor.TYPE_ACCELEROMETER||game==null)return;
        if(!tiltEnabled){game.setTiltInput(0f);return;}
        float raw=Math.max(-1f,Math.min(1f,-event.values[1]/4.2f));
        tiltFiltered+=(raw-tiltFiltered)*0.12f;
        game.setTiltInput(tiltFiltered);
    }
    @Override public void onAccuracyChanged(Sensor sensor,int accuracy) { }
    @Override protected void onPause() {
        if(sensorManager!=null)sensorManager.unregisterListener(this);
        handler.removeCallbacks(raceTicker); handler.removeCallbacks(hudTicker);
        if(game!=null){ game.clearControls(); game.setTiltInput(0f); } tiltFiltered=0f;
        if(currentRace && raceStartMs>0 && pausedAtMs==0) pausedAtMs=System.currentTimeMillis();
        super.onPause();if(game!=null)game.onPause();
    }
    @Override protected void onDestroy() { if(tones!=null){tones.release();tones=null;} super.onDestroy(); }
    @Override protected void onResume() {
        super.onResume();if(game!=null)game.onResume();
        if(sensorManager!=null&&accelerometer!=null)
            sensorManager.registerListener(this,accelerometer,SensorManager.SENSOR_DELAY_GAME);
        if(session.mode()==GameSession.Mode.RACE && pausedAtMs>0){totalPausedMs+=System.currentTimeMillis()-pausedAtMs;pausedAtMs=0;}
        if(session.mode()==GameSession.Mode.FREE_DRIVE || session.mode()==GameSession.Mode.RACE || session.mode()==GameSession.Mode.COUNTDOWN) handler.post(hudTicker);
        if(session.mode()==GameSession.Mode.RACE || session.mode()==GameSession.Mode.COUNTDOWN) handler.post(raceTicker);
    }
}
