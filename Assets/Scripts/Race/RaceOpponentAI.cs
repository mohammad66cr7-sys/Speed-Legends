using UnityEngine;

namespace SpeedLegends
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class RaceOpponentAI : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float targetSpeedKph = 115f;
        [SerializeField] private RaceEventController race;
        [SerializeField] private float acceleration = 6200f;
        [SerializeField] private float steeringRate = 75f;
        [SerializeField] private float waypointReachDistance = 9f;
        private Rigidbody body;
        private int index;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = Mathf.Max(body.mass, 1000f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        public void SetWaypoints(Transform[] points) { waypoints = points; index = 0; }
        public void SetRaceController(RaceEventController controller) => race = controller;

        private void FixedUpdate()
        {
            if (race == null || race.State != RaceEventController.RaceState.Racing) return;
            if (waypoints == null || waypoints.Length == 0) return;
            Transform point = waypoints[index];
            Vector3 flatTarget = point.position - transform.position;
            flatTarget.y = 0f;
            if (flatTarget.magnitude < waypointReachDistance)
            {
                index = (index + 1) % waypoints.Length;
                point = waypoints[index];
                flatTarget = point.position - transform.position;
                flatTarget.y = 0f;
            }
            if (flatTarget.sqrMagnitude < .1f) return;
            float angle = Vector3.SignedAngle(transform.forward, flatTarget.normalized, Vector3.up);
            float steer = Mathf.Clamp(angle / 45f, -1f, 1f);
            float speed = body.velocity.magnitude * 3.6f;
            if (speed < targetSpeedKph)
                body.AddForce(transform.forward * acceleration, ForceMode.Force);
            body.AddForce(-transform.right * Vector3.Dot(body.velocity, transform.right) * 3.2f, ForceMode.Acceleration);
            body.MoveRotation(Quaternion.Slerp(body.rotation,
                Quaternion.LookRotation(flatTarget.normalized, Vector3.up),
                steeringRate * Time.fixedDeltaTime / 90f));
        }
    }
}