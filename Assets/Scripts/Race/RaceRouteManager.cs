using UnityEngine;

namespace SpeedLegends
{
    /// <summary>Activates one of the three authored race circuits and its AI field.</summary>
    public sealed class RaceRouteManager : MonoBehaviour
    {
        [System.Serializable] public sealed class RouteDefinition
        {
            public string displayName;
            public GameObject routeRoot;
            public Transform[] waypoints;
            public RaceOpponentAI[] opponents;
        }
        [SerializeField] private RouteDefinition[] routes = new RouteDefinition[3];
        [SerializeField] private RaceProgressTracker progress;
        public int SelectedRoute { get; private set; }
        public string SelectedRouteName => routes != null && SelectedRoute >= 0 && SelectedRoute < routes.Length && routes[SelectedRoute] != null ? routes[SelectedRoute].displayName : "Mountain Sprint";
        public void Configure(RouteDefinition[] definitions, RaceProgressTracker tracker) { routes = definitions; progress = tracker; SelectRoute(0); }
        public bool SelectRoute(int index)
        {
            if (routes == null || index < 0 || index >= routes.Length || routes[index] == null) return false;
            SelectedRoute = index;
            for (int i = 0; i < routes.Length; i++)
            {
                RouteDefinition route = routes[i]; if (route == null) continue;
                bool active = i == index; if (route.routeRoot != null) route.routeRoot.SetActive(active);
                if (route.opponents == null) continue;
                foreach (RaceOpponentAI ai in route.opponents) { if (ai == null) continue; ai.gameObject.SetActive(active); ai.SetWaypoints(route.waypoints); }
            }
            if (progress != null) progress.ResetProgress(); return true;
        }
    }
}