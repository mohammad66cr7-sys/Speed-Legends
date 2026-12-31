# Vehicle Physics Tuning

The arcade controller now smooths throttle and brake input, reduces coasting speed gradually, limits reverse speed, scales steering down at higher speed, applies lateral grip, and uses moderate near-ground downforce.

## Required Unity checks
- Confirm the generated prefab has a Rigidbody and the root BoxCollider.
- Check that the car rests on the road without bouncing or sinking.
- Test forward acceleration and verify speed settles near the configured limit.
- Test braking from speed; reverse should engage only after the car slows almost to a stop.
- Test reverse and verify the reverse speed remains limited.
- Test steering at low and high speed; high-speed steering should feel less sensitive.
- Drive across road edges and barriers; inspect collision response and recovery.
- Test airborne behavior and confirm downforce does not pull the vehicle unnaturally.
- Repeat on a physical Android device and profile frame time.

## Important
The current generated car uses one root BoxCollider rather than four WheelColliders. This is an arcade-style Rigidbody controller, not a full tire/suspension simulation. Suspension, wheel-ground contact, tire friction curves and per-wheel visual steering remain future upgrades. These code changes have not yet been compiled or play-tested in Unity.
