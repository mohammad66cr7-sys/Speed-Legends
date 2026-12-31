using UnityEngine;

namespace SpeedLegends
{
    public sealed class RaceProgressTracker : MonoBehaviour
    {
        [SerializeField] private RaceEventController race;
        [SerializeField] private int totalCheckpoints = 3;
        public int NextCheckpoint { get; private set; }
        public bool Completed { get; private set; }

        public void ResetProgress() { NextCheckpoint = 0; Completed = false; }

        public void RegisterCheckpoint(int checkpointIndex)
        {
            if (Completed || race == null || race.State != RaceEventController.RaceState.Racing) return;
            if (checkpointIndex == NextCheckpoint && NextCheckpoint < totalCheckpoints)
                NextCheckpoint++;
        }

        public void RegisterFinish()
        {
            if (Completed || race == null || race.State != RaceEventController.RaceState.Racing) return;
            if (NextCheckpoint < totalCheckpoints) return;
            Completed = true;
            race.FinishRace();
        }
    }
}