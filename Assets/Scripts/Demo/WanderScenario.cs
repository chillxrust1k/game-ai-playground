using System.Collections.Generic;
using GameAI.Movement;
using UnityEngine;

namespace GameAI.Demo
{
    public class WanderScenario : Scenario
    {
        public override string Title => "Wander";
        public override string Description =>
            "Each agent projects a circle in front of itself and moves a point randomly along it. " +
            "The agent turns to face that point (Face, built on Align) and accelerates forward, " +
            "which gives smooth random motion instead of jitter. " +
            "Containment has higher priority and turns agents back near the border.";

        public override (Color color, string label)[] Legend => new[]
        {
            (Palette.Player, "Wander circle and point of the first agent"),
        };

        readonly List<Wander> wanderers = new List<Wander>();
        LineRenderer circle, toPoint;
        GameObject point;
        float rate = 25f, radius = 2f, offset = 3f;

        protected override void OnBuild()
        {
            for (int i = 0; i < 10; i++)
            {
                Color c = Palette.Agents[i % Palette.Agents.Length];
                Agent a = F.Agent("Wanderer " + i, c, DemoFactory.RandomPoint(ArenaHalfSize, 3f), 3.5f, 9f);
                a.orientation = Random.Range(0f, 360f);
                Contain(a, 2f);
                wanderers.Add(a.gameObject.AddComponent<Wander>());
                F.Trail(a.gameObject, c, 2.5f, 0.12f);
            }
            circle = F.Line("Wander circle", Palette.Player, 0.04f);
            toPoint = F.Line("Wander offset", Palette.Player * 0.7f, 0.03f);
            point = F.Marker("Wander point", Palette.Player, Vector3.zero, 0.25f);
            Apply();
        }

        void Apply()
        {
            foreach (Wander w in wanderers)
            {
                w.rate = rate;
                w.radius = radius;
                w.offset = offset;
            }
        }

        public override void Tick()
        {
            Wander w = wanderers[0];
            Vector3 pos = w.transform.position;
            Vector3 center = pos + w.GetComponent<Agent>().Forward * w.offset;
            DemoFactory.SetCircle(circle, center, w.radius, 40, 0.08f);
            DemoFactory.SetPolyline(toPoint, new[] { pos, center }, 0.08f);
            Vector3 p = w.WanderPoint;
            p.y = 0.1f;
            point.transform.position = p;
        }

        public override void DrawPanel()
        {
            GUILayout.Label($"Rate (randomness): {rate:0}°");
            float r = GUILayout.HorizontalSlider(rate, 0f, 90f);
            GUILayout.Label($"Circle radius: {radius:0.0} m");
            float rad = GUILayout.HorizontalSlider(radius, 0.2f, 4f);
            GUILayout.Label($"Circle offset: {offset:0.0} m");
            float off = GUILayout.HorizontalSlider(offset, 0.5f, 6f);
            if (!Mathf.Approximately(r, rate) || !Mathf.Approximately(rad, radius) || !Mathf.Approximately(off, offset))
            {
                rate = r;
                radius = rad;
                offset = off;
                Apply();
            }
        }
    }
}
