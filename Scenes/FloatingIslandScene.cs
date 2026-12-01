using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using LiteWall3D.Engine;

namespace LiteWall3D.Scenes
{
    /// <summary>
    /// Escena 1: Isla Flotante Low-Poly con monolito brillante, pinos geométricos y piedras orbitales.
    /// </summary>
    public class FloatingIslandScene : IWallpaperScene
    {
        public string Id => "isla";
        public string DisplayName => "Isla Zen Low-Poly";
        public string Subtitle => "Isla flotante con cristal luminoso, árboles geométricos y nubes";

        private PerspectiveCamera? _camera;
        private TranslateTransform3D? _islandBob;
        private RotateTransform3D? _islandSlowSpin;
        private TranslateTransform3D? _crystalBob;
        private RotateTransform3D? _crystalSpin;
        private readonly List<(RotateTransform3D orbit, TranslateTransform3D bob, double speed, double phase)> _pebbles = new();
        private readonly List<(TranslateTransform3D move, double baseX, double speed, double range)> _clouds = new();
        private AmbientLight? _ambientLight;
        private DirectionalLight? _sunLight;
        private PointLight? _crystalLight;

        public void Build(Model3DGroup rootGroup, PerspectiveCamera camera)
        {
            _camera = camera;
            _camera.Position = new Point3D(0, 3.2, 11.5);
            _camera.LookDirection = new Vector3D(0, -0.25, -1);
            _camera.UpDirection = new Vector3D(0, 1, 0);
            _camera.FieldOfView = 42;

            _pebbles.Clear();
            _clouds.Clear();

            _ambientLight = new AmbientLight(Color.FromRgb(75, 95, 115));
            _sunLight = new DirectionalLight(Color.FromRgb(255, 240, 215), new Vector3D(-0.6, -1.0, -0.5));
            _crystalLight = new PointLight(Color.FromRgb(45, 212, 191), new Point3D(0, 1.8, 0))
            {
                Range = 9.0,
                ConstantAttenuation = 0.4,
                LinearAttenuation = 0.25
            };

            rootGroup.Children.Add(_ambientLight);
            rootGroup.Children.Add(_sunLight);
            rootGroup.Children.Add(_crystalLight);

            // Grupo principal de la isla flotante
            var islandGroup = new Model3DGroup();
            _islandBob = new TranslateTransform3D();
            _islandSlowSpin = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), 0));
            var islandTransform = new Transform3DGroup();
            islandTransform.Children.Add(_islandSlowSpin);
            islandTransform.Children.Add(_islandBob);
            islandGroup.Transform = islandTransform;

            // 1. Base rocosa invertida (faceted low-poly)
            islandGroup.Children.Add(BuildIslandRock());

            // 2. Capa superior de pasto
            islandGroup.Children.Add(BuildGrassCap());

            // 3. Monolito de cristal central flotante
            var crystal = LowPolyBuilder.CreateCrystalPrism(0.32, 0.24, 1.1, 0.45, 6, Color.FromRgb(45, 212, 191), emissive: true);
            _crystalSpin = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), 0));
            _crystalBob = new TranslateTransform3D(0, 0.85, 0);
            var crystalT = new Transform3DGroup();
            crystalT.Children.Add(_crystalSpin);
            crystalT.Children.Add(_crystalBob);
            crystal.Transform = crystalT;
            islandGroup.Children.Add(crystal);

            // 4. Pinos low-poly minimalistas
            AddTree(islandGroup, -1.45, 0.25, 0.65, 0.85);
            AddTree(islandGroup, -0.95, 0.25, 1.15, 0.62);
            AddTree(islandGroup, 1.35, 0.25, -0.75, 0.92);
            AddTree(islandGroup, 1.65, 0.25, 0.35, 0.58);
            AddTree(islandGroup, -0.35, 0.25, -1.35, 0.72);

            // 5. Piedras orbitales alrededor de la isla
            var rnd = new Random(42);
            for (int i = 0; i < 6; i++)
            {
                double angle = i * (360.0 / 6.0);
                double dist = 3.1 + (i % 3) * 0.45;
                double yOff = -0.6 + (i % 2) * 0.9;
                var pebble = LowPolyBuilder.CreateOctahedron(0.14 + (i % 3) * 0.05, Color.FromRgb(100, 116, 139));
                var localOffset = new TranslateTransform3D(dist, yOff, 0);
                var orbitRot = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), angle));
                var bob = new TranslateTransform3D();

                var tg = new Transform3DGroup();
                tg.Children.Add(localOffset);
                tg.Children.Add(orbitRot);
                tg.Children.Add(bob);
                pebble.Transform = tg;

                islandGroup.Children.Add(pebble);
                _pebbles.Add((orbitRot, bob, 8.0 + rnd.NextDouble() * 8.0, i * 1.1));
            }

            rootGroup.Children.Add(islandGroup);

            // 6. Nubes minimalistas flotantes
            AddCloud(rootGroup, -3.5, 2.3, -2.5, 1.0, 0.18, 1.4);
            AddCloud(rootGroup, 3.2, 2.7, -3.2, 1.2, -0.14, 1.6);
            AddCloud(rootGroup, 0.4, 3.1, -4.5, 0.85, 0.12, 1.2);
        }

        private static GeometryModel3D BuildIslandRock()
        {
            var mesh = new MeshGeometry3D();
            int sides = 9;
            Point3D[] topRing = new Point3D[sides];
            Point3D[] midRing = new Point3D[sides];
            var rnd = new Random(7);

            for (int i = 0; i < sides; i++)
            {
                double a = (2.0 * Math.PI * i) / sides;
                double rTop = 2.45 + (rnd.NextDouble() - 0.5) * 0.35;
                double rMid = 1.55 + (rnd.NextDouble() - 0.5) * 0.35;
                topRing[i] = new Point3D(Math.Cos(a) * rTop, 0.0, Math.Sin(a) * rTop);
                midRing[i] = new Point3D(Math.Cos(a + 0.18) * rMid, -1.25 + (rnd.NextDouble() - 0.5) * 0.25, Math.Sin(a + 0.18) * rMid);
            }

            Point3D tip = new(0.08, -2.75, -0.05);

            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                LowPolyBuilder.AddFlatQuad(mesh, topRing[i], topRing[next], midRing[next], midRing[i]);
                LowPolyBuilder.AddFlatTriangle(mesh, midRing[i], midRing[next], tip);
            }

            return LowPolyBuilder.BuildModel(mesh, Color.FromRgb(82, 96, 112), false);
        }

        private static GeometryModel3D BuildGrassCap()
        {
            var mesh = new MeshGeometry3D();
            int sides = 9;
            Point3D[] botRing = new Point3D[sides];
            Point3D[] topRing = new Point3D[sides];
            var rnd = new Random(7);

            for (int i = 0; i < sides; i++)
            {
                double a = (2.0 * Math.PI * i) / sides;
                double r = 2.52 + (rnd.NextDouble() - 0.5) * 0.35;
                botRing[i] = new Point3D(Math.Cos(a) * r, 0.0, Math.Sin(a) * r);
                topRing[i] = new Point3D(Math.Cos(a) * (r * 0.94), 0.28, Math.Sin(a) * (r * 0.94));
            }

            Point3D center = new(0, 0.32, 0);
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                LowPolyBuilder.AddFlatQuad(mesh, botRing[i], botRing[next], topRing[next], topRing[i]);
                LowPolyBuilder.AddFlatTriangle(mesh, topRing[i], topRing[next], center);
            }

            return LowPolyBuilder.BuildModel(mesh, Color.FromRgb(52, 168, 128), false);
        }

        private static void AddTree(Model3DGroup parent, double x, double y, double z, double scale)
        {
            var tree = new Model3DGroup();
            var trunk = LowPolyBuilder.CreateLowPolyCone(0.11 * scale, 0.45 * scale, 5, Color.FromRgb(120, 85, 62));
            var tier1 = LowPolyBuilder.CreateLowPolyCone(0.45 * scale, 0.75 * scale, 6, Color.FromRgb(34, 139, 108));
            tier1.Transform = new TranslateTransform3D(0, 0.30 * scale, 0);
            var tier2 = LowPolyBuilder.CreateLowPolyCone(0.34 * scale, 0.65 * scale, 6, Color.FromRgb(45, 165, 126));
            tier2.Transform = new TranslateTransform3D(0, 0.68 * scale, 0);

            tree.Children.Add(trunk);
            tree.Children.Add(tier1);
            tree.Children.Add(tier2);
            tree.Transform = new TranslateTransform3D(x, y, z);
            parent.Children.Add(tree);
        }

        private void AddCloud(Model3DGroup root, double x, double y, double z, double scale, double speed, double range)
        {
            var cloud = new Model3DGroup();
            var c1 = LowPolyBuilder.CreateIcosahedron(0.42 * scale, Color.FromRgb(226, 238, 248));
            var c2 = LowPolyBuilder.CreateIcosahedron(0.32 * scale, Color.FromRgb(212, 228, 242));
            c2.Transform = new TranslateTransform3D(0.38 * scale, -0.06 * scale, 0.05);
            var c3 = LowPolyBuilder.CreateIcosahedron(0.28 * scale, Color.FromRgb(218, 232, 245));
            c3.Transform = new TranslateTransform3D(-0.34 * scale, -0.08 * scale, -0.04);

            cloud.Children.Add(c1);
            cloud.Children.Add(c2);
            cloud.Children.Add(c3);

            var move = new TranslateTransform3D(x, y, z);
            cloud.Transform = move;
            root.Children.Add(cloud);
            _clouds.Add((move, x, speed, range));
        }

        public void Update(double elapsedSeconds, double deltaSeconds, double mouseX, double mouseY, string mood)
        {
            ApplyLightingMood(mood);

            if (_islandBob != null)
                _islandBob.OffsetY = Math.Sin(elapsedSeconds * 1.1) * 0.22;

            if (_islandSlowSpin?.Rotation is AxisAngleRotation3D islRot)
                islRot.Angle = (elapsedSeconds * 4.5) % 360.0;

            if (_crystalBob != null)
                _crystalBob.OffsetY = 0.85 + Math.Sin(elapsedSeconds * 2.1) * 0.14;

            if (_crystalSpin?.Rotation is AxisAngleRotation3D cryRot)
                cryRot.Angle = (elapsedSeconds * 28.0) % 360.0;

            foreach (var (orbit, bob, speed, phase) in _pebbles)
            {
                if (orbit.Rotation is AxisAngleRotation3D rot)
                    rot.Angle = (elapsedSeconds * speed + phase * 30.0) % 360.0;
                bob.OffsetY = Math.Sin(elapsedSeconds * 1.8 + phase) * 0.15;
            }

            foreach (var (move, baseX, speed, range) in _clouds)
            {
                move.OffsetX = baseX + Math.Sin(elapsedSeconds * speed) * range;
            }

            if (_camera != null)
            {
                double cx = mouseX * 1.35;
                double cy = 3.2 + mouseY * 0.85;
                _camera.Position = new Point3D(cx, cy, 11.5);
                _camera.LookDirection = new Vector3D(-cx * 0.85, -cy * 0.78, -11.5);
            }
        }

        private void ApplyLightingMood(string mood)
        {
            if (_ambientLight == null || _sunLight == null || _crystalLight == null) return;
            switch (mood)
            {
                case "dia":
                    _ambientLight.Color = Color.FromRgb(110, 135, 160);
                    _sunLight.Color = Color.FromRgb(255, 250, 235);
                    _crystalLight.Color = Color.FromRgb(45, 212, 191);
                    break;
                case "atardecer":
                    _ambientLight.Color = Color.FromRgb(115, 78, 95);
                    _sunLight.Color = Color.FromRgb(255, 158, 102);
                    _crystalLight.Color = Color.FromRgb(244, 114, 182);
                    break;
                default: // noche
                    _ambientLight.Color = Color.FromRgb(48, 65, 92);
                    _sunLight.Color = Color.FromRgb(140, 175, 235);
                    _crystalLight.Color = Color.FromRgb(45, 212, 191);
                    break;
            }
        }

        public Brush GetSkyBrush(string mood)
        {
            return mood switch
            {
                "dia" => new LinearGradientBrush(Color.FromRgb(28, 78, 128), Color.FromRgb(125, 185, 222), 90),
                "atardecer" => new LinearGradientBrush(Color.FromRgb(36, 24, 56), Color.FromRgb(194, 88, 92), 90),
                _ => new LinearGradientBrush(Color.FromRgb(10, 16, 28), Color.FromRgb(24, 42, 64), 90)
            };
        }
    }
}
