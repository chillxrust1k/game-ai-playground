using GameAI.Movement;
using UnityEngine;

namespace GameAI.Demo
{
    public class PursueEvadeScenario : Scenario
    {
        public override string Title => "Pursue против Seek и Evade";
        public override string Description =>
            "Зелёный агент блуждает. Серый охотник использует Seek: бежит туда, где цель находится сейчас, и всё время догоняет её хвост.\n" +
            "\n" +
            "Оранжевый использует Pursue: оценивает, сколько ему бежать до цели (расстояние / своя скорость), и целится в точку, где цель окажется через это время. Эта точка показана маленьким оранжевым шаром. Сравни счётчики поимок.\n" +
            "\n" +
            "Бирюзовый агент делает Evade: тот же прогноз, только наоборот, он убегает от будущей позиции оранжевого охотника.";

        public override (Color color, string label)[] Legend => new[]
        {
            (Palette.Green, "Блуждающая цель"),
            (Palette.Grey, "Охотник на Seek"),
            (Palette.Orange, "Охотник на Pursue и его прогноз"),
            (Palette.Teal, "Evade от оранжевого охотника"),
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

            seekHunter = F.Agent("Охотник на Seek", Palette.Grey, Corners[0], 4.6f, 10f);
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
            GUILayout.Label($"Поимок за {elapsed:0} с:");
            GUILayout.Label($"   Seek (серый): <b>{seekCatches}</b>");
            GUILayout.Label($"   Pursue (оранжевый): <b>{pursueCatches}</b>");
            GUILayout.Label($"Горизонт прогноза: {pursue.maxPrediction:0.0} с");
            pursue.maxPrediction = GUILayout.HorizontalSlider(pursue.maxPrediction, 0.1f, 3f);
        }
    }
}
