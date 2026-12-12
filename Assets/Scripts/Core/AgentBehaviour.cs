using UnityEngine;

namespace GameAI
{
    /// <summary>
    /// Base class for steering behaviours. A behaviour only computes steering;
    /// the <see cref="Agent"/> decides which one to apply and integrates the motion.
    /// </summary>
    [RequireComponent(typeof(Agent))]
    public abstract class AgentBehaviour : MonoBehaviour
    {
        public GameObject target;

        protected Agent agent;

        protected virtual void Awake()
        {
            agent = GetComponent<Agent>();
        }

        public abstract SteeringOutput GetSteering();

        /// <summary>Maps an angle to the range (-180, 180].</summary>
        public static float MapToRange(float degrees) => Mathf.DeltaAngle(0f, degrees);

        /// <summary>Converts a Y-axis orientation in degrees to a unit vector on XZ.</summary>
        public static Vector3 OrientationToVector(float degrees)
        {
            float rad = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
        }

        public static float VectorToOrientation(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;

        protected static Vector3 Flat(Vector3 v)
        {
            v.y = 0f;
            return v;
        }

        // Make the "enabled" checkbox visible in the inspector.
        protected virtual void OnEnable() { }
    }
}
