using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>
    /// Keeps the agent inside a rectangle: when it gets outside the inner margin
    /// it seeks back towards the centre. Put it first so it has top priority.
    /// </summary>
    public class Containment : AgentBehaviour
    {
        public Vector3 center;
        public Vector2 halfSize = new Vector2(14f, 9f);
        public float margin = 1.5f;

        public override SteeringOutput GetSteering()
        {
            var steering = new SteeringOutput();
            Vector3 p = transform.position - center;
            bool outside = Mathf.Abs(p.x) > halfSize.x - margin || Mathf.Abs(p.z) > halfSize.y - margin;
            if (!outside) return steering;

            Vector3 back = Flat(center - transform.position);
            steering.linear = back.normalized * agent.maxAcceleration;
            return steering;
        }
    }
}
