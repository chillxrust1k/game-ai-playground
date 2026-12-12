using UnityEngine;

namespace GameAI
{
    /// <summary>Estimates the velocity of any object, agent or not.</summary>
    public static class Kinematics
    {
        public static Vector3 VelocityOf(GameObject go)
        {
            if (go == null) return Vector3.zero;
            if (go.TryGetComponent(out Agent a)) return a.velocity;
            if (go.TryGetComponent(out VelocityTracker t)) return t.Velocity;
            if (go.TryGetComponent(out Rigidbody rb)) return rb.linearVelocity;
            return go.AddComponent<VelocityTracker>().Velocity;
        }
    }
}
