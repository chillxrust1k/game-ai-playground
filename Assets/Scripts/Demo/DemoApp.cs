using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameAI.Demo
{
    /// <summary>
    /// Entry point of the playground: owns the camera, the side panel and the list of scenarios.
    /// Everything in a scenario is created from code, so the scene only holds this component.
    /// </summary>
    public class DemoApp : MonoBehaviour
    {
        [Tooltip("URP Lit material used as a template for all solid objects")]
        public Material litMaterial;
        [Tooltip("Vertex-colour material for lines and trails")]
        public Material lineMaterial;
        public Camera mainCamera;

        const float PanelWidth = 370f;

        readonly Func<Scenario>[] scenarios =
        {
            () => new SeekFleeScenario(),
            () => new PursueEvadeScenario(),
            () => new ArriveAvoidScenario(),
            () => new WanderScenario(),
            () => new PathScenario(),
            () => new BallisticsScenario(),
            () => new AStarScenario(),
        };

        static readonly string[] ShortNames =
            { "Погоня и бегство (Seek / Flee)", "Перехват и уклонение (Pursue / Evade)", "Прибытие и обход (Arrive)", "Блуждание (Wander)", "Следование по пути", "Баллистика", "Поиск пути A*" };

        readonly Dictionary<Color, Material> materialCache = new Dictionary<Color, Material>();
        Scenario current;
        int currentIndex = -1;
        GameObject root;
        Vector2 scroll;
        GUIStyle title, body, small, button, buttonActive, box;
        Texture2D white;
        Font regularFont, boldFont;
        readonly Dictionary<Color, Texture2D> swatches = new Dictionary<Color, Texture2D>();

        /// <summary>1x1 texture of a colour. Drawing it untinted keeps the colour exact in linear space.</summary>
        Texture2D Swatch(Color c)
        {
            if (swatches.TryGetValue(c, out Texture2D t) && t != null) return t;
            t = new Texture2D(1, 1, TextureFormat.RGBA32, false, false);
            t.SetPixel(0, 0, c);
            t.Apply();
            swatches[c] = t;
            return t;
        }
        float scale = 1f;

        void Start()
        {
            if (mainCamera == null) mainCamera = Camera.main;
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = Palette.Background;
            mainCamera.fieldOfView = 42f;
            mainCamera.transform.position = new Vector3(0f, 25f, -19f);
            mainCamera.transform.LookAt(new Vector3(0f, 0f, -0.8f));

            Application.targetFrameRate = 60;
            Load(0);
        }

        public void Load(int index)
        {
            if (root != null) Destroy(root);
            root = new GameObject("Scenario " + ShortNames[index]);
            currentIndex = index;
            current = scenarios[index]();
            current.Build(new DemoFactory(root.transform, litMaterial, lineMaterial, materialCache));
        }

        void Update()
        {
            scale = Mathf.Clamp(Screen.height / 720f, 0.75f, 2f);
            float panel = PanelWidth * scale;
            mainCamera.rect = new Rect(panel / Screen.width, 0f, 1f - panel / Screen.width, 1f);

            for (int i = 0; i < scenarios.Length && i < 9; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) Load(i);
            if (Input.GetKeyDown(KeyCode.R)) Load(currentIndex);

            if (Input.GetMouseButtonDown(0) && Input.mousePosition.x > panel && TryGetGroundPoint(out Vector3 p))
                current.OnGroundClick(p);

            current.Tick();
        }

        bool TryGetGroundPoint(out Vector3 point)
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            var ground = new Plane(Vector3.up, Vector3.zero);
            point = default;
            if (!ground.Raycast(ray, out float t)) return false;
            point = ray.GetPoint(t);
            Vector2 h = Scenario.ArenaHalfSize;
            point.x = Mathf.Clamp(point.x, -h.x + 0.5f, h.x - 0.5f);
            point.z = Mathf.Clamp(point.z, -h.y + 0.5f, h.y - 0.5f);
            return true;
        }

        void EnsureStyles()
        {
            if (white != null && title.fontSize == Mathf.RoundToInt(20 * scale)) return;

            white = Texture2D.whiteTexture;
            // Inter (SIL OFL) ships with the build: the default font has no Cyrillic glyphs in WebGL.
            if (regularFont == null) regularFont = Resources.Load<Font>("Fonts/Inter-Regular");
            if (boldFont == null) boldFont = Resources.Load<Font>("Fonts/Inter-Bold");
            if (regularFont != null) GUI.skin.font = regularFont;
            int fs = Mathf.RoundToInt(14 * scale);
            title = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(20 * scale), fontStyle = FontStyle.Bold, richText = true, wordWrap = true };
            if (boldFont != null) { title.font = boldFont; title.fontStyle = FontStyle.Normal; }
            title.normal.textColor = Color.white;
            body = new GUIStyle(GUI.skin.label) { fontSize = fs, richText = true, wordWrap = true };
            body.normal.textColor = new Color(0.86f, 0.88f, 0.92f);
            small = new GUIStyle(body) { fontSize = Mathf.RoundToInt(12 * scale) };
            small.normal.textColor = new Color(0.62f, 0.66f, 0.74f);
            button = new GUIStyle(GUI.skin.button) { fontSize = fs, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(10, 6, 6, 6) };
            buttonActive = new GUIStyle(button) { fontStyle = FontStyle.Bold };
            if (boldFont != null) { buttonActive.font = boldFont; buttonActive.fontStyle = FontStyle.Normal; }
            buttonActive.normal.textColor = buttonActive.hover.textColor = Palette.Player;
            box = new GUIStyle { padding = new RectOffset(14, 14, 12, 12) };

            GUI.skin.label.fontSize = fs;
            GUI.skin.label.richText = true;
            GUI.skin.label.wordWrap = true;
            GUI.skin.toggle.fontSize = fs;
            GUI.skin.horizontalSlider.fixedHeight = 12 * scale;
            GUI.skin.horizontalSliderThumb.fixedHeight = 12 * scale;
            GUI.skin.horizontalSliderThumb.fixedWidth = 12 * scale;
        }

        void OnGUI()
        {
            if (current == null) return;
            EnsureStyles();
            float panel = PanelWidth * scale;

            GUI.DrawTexture(new Rect(0, 0, panel, Screen.height), Swatch(new Color(0.07f, 0.085f, 0.12f, 1f)));
            GUI.DrawTexture(new Rect(panel - 1, 0, 1, Screen.height), Swatch(new Color(0.2f, 0.23f, 0.3f, 1f)));

            GUILayout.BeginArea(new Rect(0, 0, panel, Screen.height), box);
            scroll = GUILayout.BeginScrollView(scroll);

            GUILayout.Label("Песочница игрового ИИ", title);
            GUILayout.Label("Игровой ИИ на Unity: поведения движения, пути, баллистика и A*", small);
            GUILayout.Space(8 * scale);

            for (int i = 0; i < ShortNames.Length; i++)
            {
                if (GUILayout.Button($"{i + 1}.  {ShortNames[i]}", i == currentIndex ? buttonActive : button))
                    Load(i);
            }

            GUILayout.Space(12 * scale);
            GUILayout.Label(current.Title, title);
            GUILayout.Label(current.Description, body);
            if (!string.IsNullOrEmpty(current.Controls))
            {
                GUILayout.Space(4 * scale);
                GUILayout.Label("<b>" + current.Controls + "</b>", body);
            }

            GUILayout.Space(8 * scale);
            foreach (var (color, label) in current.Legend) LegendRow(color, label);

            GUILayout.Space(10 * scale);
            current.DrawPanel();

            GUILayout.Space(12 * scale);
            GUILayout.Label("Клавиши 1-7: сменить сценарий · R: перезапуск", small);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        void LegendRow(Color color, string label)
        {
            GUILayout.BeginHorizontal();
            Rect r = GUILayoutUtility.GetRect(14 * scale, 14 * scale, GUILayout.Width(14 * scale), GUILayout.Height(18 * scale));
            GUI.DrawTexture(new Rect(r.x, r.y + 3 * scale, 12 * scale, 12 * scale), Swatch(color));
            GUILayout.Label(label, small);
            GUILayout.EndHorizontal();
        }
    }
}
