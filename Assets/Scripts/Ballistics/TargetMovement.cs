using UnityEngine;

namespace GameAI.Ballistics
{
    /// <summary>Moves a target along a Lissajous curve so that its velocity keeps changing.</summary>
    public class TargetMovement : MonoBehaviour
    {
        public Vector2 amplitude = new Vector2(6f, 3f);
        public Vector2 frequency = new Vector2(0.35f, 0.6f);
        public float speedMultiplier = 1f;

        Vector3 origin;
        float time;

        void Start() => origin = transform.position;

        void Update()
        {
            time += Time.deltaTime * speedMultiplier;
            transform.position = origin + new Vector3(
                Mathf.Sin(time * frequency.x * Mathf.PI * 2f) * amplitude.x,
                0f,
                Mathf.Sin(time * frequency.y * Mathf.PI * 2f) * amplitude.y);
        }
    }
}
