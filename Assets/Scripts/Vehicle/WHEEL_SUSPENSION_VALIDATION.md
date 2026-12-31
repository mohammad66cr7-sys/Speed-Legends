# Wheel Collider and Suspension Upgrade

## Generated vehicle setup
The mountain scene builder now creates four WheelColliders (front-left, front-right, rear-left, rear-right) with:
- Configured wheel radius and suspension travel.
- Spring and damper settings.
- Separate forward and sideways friction curves.
- Front-wheel steering and four-wheel motor/brake torque.
- Visual wheel pose synchronization through WheelCollider.GetWorldPose.

The controller retains its Rigidbody arcade fallback when a complete four-wheel setup is not assigned.

## Regeneration
After the updated scripts are in the Unity project:
1. Open the project in the pinned Unity 2022.3 LTS version.
2. Run Speed Legends → Build Mountain Drive Scene.
3. Run Speed Legends → Build 10 Car Garage.
4. Run Speed Legends → Install Main Menu and Garage UI.
5. Run Speed Legends → Install Race Event.
6. Enter Play mode and inspect the generated car prefab.

## Validation checklist
- Verify all four wheel colliders are assigned in the ArcadeVehicleController inspector.
- Verify all four wheel visual transforms are assigned in matching order.
- Check that the chassis settles on the road and does not float, sink, or bounce continuously.
- Check wheel contact over slopes and road edges.
- Test steering and confirm front wheels visibly turn.
- Test acceleration, braking, reverse and nitro.
- Confirm wheels rotate and follow suspension travel without separating from the body.
- Inspect collisions with barriers and rocks.
- Profile CPU and physics performance on a real Android phone.

## Limitations and status
This is a first-pass WheelCollider suspension setup, not a finished simulation. Spring, damper, friction, torque and wheel alignment values require play-mode tuning. No Unity compilation, play-mode test, Android profiling or APK build has been performed in this change.
