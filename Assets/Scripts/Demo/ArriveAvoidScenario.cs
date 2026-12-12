using System.Collections.Generic;
using GameAI.Movement;
using UnityEngine;

namespace GameAI.Demo
{
    public class ArriveAvoidScenario : Scenario
    {
        public override string Title => "Arrive with obstacle avoidance";
        public override string Description =>
            "Arrive slows down inside the outer circle and stops at the flag. " +
            "Obstacle avoidance pushes the agent sideways from the nearest pillar. " +
            "Both run at once and are mixed by weighted blending. " +
            "Turn avoidance off to see the agent walk straight through the pillars.";
        public override string Controls => "Click: move the flag";

        public override (Color color, string label)[] Legend => new[]
        {
            (Palette.Red, "Agent (Arrive + Avoid, blended)"),
            (Palette.Green, "Flag and slow-down radius"),
            (Palette.Orange, "Avoidance radius"),
        };

        readonly List<Vector3> pillarPositions = new List<Vector3>
        {
            new Vector3(-4f, 0, 0f), new Vector3(0f, 0, 3.5f), new Vector3(0f, 0, -3.5f),
            new Vector3(4f, 0, 0f), new Vector3(-7f, 0, 5f), new Vector3(7f, 0, -5f), new Vector3(8f, 0, 5f),
            new Vector3(-8f, 0, -5f),
        };

        Agent agent;
        Arrive arrive;
        ObstacleAvoidance avoidance;
        BlendedSteering blend;
        GameObject flag;
        LineRenderer slowCircle, avoidCircle;
        bool avoidOn = true;
        bool autoMove = true;
        float autoTimer;
        int flagSide = 1;

        protected override void OnBuild()
        {
            agent = F.Agent("Agent", Palette.Red, new Vector3(-12f, 0, 0f), 5f, 14f);
            blend = agent.gameObject.AddComponent<BlendedSteering>();
            arrive = agent.gameObject.AddComponent<Arrive>();
            arrive.targetRadius = 0.4f;
            arrive.slowRadius = 4f;
            avoidance = agent.gameObject.AddComponent<ObstacleAvoidance>();
            avoidance.avoidanceRadius = 3f;
            avoidance.maxAvoidForce = 60f;
            blend.Add(arrive, 1f);
            blend.Add(avoidance, 1f);
            F.Trail(agent.gameObject, Palette.Red, 3f, 0.12f);

            foreach (Vector3 p in pillarPositions)
            {
                GameObject pillar = F.Primitive(PrimitiveType.Cylinder, "Pillar", Palette.Wall,
                    new Vector3(p.x, 0.8f, p.z), new Vector3(1.4f, 0.8f, 1.4f));
                avoidance.obstacles.Add(pillar.transform);
            }

            flag = F.Empty("Flag", new Vector3(12f, 0, 0f));
            F.Primitive(PrimitiveType.Cylinder, "Pole", Color.white, new Vector3(0, 0.8f, 0), new Vector3(0.08f, 0.8f, 0.08f), flag.transform);
            F.Primitive(PrimitiveType.Cube, "Cloth", Palette.Green, new Vector3(0.3f, 1.35f, 0), new Vector3(0.6f, 0.4f, 0.05f), flag.transform);
            arrive.target = flag;

            slowCircle = F.Line("Slow radius", Palette.Green * 0.8f, 0.05f);
            avoidCircle = F.Line("Avoid radius", Palette.Orange * 0.6f, 0.04f);
        }

        public override void OnGroundClick(Vector3 point)
        {
            autoMove = false;
            flag.transform.position = point;
        }

        public override void Tick()
        {
            if (autoMove)
            {
                autoTimer += Time.deltaTime;
                if (autoTimer > 5.5f)
                {
                    autoTimer = 0f;
                    flagSide = -flagSide;
                    flag.transform.position = new Vector3(12f * flagSide, 0f, Random.Range(-6f, 6f));
                }
            }
            DemoFactory.SetCircle(slowCircle, flag.transform.position, arrive.slowRadius);
            DemoFactory.SetCircle(avoidCircle, agent.transform.position, avoidance.avoidanceRadius);
            avoidCircle.enabled = avoidOn;
        }

        public override void DrawPanel()
        {
            bool on = GUILayout.Toggle(avoidOn, " Obstacle avoidance");
            if (on != avoidOn)
            {
                avoidOn = on;
                blend.behaviours[1] = new BlendedSteering.Entry { behaviour = avoidance, weight = on ? 1f : 0f };
            }
            autoMove = GUILayout.Toggle(autoMove, " Move the flag automatically");
            GUILayout.Label($"Speed: {agent.velocity.magnitude:0.0} / {agent.maxSpeed:0.0} m/s");
            GUILayout.Label($"Slow-down radius: {arrive.slowRadius:0.0} m");
            arrive.slowRadius = GUILayout.HorizontalSlider(arrive.slowRadius, 1f, 8f);
        }
    }
}
