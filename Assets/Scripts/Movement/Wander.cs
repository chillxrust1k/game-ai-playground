using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>
    /// Random but smooth movement: a point slides on a circle in front of the agent,
    /// the agent faces it and accelerates forward.
    /// </summary>
    public class Wander : Face
    {
        [Tooltip("Distance from the agent to the wander circle")]
        public float offset = 3f;
        [Tooltip("Radius of the wander circle")]
        public float radius = 1.5f;
        [Tooltip("Max change of the wander angle per frame, degrees")]
        public float rate = 30f;

        public Vector3 WanderPoint { get; private set; }

        float wanderOrientation;

        public override bool TryGetFacePosition(out Vector3 position)
        {
            position = WanderPoint;
            return true;
        }

        public override SteeringOutput GetSteering()
        {
            wanderOrientation += Random.Range(-1f, 1f) * rate;
            float targetOrientation = wanderOrientation + agent.orientation;

            WanderPoint = transform.position
                          + offset * OrientationToVector(agent.orientation)
                          + radius * OrientationToVector(targetOrientation);

            SteeringOutput steering = base.GetSteering();
            steering.linear = OrientationToVector(agent.orientation) * agent.maxAcceleration;
            return steering;
        }
    }
}
