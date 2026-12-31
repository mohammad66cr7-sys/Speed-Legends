package com.speedlegends.game;

/** Lightweight catalogue: distinct handling and tuning profiles for the ten garage cars. */
public final class CarCatalog {
    private CarCatalog() {}
    public static final class Car {
        public final String name;
        public final int color;
        public final float acceleration, topSpeed, handling, nitro;
        Car(String n, int c, float a, float t, float h, float nx) {
            name=n; color=c; acceleration=a; topSpeed=t; handling=h; nitro=nx;
        }
    }
    public static final Car[] CARS = {
        new Car("Apex S",       0xffe53935, 1.00f, 1.00f, 1.00f, 1.00f),
        new Car("Vortex GT",    0xff1565c0, 0.94f, 1.10f, 0.92f, 1.05f),
        new Car("Falcon R",     0xfff9a825, 1.08f, 0.96f, 1.08f, 0.96f),
        new Car("Nightfall",    0xff424242, 0.98f, 1.06f, 0.96f, 1.10f),
        new Car("Tempest",      0xff00897b, 1.04f, 1.02f, 1.12f, 0.98f),
        new Car("Striker X",    0xff8e24aa, 1.12f, 0.99f, 0.94f, 1.02f),
        new Car("Monarch",      0xffeeeeee, 0.96f, 1.08f, 1.02f, 1.08f),
        new Car("Blaze",        0xffef6c00, 1.10f, 1.04f, 0.98f, 0.94f),
        new Car("Phantom",      0xff263238, 0.92f, 1.14f, 0.90f, 1.12f),
        new Car("Zenith",       0xffc0ca33, 1.06f, 1.07f, 1.06f, 1.04f)
    };
}
