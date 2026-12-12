using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>
    /// Simple two-state decision: use <see cref="farBehaviour"/> while the watched object is far
    /// and <see cref="nearBehaviour"/> once it gets close. Hysteresis avoids flickering.
    /// </summary>
    public class DistanceSwitch : MonoBehaviour
    {
        public Transform watched;
        public AgentBehaviour farBehaviour;
        public AgentBehaviour nearBehaviour;
        public float switchDistance = 4f;
        public float hysteresis = 1f;

        public bool IsNear { get; private set; }

        void Update()
        {
            if (watched == null || farBehaviour == null || nearBehaviour == null) return;

            Vector3 d = watched.position - transform.position;
            d.y = 0f;
            float distance = d.magnitude;

            if (IsNear && distance > switchDistance + hysteresis) IsNear = false;
            else if (!IsNear && distance < switchDistance) IsNear = true;

            nearBehaviour.enabled = IsNear;
            farBehaviour.enabled = !IsNear;
        }
    }
}
