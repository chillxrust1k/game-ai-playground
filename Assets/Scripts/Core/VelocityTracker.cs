using UnityEngine;

namespace GameAI
{
    /// <summary>Measures velocity from the change of position between frames.</summary>
    public class VelocityTracker : MonoBehaviour
    {
        [Tooltip("Smoothing, 0 = raw value")]
        [Range(0f, 0.95f)] public float smoothing = 0.6f;

        public Vector3 Velocity { get; private set; }

        Vector3 lastPosition;

        void OnEnable() => lastPosition = transform.position;

        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            Vector3 raw = (transform.position - lastPosition) / Time.deltaTime;
            Velocity = Vector3.Lerp(raw, Velocity, smoothing);
            lastPosition = transform.position;
        }
    }
}
