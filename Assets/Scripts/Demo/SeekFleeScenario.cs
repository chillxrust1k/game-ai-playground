using GameAI.Movement;
using UnityEngine;

namespace GameAI.Demo
{
    public class SeekFleeScenario : Scenario
    {
        public override string Title => "Seek, Flee и простое решение";
        public override string Description =>
            "Seek: каждый кадр ускоряется прямо к цели на полной мощности. Тормозить он не умеет, поэтому проскакивает цель и кружит вокруг неё.\n" +
            "\n" +
            "Leave (бегство с радиусами): внутри малого радиуса удирает на полной скорости, ближе к большому кругу замедляется, за ним успокаивается и стоит.\n" +
            "\n" +
            "Фиолетовый агент принимает простое решение. Пока ты далеко, он преследует (Pursue), а когда подходишь ближе 4 м, уклоняется (Evade). Чтобы он не дёргался на границе, обратно он переключается только после 6 м (гистерезис).";
        public override string Controls => "WASD / стрелки: двигать жёлтого игрока";

        public override (Color color, string label)[] Legend => new[]
        {
            (Palette.Player, "Ты (игрок)"),
            (Palette.Red, "Seek"),
            (Palette.Blue, "Leave: бегство с радиусами"),
            (Palette.Purple, "Переключение Pursue / Evade"),
        };

        DistanceSwitch decision;
        LineRenderer dangerCircle, switchCircle;
        Transform player, fleer;

        protected override void OnBuild()
        {
            GameObject p = F.Primitive(PrimitiveType.Capsule, "Player", Palette.Player, Vector3.zero,
                new Vector3(0.9f, 0.55f, 0.9f));
            p.transform.position = new Vector3(0f, 0.55f, -2f);
            p.AddComponent<KeyboardMover>();
            p.AddComponent<VelocityTracker>();
            player = p.transform;

            Agent seeker = F.Agent("Seek", Palette.Red, new Vector3(-10f, 0f, 6f), 4.5f, 9f);
            Contain(seeker);
            seeker.gameObject.AddComponent<Seek>().target = p;
            F.Trail(seeker.gameObject, Palette.Red, 1.2f);

            Agent leaver = F.Agent("Leave", Palette.Blue, new Vector3(4f, 0f, 1f), 5.5f, 14f);
            Contain(leaver);
            var leave = leaver.gameObject.AddComponent<Leave>();
            leave.target = p;
            leave.escapeRadius = 3f;
            leave.dangerRadius = 7f;
            fleer = leaver.transform;
            F.Trail(leaver.gameObject, Palette.Blue, 1.2f);

            Agent sw = F.Agent("Switch", Palette.Purple, new Vector3(10f, 0f, -6f), 4f, 10f);
            Contain(sw);
            var evade = sw.gameObject.AddComponent<Evade>();
            evade.target = p;
            var pursue = sw.gameObject.AddComponent<Pursue>();
            pursue.target = p;
            decision = sw.gameObject.AddComponent<DistanceSwitch>();
            decision.watched = player;
            decision.farBehaviour = pursue;
            decision.nearBehaviour = evade;
            decision.switchDistance = 4f;
            decision.hysteresis = 2f;
            F.Trail(sw.gameObject, Palette.Purple, 1.2f);

            dangerCircle = F.Line("Danger radius", Palette.Blue * 0.7f, 0.05f);
            switchCircle = F.Line("Switch radius", Palette.Purple * 0.7f, 0.05f);
        }

        public override void Tick()
        {
            DemoFactory.SetCircle(dangerCircle, player.position, 7f);
            DemoFactory.SetCircle(switchCircle, decision.transform.position, decision.switchDistance);
        }

        public override void DrawPanel()
        {
            GUILayout.Label("Фиолетовый: " + (decision.IsNear ? "<b>уклоняется</b> (ты слишком близко)" : "<b>преследует</b>"));
            float d = Vector3.Distance(player.position, fleer.position);
            GUILayout.Label($"До синего агента: {d:0.0} м");
        }
    }
}
