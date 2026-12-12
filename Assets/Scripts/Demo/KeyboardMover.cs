using UnityEngine;

namespace GameAI.Demo
{
    /// <summary>WASD / arrow keys movement for the player marker, clamped to the arena.</summary>
    public class KeyboardMover : MonoBehaviour
    {
        public float speed = 5.5f;
        public Vector2 halfSize = new Vector2(13.5f, 8.5f);

        void Update()
        {
            var input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            if (input.sqrMagnitude > 1f) input.Normalize();

            Vector3 p = transform.position + input * (speed * Time.deltaTime);
            p.x = Mathf.Clamp(p.x, -halfSize.x, halfSize.x);
            p.z = Mathf.Clamp(p.z, -halfSize.y, halfSize.y);
            transform.position = p;

            if (input.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(input), 12f * Time.deltaTime);
        }
    }
}
