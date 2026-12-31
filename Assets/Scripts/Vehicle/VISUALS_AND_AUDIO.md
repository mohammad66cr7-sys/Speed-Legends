# Visual effects, audio hooks and mobile profile

The generated vehicle prefab includes nitro exhaust particles and a rear glow while boost is active. Optional engine and nitro audio loop slots are available; assign properly licensed clips in the prefab Inspector. No audio assets are bundled yet.

The generated scene includes a mobile profile targeting 60 FPS, disabling VSync by default, and applying conservative shadow and LOD settings.

## Validation
These are source-level additions. Particle placement, shader appearance, audio balance and frame pacing still require Unity Editor and physical Android testing. If performance is unstable on a low-end device, lower the target frame rate to 30, disable anti-aliasing and reduce shadow distance.
