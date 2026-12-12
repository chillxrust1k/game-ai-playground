using System.Collections.Generic;
using UnityEngine;

namespace GameAI.Demo
{
    /// <summary>Builds the primitive-based visuals used by every scenario.</summary>
    public class DemoFactory
    {
        public readonly Transform root;
        readonly Material lit;
        readonly Material line;
        readonly Dictionary<Color, Material> litCache;

        public DemoFactory(Transform root, Material lit, Material line, Dictionary<Color, Material> cache)
        {
            this.root = root;
            this.lit = lit;
            this.line = line;
            litCache = cache;
        }

        public static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

        public Material Lit(Color c)
        {
            if (litCache.TryGetValue(c, out Material m) && m != null) return m;
            m = new Material(lit);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            m.color = c;
            litCache[c] = m;
            return m;
        }

        public GameObject Primitive(PrimitiveType type, string name, Color color, Vector3 position, Vector3 scale,
            Transform parent = null, bool keepCollider = false)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = Lit(color);
            return go;
        }

        public GameObject Empty(string name, Vector3 position, Transform parent = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.localPosition = position;
            return go;
        }

        /// <summary>Capsule body with a white "nose" that shows the orientation.</summary>
        public Agent Agent(string name, Color color, Vector3 position, float maxSpeed = 5f, float maxAcceleration = 12f,
            float size = 1f)
        {
            GameObject go = Empty(name, position);
            Primitive(PrimitiveType.Capsule, "Body", color, new Vector3(0f, 0.5f * size, 0f),
                new Vector3(0.8f, 0.5f, 0.8f) * size, go.transform);
            Primitive(PrimitiveType.Cube, "Nose", Color.white, new Vector3(0f, 0.65f * size, 0.38f * size),
                new Vector3(0.25f, 0.18f, 0.3f) * size, go.transform);

            var agent = go.AddComponent<Agent>();
            agent.maxSpeed = maxSpeed;
            agent.maxAcceleration = maxAcceleration;
            return agent;
        }

        public GameObject Marker(string name, Color color, Vector3 position, float size = 0.5f,
            PrimitiveType type = PrimitiveType.Sphere)
        {
            return Primitive(type, name, color, position, Vector3.one * size);
        }

        public GameObject Wall(Vector3 center, Vector3 size, Color color)
        {
            return Primitive(PrimitiveType.Cube, "Wall", color, center, size, null, keepCollider: true);
        }

        public LineRenderer Line(string name, Color color, float width, Transform parent = null)
        {
            GameObject go = Empty(name, Vector3.zero, parent);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = line;
            lr.startColor = lr.endColor = color;
            lr.startWidth = lr.endWidth = width;
            lr.useWorldSpace = true;
            lr.numCapVertices = 2;
            lr.numCornerVertices = 2;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.positionCount = 0;
            return lr;
        }

        public static void SetPolyline(LineRenderer lr, IReadOnlyList<Vector3> points, float y = 0.05f, bool loop = false)
        {
            lr.loop = loop;
            lr.positionCount = points.Count;
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 p = points[i];
                p.y = y;
                lr.SetPosition(i, p);
            }
        }

        public static void SetCircle(LineRenderer lr, Vector3 center, float radius, int segments = 48, float y = 0.05f)
        {
            lr.loop = true;
            lr.positionCount = segments;
            for (int i = 0; i < segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                lr.SetPosition(i, new Vector3(center.x + Mathf.Cos(a) * radius, y, center.z + Mathf.Sin(a) * radius));
            }
        }

        public TrailRenderer Trail(GameObject go, Color color, float time = 1.5f, float width = 0.15f)
        {
            var tr = go.AddComponent<TrailRenderer>();
            tr.sharedMaterial = line;
            tr.time = time;
            tr.startWidth = width;
            tr.endWidth = 0f;
            tr.startColor = color;
            tr.endColor = new Color(color.r, color.g, color.b, 0f);
            tr.minVertexDistance = 0.1f;
            tr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return tr;
        }

        /// <summary>Ground with a subtle grid and a low border.</summary>
        public void Arena(Vector2 halfSize, Color ground, Color grid, Color border)
        {
            Primitive(PrimitiveType.Plane, "Ground", ground, Vector3.zero,
                new Vector3(halfSize.x * 0.2f, 1f, halfSize.y * 0.2f));

            Transform gridRoot = Empty("Grid", Vector3.zero).transform;
            for (float x = -halfSize.x + 2f; x < halfSize.x; x += 2f)
                SetPolyline(Line("Grid", grid, 0.03f, gridRoot),
                    new[] { new Vector3(x, 0, -halfSize.y), new Vector3(x, 0, halfSize.y) }, 0.01f);
            for (float z = -halfSize.y + 2f; z < halfSize.y; z += 2f)
                SetPolyline(Line("Grid", grid, 0.03f, gridRoot),
                    new[] { new Vector3(-halfSize.x, 0, z), new Vector3(halfSize.x, 0, z) }, 0.01f);

            const float t = 0.3f, h = 0.4f;
            Primitive(PrimitiveType.Cube, "Border", border, new Vector3(0, h / 2, halfSize.y + t / 2), new Vector3(halfSize.x * 2 + t * 2, h, t));
            Primitive(PrimitiveType.Cube, "Border", border, new Vector3(0, h / 2, -halfSize.y - t / 2), new Vector3(halfSize.x * 2 + t * 2, h, t));
            Primitive(PrimitiveType.Cube, "Border", border, new Vector3(halfSize.x + t / 2, h / 2, 0), new Vector3(t, h, halfSize.y * 2));
            Primitive(PrimitiveType.Cube, "Border", border, new Vector3(-halfSize.x - t / 2, h / 2, 0), new Vector3(t, h, halfSize.y * 2));
        }

        public static Vector3 RandomPoint(Vector2 halfSize, float margin)
        {
            return new Vector3(Random.Range(-halfSize.x + margin, halfSize.x - margin), 0f,
                Random.Range(-halfSize.y + margin, halfSize.y - margin));
        }
    }
}
