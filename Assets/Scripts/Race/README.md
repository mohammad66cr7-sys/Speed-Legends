# Race event setup

Run these Unity Editor commands in order after opening the project:
1. **Speed Legends → Build Mountain Drive Scene**
2. **Speed Legends → Build 10 Car Garage**
3. **Speed Legends → Install Main Menu and Garage UI**
4. **Speed Legends → Install Race Event**

The race setup adds three AI rivals, three sequential checkpoint triggers, a finish trigger, a countdown/timer controller and a race status display. The main menu includes a RACE entry; selecting it starts free-drive spawning and the race countdown. AI rivals wait until the countdown ends.

## Current limitations / validation
- AI rivals use the current procedural prototype vehicle model and waypoint steering, not advanced racing tactics.
- Checkpoint and finish placement must be reviewed in Unity Scene view and adjusted to the road mesh if needed.
- Positioning, collisions, countdown timing, race completion and Android performance have not yet been tested in Unity or on a physical device.
- The race timer records the player's elapsed time; opponent finishing order and full podium/results screen are not implemented yet.
