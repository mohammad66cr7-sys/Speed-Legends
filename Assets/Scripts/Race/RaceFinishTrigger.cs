using UnityEngine;

namespace SpeedLegends
{
    [RequireComponent(typeof(Collider))]
    public sealed class RaceFinishTrigger : MonoBehaviour
    {
        [SerializeField] private RaceProgressTracker tracker;
        private void Reset() { GetComponent<Collider>().isTrigger = true; }
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<ArcadeVehicleController>() != null && tracker != null)
                tracker.RegisterFinish();
        }
    }
}