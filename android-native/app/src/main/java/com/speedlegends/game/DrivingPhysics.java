package com.speedlegends.game;

/** Frame-rate independent arcade driving model with steering smoothing and nitro. */
public final class DrivingPhysics {
    public float speedKmh;
    public float lateralPosition;
    public float steering;
    public float heading;
    private float nitroRemaining = 2.4f;

    public void reset() {
        speedKmh=0; lateralPosition=0; steering=0; heading=0; nitroRemaining=2.4f;
    }

    public void update(float dt, float steerInput, float throttle, float brake,
                       float reverse, boolean nitroPressed, CarCatalog.Car car) {
        if (car==null) return;
        dt=clamp(dt,0.001f,0.05f);
        steerInput=clamp(steerInput,-1f,1f);
        throttle=clamp(throttle,0f,1f);
        brake=clamp(brake,0f,1f);
        reverse=clamp(reverse,0f,1f);
        float steerRate=1f-(float)Math.exp(-dt*8.5f*car.handling);
        steering += (steerInput-steering)*steerRate;

        float nitroCapacity=2.4f*car.nitro;
        nitroRemaining=Math.min(nitroRemaining,nitroCapacity);
        boolean boosting=nitroPressed && nitroRemaining>0f;
        if (boosting) nitroRemaining=Math.max(0f,nitroRemaining-dt);
        else nitroRemaining=Math.min(nitroCapacity,nitroRemaining+dt*0.32f);

        float max=145f*car.topSpeed+(boosting?34f:0f);
        float accel=throttle*(38f*car.acceleration)+(boosting?28f:0f);
        float reverseAccel=reverse*24f*car.acceleration;
        float drag=5.5f+Math.abs(speedKmh)*0.055f;
        float signedDrag=speedKmh>0.1f?drag:(speedKmh< -0.1f?-drag:0f);
        if (brake > 0f) {
            if (speedKmh > 0.8f) speedKmh = Math.max(0f,speedKmh-brake*105f*dt);
            else if (speedKmh < -0.8f) speedKmh = Math.min(0f,speedKmh+brake*105f*dt);
        } else if (reverse > 0f) {
            if (speedKmh > 0.8f) speedKmh=Math.max(0f,speedKmh-105f*dt);
            else speedKmh=Math.max(-32f,speedKmh+(reverseAccel+ (speedKmh<0?drag:-drag))*dt);
        } else {
            speedKmh += (accel-signedDrag)*dt;
        }
        speedKmh=clamp(speedKmh,-32f,max);

        float speedFactor=0.22f+Math.abs(speedKmh)/145f;
        lateralPosition += steering*speedFactor*dt*5.2f;
        lateralPosition=clamp(lateralPosition,-5.7f,5.7f);
        heading += steering*speedFactor*dt*0.72f;
        heading=clamp(heading,-0.72f,0.72f);
        if (Math.abs(steering)<0.04f) heading*=Math.max(0f,1f-dt*1.4f);
    }

    public boolean isNitroActive(boolean pressed) {
        return pressed && nitroRemaining>0f;
    }
    public float nitroRemaining() { return nitroRemaining; }
    private static float clamp(float v,float lo,float hi) { return Math.max(lo,Math.min(hi,v)); }
}
