using UnityEngine;

namespace GameAI.Pathfinding
{
    /// <summary>
    /// Connects every pair of child vertices that can see each other: a sphere cast
    /// with the agent radius between them must not hit an obstacle.
    /// </summary>
    public class VisibilityGraph : Graph
    {
        public LayerMask obstacleMask = ~0;
        public float agentRadius = 0.45f;
        public float maxEdgeLength = 50f;
        public bool buildOnStart = true;

        void Start()
        {
            if (buildOnStart) Build();
        }

        public void Build()
        {
            Physics.SyncTransforms();
            vertices.Clear();
            GetComponentsInChildren(vertices);
            for (int i = 0; i < vertices.Count; i++)
            {
                vertices[i].id = i;
                vertices[i].neighbours.Clear();
            }

            for (int i = 0; i < vertices.Count; i++)
            for (int j = i + 1; j < vertices.Count; j++)
            {
                Vector3 a = vertices[i].transform.position;
                Vector3 b = vertices[j].transform.position;
                float d = Vector3.Distance(a, b);
                if (d > maxEdgeLength || !CanSee(a, b)) continue;

                vertices[i].neighbours.Add(new Edge(vertices[j], d));
                vertices[j].neighbours.Add(new Edge(vertices[i], d));
            }
        }

        public bool CanSee(Vector3 a, Vector3 b)
        {
            Vector3 dir = b - a;
            float d = dir.magnitude;
            if (d < 1e-4f) return true;
            return !Physics.SphereCast(a, agentRadius, dir / d, out _, d, obstacleMask, QueryTriggerInteraction.Ignore);
        }

        /// <summary>Nearest vertex that is actually visible from the position (falls back to nearest).</summary>
        public override Vertex GetNearestVertex(Vector3 position)
        {
            Vertex nearest = null, nearestVisible = null;
            float best = float.MaxValue, bestVisible = float.MaxValue;
            foreach (Vertex v in vertices)
            {
                float d = (v.transform.position - position).sqrMagnitude;
                if (d < best) { best = d; nearest = v; }
                if (d < bestVisible && CanSee(position, v.transform.position)) { bestVisible = d; nearestVisible = v; }
            }
            return nearestVisible != null ? nearestVisible : nearest;
        }
    }
}
