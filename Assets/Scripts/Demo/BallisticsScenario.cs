using GameAI.Ballistics;
using UnityEngine;

namespace GameAI.Demo
{
    public class BallisticsScenario : Scenario
    {
        public override string Title => "Баллистика: попасть в движущуюся цель";
        public override string Description =>
            "Турель стреляет с постоянной скоростью снаряда, а угол подбирает из уравнения полёта под гравитацией: tg α = (v² ± √(v⁴ − g(g·x² + 2·y·v²))) / (g·x). Плюс даёт навесную дугу, минус даёт настильную. Если корень отрицательный, цель вне досягаемости.\n" +
            "\n" +
            "Цель движется, поэтому турель упреждает: оценивает время полёта, прикидывает, где цель будет через это время, пересчитывает угол и повторяет несколько раз. Красная точка показывает, куда целится турель. Выключи прогноз, и снаряды будут падать позади цели.";
        public override string Controls => "Пробел или клик: выстрел";

        public override (Color color, string label)[] Legend => new[]
        {
            (Palette.Grey, "Турель"),
            (Palette.Green, "Движущаяся цель"),
            (Palette.Orange, "Снаряд"),
            (Palette.Red, "Точка прицеливания (прогноз)"),
        };

        ProjectileShooter shooter;
        Transform barrel;
        GameObject aimMarker;
        TargetMovement movement;

        protected override void OnBuild()
        {
            GameObject turret = F.Empty("Турель", new Vector3(-11f, 0f, 0f));
            F.Primitive(PrimitiveType.Cylinder, "Base", Palette.Wall, new Vector3(0, 0.5f, 0), new Vector3(1.6f, 0.5f, 1.6f), turret.transform);
            GameObject pivot = F.Empty("Pivot", new Vector3(0, 1.2f, 0), turret.transform);
            F.Primitive(PrimitiveType.Sphere, "Head", Palette.Grey, Vector3.zero, Vector3.one * 1.1f, pivot.transform);
            F.Primitive(PrimitiveType.Cube, "Barrel", Palette.Grey, new Vector3(0, 0, 0.8f), new Vector3(0.3f, 0.3f, 1.4f), pivot.transform);
            barrel = pivot.transform;

            GameObject target = F.Empty("Target", new Vector3(5f, 0.6f, 0f));
            F.Primitive(PrimitiveType.Cube, "Body", Palette.Green, Vector3.zero, new Vector3(1.2f, 1.2f, 1.2f), target.transform);
            movement = target.AddComponent<TargetMovement>();
            movement.amplitude = new Vector2(6f, 6.5f);
            target.AddComponent<VelocityTracker>().smoothing = 0.3f;
            F.Trail(target, Palette.Green, 1f, 0.3f);

            GameObject muzzle = F.Empty("Muzzle", new Vector3(0, 1.2f, 0), turret.transform);
            shooter = muzzle.AddComponent<ProjectileShooter>();
            shooter.target = target.transform;
            shooter.speed = 18f;
            shooter.fireInterval = 0.9f;
            shooter.projectileFactory = CreateProjectile;

            aimMarker = F.Marker("Aim", Palette.Red, Vector3.zero, 0.4f);
        }

        GameObject CreateProjectile()
        {
            GameObject p = F.Marker("Снаряд", Palette.Orange, Vector3.zero, 0.35f);
            F.Trail(p, Palette.Orange, 0.6f, 0.15f);
            p.AddComponent<Projectile>().hitRadius = 0.95f;
            return p;
        }

        public override void OnGroundClick(Vector3 point) => Fire();

        void Fire()
        {
            if (shooter.Fire()) AimBarrel();
        }

        void AimBarrel()
        {
            Vector3 aim = shooter.LastAimPoint;
            aimMarker.transform.position = new Vector3(aim.x, 0.05f, aim.z);
            if (BallisticAiming.TryGetLaunchDirection(shooter.transform.position, aim, shooter.speed, shooter.highArc,
                    out Vector3 dir, out _))
                barrel.rotation = Quaternion.LookRotation(dir);
        }

        int lastShots;

        public override void Tick()
        {
            if (Input.GetKeyDown(KeyCode.Space)) Fire();
            if (shooter.Shots != lastShots)
            {
                lastShots = shooter.Shots;
                AimBarrel();
            }
        }

        public override void DrawPanel()
        {
            bool high = GUILayout.Toggle(shooter.highArc, " Навесная дуга");
            bool lead = GUILayout.Toggle(shooter.leadTarget, " Упреждать движение цели");
            shooter.autoFire = GUILayout.Toggle(shooter.autoFire, " Автоогонь");
            if (high != shooter.highArc || lead != shooter.leadTarget)
            {
                shooter.highArc = high;
                shooter.leadTarget = lead;
                shooter.ResetStats();
            }
            GUILayout.Label($"Скорость снаряда: {shooter.speed:0} м/с");
            float s = GUILayout.HorizontalSlider(shooter.speed, 14f, 26f);
            if (!Mathf.Approximately(s, shooter.speed)) { shooter.speed = s; shooter.ResetStats(); }
            GUILayout.Label($"Скорость цели: x{movement.speedMultiplier:0.0}");
            movement.speedMultiplier = GUILayout.HorizontalSlider(movement.speedMultiplier, 0.2f, 2f);

            int shots = shooter.Shots, hits = shooter.Hits;
            GUILayout.Label($"Попаданий: <b>{hits}</b> из {shots}   ({(shots > 0 ? 100f * hits / shots : 0f):0}%)");
        }
    }
}
