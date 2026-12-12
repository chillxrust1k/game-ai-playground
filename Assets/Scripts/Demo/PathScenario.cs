using System.Collections.Generic;
using GameAI.Paths;
using UnityEngine;

namespace GameAI.Demo
{
    public class PathScenario : Scenario
    {
        public override string Title => "Следование по пути";
        public override string Description =>
            "Слева три агента едут по замкнутому пути. Каждый кадр агент находит ближайшую к себе точку на пути, но ищет только рядом с прошлой, чтобы не перескочить на соседний луч звезды. Потом он целится в точку на несколько метров дальше по пути (упреждение). Чем больше упреждение, тем сильнее агент срезает углы.\n" +
            "\n" +
            "Справа агент обходит разбросанные точки жадным алгоритмом: всегда идёт к ближайшей непосещённой. Зелёная линия показывает порядок обхода. Когда все точки пройдены, он начинает заново.";

        public override (Color color, string label)[] Legend => new[]
        {
            (Palette.Purple, "Путь"),
            (Palette.Red, "Малое упреждение"),
            (Palette.Orange, "Среднее упреждение"),
            (Palette.Blue, "Большое упреждение"),
            (Palette.Player, "Следующая точка"),
            (Palette.Grey, "Посещённая точка"),
        };

        readonly List<PathFollower> followers = new List<PathFollower>();
        readonly List<GameObject> waypointMarkers = new List<GameObject>();
        NearestWaypointFollower tour;
        LineRenderer tourLine;
        float offsetScale = 1f;
        static readonly float[] Offsets = { 0.8f, 2f, 3.5f };

        protected override void OnBuild()
        {
            // Looped path on the left half: a rounded star.
            var points = new List<Vector3>();
            Vector3 c = new Vector3(-7f, 0f, 0f);
            for (int i = 0; i < 10; i++)
            {
                float a = i * Mathf.PI * 2f / 10f;
                float r = i % 2 == 0 ? 6.5f : 3.2f;
                points.Add(c + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r));
            }
            Path path = F.Empty("Путь", Vector3.zero).AddComponent<Path>();
            path.SetPoints(points, true);
            DemoFactory.SetPolyline(F.Line("Path line", Palette.Purple, 0.08f), points, 0.04f, loop: true);
            foreach (Vector3 p in points) F.Marker("Node", Palette.Purple, p + Vector3.up * 0.05f, 0.3f);

            Color[] colors = { Palette.Red, Palette.Orange, Palette.Blue };
            for (int i = 0; i < 3; i++)
            {
                Agent a = F.Agent("Follower " + i, colors[i], points[i * 3] + new Vector3(0.5f, 0, 0), 4f + i * 0.4f, 12f);
                var f = a.gameObject.AddComponent<PathFollower>();
                f.path = path;
                f.pathOffset = Offsets[i];
                f.ResetProgress(path.GetParam(a.transform.position, 0f, path.Length, path.Length));
                followers.Add(f);
                F.Trail(a.gameObject, colors[i], 2f, 0.1f);
            }

            // Greedy waypoint tour on the right half.
            Agent t = F.Agent("Tourist", Palette.Green, new Vector3(7f, 0f, 0f), 4.5f, 14f);
            tour = t.gameObject.AddComponent<NearestWaypointFollower>();
            tour.slowRadius = 1.5f;
            tour.targetRadius = 0.2f;
            Random.InitState(7);
            for (int i = 0; i < 12; i++)
            {
                var p = new Vector3(Random.Range(1.5f, 12.5f), 0f, Random.Range(-7.5f, 7.5f));
                tour.waypoints.Add(p);
                waypointMarkers.Add(F.Marker("Waypoint", Palette.Player, p + Vector3.up * 0.2f, 0.45f, PrimitiveType.Cube));
            }
            tourLine = F.Line("Tour", Palette.Green * 0.8f, 0.05f);
        }

        public override void Tick()
        {
            for (int i = 0; i < waypointMarkers.Count; i++)
            {
                bool visited = tour.IsVisited(i);
                Color c = i == tour.CurrentIndex ? Palette.Player : visited ? Palette.Grey : Palette.Wall;
                waypointMarkers[i].GetComponent<Renderer>().sharedMaterial = F.Lit(c);
                waypointMarkers[i].transform.localScale = Vector3.one * (i == tour.CurrentIndex ? 0.7f : 0.45f);
            }

            var line = new List<Vector3>();
            foreach (int i in tour.VisitOrder) line.Add(tour.waypoints[i]);
            line.Add(tour.transform.position);
            DemoFactory.SetPolyline(tourLine, line, 0.06f);
        }

        public override void DrawPanel()
        {
            GUILayout.Label($"Множитель упреждения: x{offsetScale:0.0}");
            float s = GUILayout.HorizontalSlider(offsetScale, 0.3f, 2.5f);
            if (!Mathf.Approximately(s, offsetScale))
            {
                offsetScale = s;
                for (int i = 0; i < followers.Count; i++) followers[i].pathOffset = Offsets[i] * s;
            }
            GUILayout.Label($"Посещено точек: {tour.VisitedCount} / {tour.waypoints.Count}");
        }
    }
}
