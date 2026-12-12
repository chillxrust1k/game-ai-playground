using System.Collections.Generic;
using UnityEngine;

namespace GameAI.Paths
{
    /// <summary>
    /// Polyline path parameterised by distance along it.
    /// Points come either from child/assigned nodes or from <see cref="SetPoints"/>.
    /// </summary>
    public class Path : MonoBehaviour
    {
        [Tooltip("Optional: transforms that define the path. Leave empty to use SetPoints")]
        public List<Transform> nodes = new List<Transform>();
        public bool loop;

        readonly List<Vector3> points = new List<Vector3>();
        readonly List<float> startParams = new List<float>(); // distance at the start of each segment

        public float Length { get; private set; }
        public IReadOnlyList<Vector3> Points => points;
        public int SegmentCount => loop ? points.Count : Mathf.Max(0, points.Count - 1);

        void Awake()
        {
            if (nodes.Count > 0) RebuildFromNodes();
        }

        public void RebuildFromNodes()
        {
            var list = new List<Vector3>();
            foreach (Transform t in nodes)
                if (t != null) list.Add(t.position);
            SetPoints(list, loop);
        }

        public void SetPoints(IEnumerable<Vector3> newPoints, bool isLoop)
        {
            loop = isLoop;
            points.Clear();
            points.AddRange(newPoints);
            startParams.Clear();
            Length = 0f;
            for (int i = 0; i < SegmentCount; i++)
            {
                startParams.Add(Length);
                Length += Vector3.Distance(A(i), B(i));
            }
        }

        Vector3 A(int segment) => points[segment];
        Vector3 B(int segment) => points[(segment + 1) % points.Count];

        /// <summary>Wraps (loop) or clamps (open path) a parameter.</summary>
        public float Normalize(float param) =>
            loop && Length > 0f ? Mathf.Repeat(param, Length) : Mathf.Clamp(param, 0f, Length);

        /// <summary>
        /// Finds the parameter of the closest point on the path, searching only near
        /// <paramref name="lastParam"/> so that the follower does not jump across the path.
        /// </summary>
        public float GetParam(Vector3 position, float lastParam, float lookBehind = 1f, float lookAhead = 6f)
        {
            if (SegmentCount == 0) return 0f;

            float bestParam = lastParam;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < SegmentCount; i++)
            {
                Vector3 a = A(i), b = B(i);
                Vector3 ab = b - a;
                float len = ab.magnitude;
                if (len < 1e-5f) continue;

                float t = Mathf.Clamp(Vector3.Dot(position - a, ab) / len, 0f, len);
                float p = startParams[i] + t;
                float delta = loop ? Mathf.DeltaAngle(lastParam / Length * 360f, p / Length * 360f) / 360f * Length
                                   : p - lastParam;
                if (delta < -lookBehind || delta > lookAhead) continue;

                float d = (a + ab / len * t - position).sqrMagnitude;
                if (d < bestDistance)
                {
                    bestDistance = d;
                    bestParam = p;
                }
            }
            return bestParam;
        }

        public Vector3 GetPosition(float param)
        {
            if (points.Count == 0) return transform.position;
            if (SegmentCount == 0) return points[0];

            param = Normalize(param);
            for (int i = SegmentCount - 1; i >= 0; i--)
            {
                if (param < startParams[i]) continue;
                Vector3 a = A(i), b = B(i);
                float len = Vector3.Distance(a, b);
                return len < 1e-5f ? a : Vector3.Lerp(a, b, (param - startParams[i]) / len);
            }
            return points[0];
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.magenta;
            if (points.Count > 1)
            {
                for (int i = 0; i < SegmentCount; i++) Gizmos.DrawLine(A(i), B(i));
                return;
            }
            for (int i = 0; i + 1 < nodes.Count; i++)
                if (nodes[i] && nodes[i + 1]) Gizmos.DrawLine(nodes[i].position, nodes[i + 1].position);
        }
    }
}
