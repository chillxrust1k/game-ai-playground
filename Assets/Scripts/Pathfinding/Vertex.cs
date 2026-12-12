using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameAI.Pathfinding
{
    /// <summary>Graph node placed in the scene.</summary>
    public class Vertex : MonoBehaviour
    {
        [HideInInspector] public int id;
        public List<Edge> neighbours = new List<Edge>();
    }

    [Serializable]
    public class Edge
    {
        public Vertex vertex; // where the edge leads
        public float cost;

        public Edge(Vertex vertex, float cost)
        {
            this.vertex = vertex;
            this.cost = cost;
        }
    }
}
