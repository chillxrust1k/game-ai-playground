using System.Collections.Generic;
using GameAI.Movement;
using UnityEngine;

namespace GameAI.Paths
{
    /// <summary>
    /// Visits every waypoint exactly once, always going to the nearest unvisited one
    /// (greedy nearest-neighbour tour). Starts from the waypoint closest to the agent.
    /// </summary>
    public class NearestWaypointFollower : Arrive
    {
        public List<Vector3> waypoints = new List<Vector3>();
        public float reachDistance = 0.8f;
        public bool restartWhenDone = true;

        readonly HashSet<int> visited = new HashSet<int>();
        public int CurrentIndex { get; private set; } = -1;
        public int VisitedCount => visited.Count;
        public bool IsVisited(int index) => visited.Contains(index);
        public readonly List<int> VisitOrder = new List<int>();

        public void ResetTour()
        {
            visited.Clear();
            VisitOrder.Clear();
            CurrentIndex = FindNearest(transform.position);
        }

        int FindNearest(Vector3 from)
        {
            int best = -1;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < waypoints.Count; i++)
            {
                if (visited.Contains(i)) continue;
                float d = Flat(waypoints[i] - from).sqrMagnitude;
                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = i;
                }
            }
            return best;
        }

        public override bool TryGetTargetPosition(out Vector3 position)
        {
            position = default;
            if (waypoints.Count == 0) return false;
            if (CurrentIndex < 0)
            {
                if (visited.Count == 0 || restartWhenDone) ResetTour();
                if (CurrentIndex < 0) return false;
            }

            if (Flat(waypoints[CurrentIndex] - transform.position).magnitude < reachDistance)
            {
                visited.Add(CurrentIndex);
                VisitOrder.Add(CurrentIndex);
                CurrentIndex = FindNearest(transform.position);
                if (CurrentIndex < 0)
                {
                    if (!restartWhenDone) return false;
                    ResetTour();
                }
            }
            position = waypoints[CurrentIndex];
            return true;
        }
    }
}
