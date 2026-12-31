package com.speedlegends.game;

/** Deterministic game-state model shared by menus, free drive and race flow. */
public final class GameSession {
    public enum Mode { MAIN_MENU, GARAGE, FREE_DRIVE, COUNTDOWN, RACE, RESULTS, PAUSED }
    public static final int RACE_COUNT = 3;
    public static final int LAPS_PER_RACE = 2;
    private Mode mode = Mode.MAIN_MENU;
    private int selectedCar = 0, raceIndex = 0, lap = 1, checkpoint = 0;
    private long countdownStarted;
    private float raceProgress;
    private boolean nitroAvailable = true;

    public Mode mode() { return mode; }
    public int selectedCar() { return selectedCar; }
    public CarCatalog.Car car() { return CarCatalog.CARS[selectedCar]; }
    public int raceIndex() { return raceIndex; }
    public int lap() { return lap; }
    public int checkpoint() { return checkpoint; }
    public float progress() { return raceProgress; }
    public boolean nitroAvailable() { return nitroAvailable; }

    public void openGarage() { mode = Mode.GARAGE; }
    public void selectCar(int index) {
        if (index >= 0 && index < CarCatalog.CARS.length) selectedCar = index;
    }
    public void startFreeDrive() { raceProgress=0; mode=Mode.FREE_DRIVE; }
    public void startRace(int index, long nowMs) {
        if (index < 0 || index >= RACE_COUNT) return;
        raceIndex=index; lap=1; checkpoint=0; raceProgress=0;
        nitroAvailable=true; countdownStarted=nowMs; mode=Mode.COUNTDOWN;
    }
    public int countdownNumber(long nowMs) {
        if (mode != Mode.COUNTDOWN) return 0;
        long elapsed=nowMs-countdownStarted;
        if (elapsed >= 3000) { mode=Mode.RACE; return 0; }
        return 3-(int)(elapsed/1000);
    }
    /** Checkpoints must be crossed in order; completing the final checkpoint advances a lap. */
    public boolean passCheckpoint(int index) {
        if (mode != Mode.RACE || index != checkpoint) return false;
        checkpoint++;
        if (checkpoint >= 5) {
            checkpoint=0;
            lap++;
            if (lap > LAPS_PER_RACE) mode=Mode.RESULTS;
        }
        raceProgress=((lap-1)*5f+checkpoint)/(LAPS_PER_RACE*5f);
        return true;
    }
    public void consumeNitro() { nitroAvailable=false; }
    public void restoreNitro() { nitroAvailable=true; }
    public void pause() {
        if (mode==Mode.FREE_DRIVE || mode==Mode.RACE) mode=Mode.PAUSED;
    }
    public void resume(boolean raceWasActive) { mode=raceWasActive?Mode.RACE:Mode.FREE_DRIVE; }
    public void returnToMenu() { mode=Mode.MAIN_MENU; }
    public void nextRace(long nowMs) {
        if (raceIndex+1<RACE_COUNT) startRace(raceIndex+1,nowMs);
        else mode=Mode.MAIN_MENU;
    }
}
