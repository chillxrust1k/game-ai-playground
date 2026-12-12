using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameAI.Pathfinding
{
    /// <summary>Base graph with A* search. Subclasses decide how vertices are connected.</summary>
    public abstract class Graph : MonoBehaviour
    {
        public delegate float Heuristic(Vertex a, Vertex b);

        protected readonly List<Vertex> vertices = new List<Vertex>();
        public IReadOnlyList<Vertex> Vertices => vertices;

        /// <summary>How many vertices the last search expanded (for comparing heuristics).</summary>
        public int LastExpanded { get; private set; }

        public static float Euclidean(Vertex a, Vertex b) =>
            Vector3.Distance(a.transform.position, b.transform.position);

        public static float Zero(Vertex a, Vertex b) => 0f; // turns A* into Dijkstra

        public abstract Vertex GetNearestVertex(Vector3 position);

        readonly struct OpenItem : IComparable<OpenItem>
        {
            public readonly int id;
            public readonly float f;
            public OpenItem(int id, float f) { this.id = id; this.f = f; }
            public int CompareTo(OpenItem other) => f.CompareTo(other.f);
        }

        /// <summary>
        /// A* from the vertex nearest to <paramref name="from"/> to the one nearest to <paramref name="to"/>.
        /// g = cost so far, f = g + h is only the queue priority. Returns an empty list if unreachable.
        /// </summary>
        public List<Vertex> FindPath(Vector3 from, Vector3 to, Heuristic h = null)
        {
            if (h == null) h = Euclidean;
            LastExpanded = 0;

            Vertex src = GetNearestVertex(from);
            Vertex dst = GetNearestVertex(to);
            if (src == null || dst == null) return new List<Vertex>();

            int n = vertices.Count;
            var g = new float[n];
            var previous = new int[n];
            var closed = new bool[n];
            for (int i = 0; i < n; i++)
            {
                g[i] = float.PositiveInfinity;
                previous[i] = -1;
            }

            var open = new BinaryHeap<OpenItem>();
            g[src.id] = 0f;
            open.Push(new OpenItem(src.id, h(src, dst)));

            while (open.Count > 0)
            {
                OpenItem current = open.Pop();
                if (closed[current.id]) continue; // stale queue entry
                closed[current.id] = true;
                LastExpanded++;

                if (current.id == dst.id) return BuildPath(src.id, dst.id, previous);

                foreach (Edge e in vertices[current.id].neighbours)
                {
                    int next = e.vertex.id;
                    if (closed[next]) continue;

                    float tentative = g[current.id] + e.cost;
                    if (tentative >= g[next]) continue;

                    g[next] = tentative;
                    previous[next] = current.id;
                    open.Push(new OpenItem(next, tentative + h(e.vertex, dst)));
                }
            }
            return new List<Vertex>();
        }

        List<Vertex> BuildPath(int srcId, int dstId, int[] previous)
        {
            var path = new List<Vertex>();
            for (int v = dstId; v != -1; v = v == srcId ? -1 : previous[v])
                path.Add(vertices[v]);
            path.Reverse();
            return path;
        }
    }
}
