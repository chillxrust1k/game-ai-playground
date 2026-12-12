using System.Collections.Generic;
using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>
    /// Pushes the agent sideways, away from the nearest obstacle in range.
    /// Meant to be blended with a goal behaviour (see <see cref="BlendedSteering"/>).
    /// </summary>
    public class ObstacleAvoidance : AgentBehaviour
    {
        public List<Transform> obstacles = new List<Transform>();
        [Tooltip("Obstacles closer than this (between centres) start pushing")]
        public float avoidanceRadius = 4f;
        public float maxAvoidForce = 40f;

        public override SteeringOutput GetSteering()
        {
            var steering = new SteeringOutput();
            Transform nearest = null;
            float best = avoidanceRadius;

            foreach (Transform o in obstacles)
            {
                if (o == null) continue;
                float d = Flat(o.position - transform.position).magnitude;
                if (d < best)
                {
                    best = d;
                    nearest = o;
                }
            }
            if (nearest == null) return steering;

            Vector3 forward = agent.velocity.sqrMagnitude > 0.01f ? agent.velocity.normalized : agent.Forward;
            Vector3 toObstacle = Flat(nearest.position - transform.position);

            // Ignore obstacles behind us.
            if (Vector3.Dot(forward, toObstacle) < -0.2f * toObstacle.magnitude) return steering;

            Vector3 away = -toObstacle;
            Vector3 lateral = away - Vector3.Project(away, forward);
            if (lateral.magnitude < 0.1f)
                lateral = new Vector3(-forward.z, 0f, forward.x); // head-on: pick a side

            float strength = 1f - best / avoidanceRadius;
            steering.linear = lateral.normalized * (maxAvoidForce * strength);
            return steering;
        }
    }
}
