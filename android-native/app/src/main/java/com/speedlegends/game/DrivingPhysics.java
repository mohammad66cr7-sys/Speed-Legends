package com.speedlegends.game;

/** Frame-rate independent arcade driving model with steering smoothing and nitro. */
public final class DrivingPhysics {
    public float speedKmh;
    public float lateralPosition;
    public float steering;
    public float heading;
    private float nitroSeconds;

    public void reset() {
        speedKmh=0; lateralPosition=0; steering=0; heading=0; nitroSeconds=0;
    }

    public void update(float dt, float steerInput, float throttle, float brake,
                       boolean nitroPressed, CarCatalog.Car car) {
        if (car==null) return;
        dt=clamp(dt,0.001f,0.05f);
        steerInput=clamp(steerInput,-1f,1f);
        throttle=clamp(throttle,0f,1f);
        brake=clamp(brake,0f,1f);
        float steerRate=1f-(float)Math.exp(-dt*8.5f*car.handling);
        steering += (steerInput-steering)*steerRate;

        boolean boosting=nitroPressed && nitroSeconds<2.4f;
        if (boosting) nitroSeconds+=dt;
        else nitroSeconds=Math.max(0,nitroSeconds-dt*0.32f);

        float max=145f*car.topSpeed+(boosting?34f:0f);
        float accel=throttle*(38f*car.acceleration)+(boosting?28f:0f);
        float decel=brake*92f;
        float drag=5.5f+speedKmh*0.055f;
        speedKmh += (accel-decel-drag)*dt;
        speedKmh=clamp(speedKmh,0f,max);

        float speedFactor=0.22f+speedKmh/145f;
        lateralPosition += steering*speedFactor*dt*5.2f;
        lateralPosition=clamp(lateralPosition,-5.7f,5.7f);
        heading += steering*speedFactor*dt*0.72f;
        heading=clamp(heading,-0.72f,0.72f);
        if (Math.abs(steering)<0.04f) heading*=Math.max(0f,1f-dt*1.4f);
    }

    public boolean isNitroActive(boolean pressed) {
        return pressed && nitroSeconds>0f && nitroSeconds<2.4f;
    }
    public float nitroRemaining() { return Math.max(0f,2.4f-nitroSeconds); }
    private static float clamp(float v,float lo,float hi) { return Math.max(lo,Math.min(hi,v)); }
}
