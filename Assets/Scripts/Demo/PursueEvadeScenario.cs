using GameAI.Movement;
using UnityEngine;

namespace GameAI.Demo
{
    public class PursueEvadeScenario : Scenario
    {
        public override string Title => "Pursue vs Seek, and Evade";
        public override string Description =>
            "The green agent wanders around. The grey hunter uses plain Seek and chases the current position; " +
            "the orange one uses Pursue and aims at where the target will be (the small orange dot). " +
            "Every catch counts and the hunter respawns in a corner. " +
            "The teal agent evades the orange hunter using the same prediction.";

        public override (Color color, string label)[] Legend => new[]
        {
            (Palette.Green, "Wandering target"),
            (Palette.Grey, "Seek hunter"),
            (Palette.Orange, "Pursue hunter + prediction"),
            (Palette.Teal, "Evade from the orange hunter"),
        };

        Agent prey, seekHunter, pursueHunter;
        Pursue pursue;
        GameObject predictionDot;
        LineRenderer predictionLine;
        int seekCatches, pursueCatches;
        float elapsed;

        static readonly Vector3[] Corners =
        {
            new Vector3(-12f, 0, -7f), new Vector3(12f, 0, -7f), new Vector3(-12f, 0, 7f), new Vector3(12f, 0, 7f)
        };

        protected override void OnBuild()
        {
            prey = F.Agent("Prey", Palette.Green, Vector3.zero, 4f, 10f);
            Contain(prey, 2.5f);
            var wander = prey.gameObject.AddComponent<Wander>();
            wander.offset = 3f;
            wander.radius = 2f;
            wander.rate = 25f;
            F.Trail(prey.gameObject, Palette.Green, 2f);

            seekHunter = F.Agent("Seek hunter", Palette.Grey, Corners[0], 4.6f, 10f);
            seekHunter.gameObject.AddComponent<Seek>().target = prey.gameObject;
            F.Trail(seekHunter.gameObject, Palette.Grey, 1.5f);

            pursueHunter = F.Agent("Pursue hunter", Palette.Orange, Corners[1], 4.6f, 10f);
            pursue = pursueHunter.gameObject.AddComponent<Pursue>();
            pursue.target = prey.gameObject;
            pursue.maxPrediction = 1.5f;
            F.Trail(pursueHunter.gameObject, Palette.Orange, 1.5f);

            Agent evader = F.Agent("Evader", Palette.Teal, new Vector3(0f, 0, 6f), 4.8f, 12f);
            Contain(evader, 2f);
            var evade = evader.gameObject.AddComponent<Evade>();
            evade.target = pursueHunter.gameObject;
            evade.panicRadius = 6f;
            var calm = evader.gameObject.AddComponent<Wander>();
            calm.rate = 15f;
            F.Trail(evader.gameObject, Palette.Teal, 1.5f);

            predictionDot = F.Marker("Prediction", Palette.Orange, Vector3.zero, 0.35f);
            predictionLine = F.Line("Prediction line", Palette.Orange * 0.8f, 0.04f);
        }

        public override void Tick()
        {
            elapsed += Time.deltaTime;
            Vector3 p = pursue.PredictedPosition;
            p.y = 0.2f;
            predictionDot.transform.position = p;
            DemoFactory.SetPolyline(predictionLine, new[] { pursueHunter.transform.position, p });

            if (Caught(seekHunter)) { seekCatches++; Respawn(seekHunter); }
            if (Caught(pursueHunter)) { pursueCatches++; Respawn(pursueHunter); }
        }

        bool Caught(Agent hunter)
        {
            Vector3 d = hunter.transform.position - prey.transform.position;
            d.y = 0f;
            return d.magnitude < 0.9f;
        }

        void Respawn(Agent hunter)
        {
            Vector3 best = Corners[0];
            float bestDistance = 0f;
            foreach (Vector3 c in Corners)
            {
                float d = Vector3.Distance(c, prey.transform.position);
                if (d > bestDistance) { bestDistance = d; best = c; }
            }
            hunter.transform.position = best;
            hunter.velocity = Vector3.zero;
            if (hunter.TryGetComponent(out TrailRenderer tr)) tr.Clear();
        }

        public override void DrawPanel()
        {
            GUILayout.Label($"Catches in {elapsed:0} s:");
            GUILayout.Label($"   Seek (grey): <b>{seekCatches}</b>");
            GUILayout.Label($"   Pursue (orange): <b>{pursueCatches}</b>");
            GUILayout.Label($"Prediction horizon: {pursue.maxPrediction:0.0} s");
            pursue.maxPrediction = GUILayout.HorizontalSlider(pursue.maxPrediction, 0.1f, 3f);
        }
    }
}
