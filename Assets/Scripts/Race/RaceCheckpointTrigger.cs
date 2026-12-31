using UnityEngine;

namespace SpeedLegends
{
    [RequireComponent(typeof(Collider))]
    public sealed class RaceCheckpointTrigger : MonoBehaviour
    {
        [SerializeField] private RaceProgressTracker tracker;
        [SerializeField] private int checkpointIndex;
        private void Reset() { GetComponent<Collider>().isTrigger = true; }
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<ArcadeVehicleController>() != null && tracker != null)
                tracker.RegisterCheckpoint(checkpointIndex);
        }
    }
}