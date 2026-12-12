using UnityEngine;

namespace GameAI.Demo
{
    /// <summary>One demo. Builds its objects under the factory root, which is destroyed on switch.</summary>
    public abstract class Scenario
    {
        public static readonly Vector2 ArenaHalfSize = new Vector2(14f, 9f);

        public abstract string Title { get; }
        public abstract string Description { get; }
        public virtual string Controls => "";

        protected DemoFactory F { get; private set; }
        protected Transform Root => F.root;

        public void Build(DemoFactory factory)
        {
            F = factory;
            F.Arena(ArenaHalfSize, Palette.Ground, Palette.Grid, Palette.Border);
            OnBuild();
        }

        protected abstract void OnBuild();
        public virtual void Tick() { }
        public virtual void OnGroundClick(Vector3 point) { }
        /// <summary>Extra IMGUI controls and stats, drawn inside the side panel.</summary>
        public virtual void DrawPanel() { }

        protected Movement.Containment Contain(Agent a, float margin = 1.5f)
        {
            var c = a.gameObject.AddComponent<Movement.Containment>();
            c.halfSize = ArenaHalfSize;
            c.margin = margin;
            return c;
        }

        public virtual (Color color, string label)[] Legend => System.Array.Empty<(Color, string)>();
    }

    public static class Palette
    {
        public static readonly Color Background = DemoFactory.Hex("#151a24");
        public static readonly Color Ground = DemoFactory.Hex("#262d3b");
        public static readonly Color Grid = DemoFactory.Hex("#323a4b");
        public static readonly Color Border = DemoFactory.Hex("#46506a");
        public static readonly Color Wall = DemoFactory.Hex("#5a6684");

        public static readonly Color Player = DemoFactory.Hex("#ffd166");
        public static readonly Color Red = DemoFactory.Hex("#ef5b5b");
        public static readonly Color Orange = DemoFactory.Hex("#f4a259");
        public static readonly Color Blue = DemoFactory.Hex("#4ea8de");
        public static readonly Color Teal = DemoFactory.Hex("#43c6ac");
        public static readonly Color Green = DemoFactory.Hex("#8bd450");
        public static readonly Color Purple = DemoFactory.Hex("#b388eb");
        public static readonly Color Grey = DemoFactory.Hex("#9aa3b5");
        public static readonly Color Pink = DemoFactory.Hex("#f78fb3");

        public static readonly Color[] Agents = { Red, Orange, Blue, Teal, Green, Purple, Pink, Player };
    }
}
