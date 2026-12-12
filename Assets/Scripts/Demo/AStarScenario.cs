using System.Collections.Generic;
using GameAI.Paths;
using GameAI.Pathfinding;
using UnityEngine;

namespace GameAI.Demo
{
    public class AStarScenario : Scenario
    {
        public override string Title => "A* на графе видимости";
        public override string Description =>
            "Граф видимости: вершины стоят чуть снаружи углов каждой стены. Две вершины соединяются ребром, если между ними пролетает шар размером с агента и не задевает стену.\n" +
            "\n" +
            "A* ищет кратчайший маршрут. Он раскрывает вершины в порядке g + h, где g — уже пройденный путь, а h — прямое расстояние до цели (эвристика). Очередь хранится в бинарной куче. Без эвристики получается алгоритм Дейкстры, и вершин раскрывается больше: сравни счётчик.\n" +
            "\n" +
            "Потом путь спрямляется (лишние вершины, через которые цель и так видна, выкидываются), и агент едет по нему.";
        public override string Controls => "Клик: выбрать точку назначения";

        public override (Color color, string label)[] Legend => new[]
        {
            (Palette.Red, "Агент"),
            (Palette.Green, "Путь, найденный A*"),
            (Palette.Player, "Точка назначения"),
            (Palette.Grey, "Граф видимости"),
        };

        static readonly (Vector3 center, Vector3 size)[] Walls =
        {
            (new Vector3(-8f, 0, 2.5f), new Vector3(1f, 1, 13f)),
            (new Vector3(-3.5f, 0, -4f), new Vector3(8f, 1, 1f)),
            (new Vector3(-2f, 0, 4.5f), new Vector3(1f, 1, 9f)),
            (new Vector3(3f, 0, 0f), new Vector3(1f, 1, 10f)),
            (new Vector3(6.5f, 0, 5f), new Vector3(6f, 1, 1f)),
            (new Vector3(8f, 0, -4f), new Vector3(1f, 1, 8f)),
            (new Vector3(11f, 0, 1f), new Vector3(5f, 1, 1f)),
        };

        VisibilityGraph graph;
        Agent agent;
        PathFollower follower;
        Path path;
        GameObject goal;
        LineRenderer pathLine;
        Transform graphLines;
        bool showGraph = true;
        bool useHeuristic = true;
        bool autoGoal = true;
        bool graphReady;
        float idleTimer;
        int lastExpanded, lastVertices;
        float lastLength;
        string status = "";

        protected override void OnBuild()
        {
            graph = F.Empty("Graph", Vector3.zero).AddComponent<VisibilityGraph>();
            graph.agentRadius = 0.45f;
            graph.buildOnStart = false;

            const float margin = 0.9f, y = 0.5f;
            foreach (var (center, size) in Walls)
            {
                Vector3 c = new Vector3(center.x, 0.75f, center.z);
                F.Wall(c, new Vector3(size.x, 1.5f, size.z), Palette.Wall);

                float hx = size.x / 2f + margin, hz = size.z / 2f + margin;
                foreach (Vector2 s in new[] { new Vector2(1, 1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(-1, -1) })
                {
                    var p = new Vector3(center.x + s.x * hx, y, center.z + s.y * hz);
                    if (Mathf.Abs(p.x) > ArenaHalfSize.x - 0.5f || Mathf.Abs(p.z) > ArenaHalfSize.y - 0.5f) continue;
                    F.Empty("Vertex", p, graph.transform).AddComponent<Vertex>();
                }
            }
            // A few extra vertices in open areas.
            foreach (var p in new[] { new Vector3(-12, y, -7), new Vector3(-12, y, 7), new Vector3(12, y, -7), new Vector3(12, y, 7), new Vector3(0, y, -7.5f), new Vector3(5.5f, y, 7.5f) })
                F.Empty("Vertex", p, graph.transform).AddComponent<Vertex>();

            agent = F.Agent("Agent", Palette.Red, new Vector3(-12f, 0f, -6f), 4.5f, 16f);
            follower = agent.gameObject.AddComponent<PathFollower>();
            follower.pathOffset = 0.8f;
            follower.slowRadius = 2f;
            follower.targetRadius = 0.25f;
            path = F.Empty("Path", Vector3.zero).AddComponent<Path>();
            follower.path = path;
            F.Trail(agent.gameObject, Palette.Red, 1.5f, 0.1f);

            goal = F.Marker("Goal", Palette.Player, new Vector3(12f, 0.3f, 6f), 0.6f, PrimitiveType.Cylinder);
            goal.transform.localScale = new Vector3(0.8f, 0.05f, 0.8f);
            pathLine = F.Line("Path", Palette.Green, 0.12f);
            graphLines = F.Empty("Graph lines", Vector3.zero).transform;
        }

        void BuildGraph()
        {
            // Drop corner vertices that ended up inside another wall.
            Physics.SyncTransforms();
            foreach (Vertex v in graph.GetComponentsInChildren<Vertex>())
                if (Physics.CheckSphere(v.transform.position, graph.agentRadius))
                    Object.DestroyImmediate(v.gameObject);

            graph.Build();
            int edges = 0;
            foreach (Vertex v in graph.Vertices)
            {
                F.Marker("Vertex dot", Palette.Grey, new Vector3(v.transform.position.x, 0.05f, v.transform.position.z), 0.25f)
                    .transform.SetParent(graphLines, true);
                foreach (Edge e in v.neighbours)
                {
                    if (e.vertex.id < v.id) continue;
                    edges++;
                    DemoFactory.SetPolyline(F.Line("Edge", new Color(0.6f, 0.64f, 0.71f, 0.25f), 0.03f, graphLines),
                        new[] { v.transform.position, e.vertex.transform.position }, 0.03f);
                }
            }
            lastVertices = graph.Vertices.Count;
            status = $"Граф: вершин {lastVertices}, рёбер {edges}";
            graphReady = true;
            SetGoal(goal.transform.position);
        }

        void SetGoal(Vector3 point)
        {
            point.y = 0f;
            if (Physics.CheckSphere(point + Vector3.up * 0.5f, graph.agentRadius)) return; // inside a wall
            goal.transform.position = new Vector3(point.x, 0.03f, point.z);

            Vector3 start = agent.transform.position + Vector3.up * 0.5f;
            Vector3 end = point + Vector3.up * 0.5f;

            var route = new List<Vector3> { start };
            if (!graph.CanSee(start, end))
            {
                List<Vertex> vertices = graph.FindPath(start, end, useHeuristic ? (Graph.Heuristic)Graph.Euclidean : Graph.Zero);
                foreach (Vertex v in vertices) route.Add(v.transform.position);
            }
            route.Add(end);
            lastExpanded = graph.LastExpanded;

            List<Vector3> smooth = Shorten(route);
            lastLength = 0f;
            for (int i = 1; i < smooth.Count; i++) lastLength += Vector3.Distance(smooth[i - 1], smooth[i]);

            for (int i = 0; i < smooth.Count; i++) smooth[i] = new Vector3(smooth[i].x, 0f, smooth[i].z);
            path.SetPoints(smooth, false);
            follower.ResetProgress();
            DemoFactory.SetPolyline(pathLine, smooth, 0.06f);
            idleTimer = 0f;
        }

        /// <summary>Greedy string pulling: jump to the furthest point that is directly visible.</summary>
        List<Vector3> Shorten(List<Vector3> route)
        {
            var result = new List<Vector3> { route[0] };
            int i = 0;
            while (i < route.Count - 1)
            {
                int next = i + 1;
                for (int j = route.Count - 1; j > i + 1; j--)
                {
                    if (graph.CanSee(route[i], route[j])) { next = j; break; }
                }
                result.Add(route[next]);
                i = next;
            }
            return result;
        }

        public override void OnGroundClick(Vector3 point)
        {
            if (!graphReady) return;
            autoGoal = false;
            SetGoal(point);
        }

        public override void Tick()
        {
            if (!graphReady)
            {
                BuildGraph(); // first frame: colliders exist now
                return;
            }
            graphLines.gameObject.SetActive(showGraph);

            if (autoGoal && follower.Finished)
            {
                idleTimer += Time.deltaTime;
                if (idleTimer > 1f)
                {
                    for (int attempt = 0; attempt < 20; attempt++)
                    {
                        Vector3 p = DemoFactory.RandomPoint(ArenaHalfSize, 1.2f);
                        if (Vector3.Distance(p, agent.transform.position) < 8f) continue;
                        if (Physics.CheckSphere(p + Vector3.up * 0.5f, graph.agentRadius + 0.2f)) continue;
                        SetGoal(p);
                        break;
                    }
                }
            }
        }

        public override void DrawPanel()
        {
            showGraph = GUILayout.Toggle(showGraph, " Показывать граф видимости");
            bool h = GUILayout.Toggle(useHeuristic, " Эвристика (выкл. = Дейкстра)");
            if (h != useHeuristic)
            {
                useHeuristic = h;
                if (graphReady) SetGoal(goal.transform.position);
            }
            autoGoal = GUILayout.Toggle(autoGoal, " Выбирать цели автоматически");
            GUILayout.Label(status);
            GUILayout.Label($"Последний поиск раскрыл <b>{lastExpanded}</b> из {lastVertices} вершин");
            GUILayout.Label($"Длина пути: {lastLength:0.0} м");
        }
    }
}
