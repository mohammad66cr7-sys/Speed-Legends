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
        private bool reachedRouteEnd;
        private RaceEventController.RaceState previousRaceState = RaceEventController.RaceState.Ready;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = Mathf.Max(body.mass, 1000f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        public void SetWaypoints(Transform[] points)
        {
            waypoints = points;
            ResetForRace();
        }
        public void SetRaceController(RaceEventController controller) => race = controller;

        private void FixedUpdate()
        {
            if (race == null) return;

            if (race.State == RaceEventController.RaceState.Countdown &&
                previousRaceState != RaceEventController.RaceState.Countdown)
                ResetForRace();

            previousRaceState = race.State;
            if (race.State != RaceEventController.RaceState.Racing) return;
            if (waypoints == null || waypoints.Length == 0) return;

            while (index < waypoints.Length && waypoints[index] == null)
                index++;
            if (index >= waypoints.Length) return;

            Transform point = waypoints[index];
            Vector3 flatTarget = point.position - transform.position;
            flatTarget.y = 0f;
            if (flatTarget.magnitude < waypointReachDistance)
            {
                if (index >= waypoints.Length - 1)
                    reachedRouteEnd = true;
                else
                {
                    index++;
                    point = waypoints[index];
                    flatTarget = point.position - transform.position;
                    flatTarget.y = 0f;
                }
            }
            if (reachedRouteEnd)
            {
                body.velocity = Vector3.MoveTowards(body.velocity, Vector3.zero, 12f * Time.fixedDeltaTime);
                return;
            }
            if (flatTarget.sqrMagnitude < .1f) return;
            float angle = Vector3.SignedAngle(transform.forward, flatTarget.normalized, Vector3.up);
            float steer = Mathf.Clamp(angle / 45f, -1f, 1f);
            float speed = body.velocity.magnitude * 3.6f;
            if (speed < targetSpeedKph - 2f)
                body.AddForce(transform.forward * acceleration, ForceMode.Force);
            else if (speed > targetSpeedKph + 4f)
                body.AddForce(-body.velocity.normalized * acceleration * 0.65f, ForceMode.Force);
            body.AddForce(-transform.right * Vector3.Dot(body.velocity, transform.right) * 3.2f, ForceMode.Acceleration);
            body.MoveRotation(Quaternion.Slerp(body.rotation,
                Quaternion.LookRotation(flatTarget.normalized, Vector3.up),
                steeringRate * Time.fixedDeltaTime / 90f));
        }
    }
}