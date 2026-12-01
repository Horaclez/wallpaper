using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using LiteWall3D.Engine;

namespace LiteWall3D.Scenes
{
    /// <summary>
    /// Escena 4: Jardín de Cristales — Cúmulo mineral hexagonal con rotación suave y partículas flotantes.
    /// </summary>
    public class CrystalGardenScene : IWallpaperScene
    {
        public string Id => "cristales";
        public string DisplayName => "Jardín de Cristales";
        public string Subtitle => "Prismas hexagonales minimalistas sobre pedestal geométrico";

        private PerspectiveCamera? _camera;
        private RotateTransform3D? _clusterSpin;
        private readonly List<(TranslateTransform3D motes, double baseY, double speed, double phase)> _motes = new();

        public void Build(Model3DGroup rootGroup, PerspectiveCamera camera)
        {
            _camera = camera;
            _camera.Position = new Point3D(0, 2.6, 9.5);
            _camera.LookDirection = new Vector3D(0, -0.22, -1);
            _camera.UpDirection = new Vector3D(0, 1, 0);
            _camera.FieldOfView = 42;
            _motes.Clear();

            rootGroup.Children.Add(new AmbientLight(Color.FromRgb(52, 66, 86)));
            rootGroup.Children.Add(new DirectionalLight(Color.FromRgb(220, 240, 255), new Vector3D(-0.5, -1.0, -0.4)));
            rootGroup.Children.Add(new PointLight(Color.FromRgb(56, 189, 248), new Point3D(0, 1.5, 0.5)) { Range = 8.0 });

            var cluster = new Model3DGroup();
            _clusterSpin = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), 0));
            cluster.Transform = _clusterSpin;

            // Pedestal hexagonal oscuro
            var pedestal = LowPolyBuilder.CreateCrystalPrism(2.2, 1.95, 0.45, 0.0, 6, Color.FromRgb(30, 41, 59));
            pedestal.Transform = new TranslateTransform3D(0, -0.45, 0);
            cluster.Children.Add(pedestal);

            // Cristales principales con inclinaciones orgánicas
            AddCrystal(cluster, 0.0, 0.0, 0.0, 0.42, 0.32, 2.1, 0.65, 0, 0, Color.FromRgb(45, 212, 191));
            AddCrystal(cluster, -0.68, 0.0, 0.35, 0.30, 0.22, 1.45, 0.45, 14, -12, Color.FromRgb(56, 189, 248));
            AddCrystal(cluster, 0.65, 0.0, 0.28, 0.32, 0.24, 1.55, 0.48, -12, 15, Color.FromRgb(129, 140, 248));
            AddCrystal(cluster, 0.15, 0.0, -0.68, 0.28, 0.20, 1.35, 0.42, -16, -8, Color.FromRgb(94, 234, 212));
            AddCrystal(cluster, -0.45, 0.0, -0.55, 0.22, 0.16, 0.95, 0.32, 18, 10, Color.FromRgb(167, 139, 250));
            AddCrystal(cluster, 0.52, 0.0, -0.45, 0.20, 0.15, 0.88, 0.30, -14, 16, Color.FromRgb(34, 211, 238));

            rootGroup.Children.Add(cluster);

            // Motas luminosas ascendiendo suavemente
            var rnd = new Random(12);
            for (int i = 0; i < 14; i++)
            {
                var mote = LowPolyBuilder.CreateOctahedron(0.06, Color.FromRgb(94, 234, 212), emissive: true);
                double x = (rnd.NextDouble() - 0.5) * 4.2;
                double y = 0.2 + rnd.NextDouble() * 2.6;
                double z = (rnd.NextDouble() - 0.5) * 4.2;
                var tr = new TranslateTransform3D(x, y, z);
                mote.Transform = tr;
                rootGroup.Children.Add(mote);
                _motes.Add((tr, y, 0.8 + rnd.NextDouble() * 0.9, rnd.NextDouble() * 6.28));
            }
        }

        private static void AddCrystal(Model3DGroup parent, double x, double y, double z, double rB, double rT, double h, double tip, double tiltX, double tiltZ, Color color)
        {
            var c = LowPolyBuilder.CreateCrystalPrism(rB, rT, h, tip, 6, color, emissive: true);
            var tg = new Transform3DGroup();
            tg.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0), tiltX)));
            tg.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), tiltZ)));
            tg.Children.Add(new TranslateTransform3D(x, y, z));
            c.Transform = tg;
            parent.Children.Add(c);
        }

        public void Update(double elapsedSeconds, double deltaSeconds, double mouseX, double mouseY, string mood)
        {
            if (_clusterSpin?.Rotation is AxisAngleRotation3D rot)
                rot.Angle = (elapsedSeconds * 10.0) % 360.0;

            foreach (var (motes, baseY, speed, phase) in _motes)
            {
                motes.OffsetY = baseY + Math.Sin(elapsedSeconds * speed + phase) * 0.25;
            }

            if (_camera != null)
            {
                double cx = mouseX * 1.25;
                double cy = 2.6 + mouseY * 0.75;
                _camera.Position = new Point3D(cx, cy, 9.5);
                _camera.LookDirection = new Vector3D(-cx * 0.75, -cy * 0.8, -9.5);
            }
        }

        public Brush GetSkyBrush(string mood)
        {
            return mood switch
            {
                "dia" => new LinearGradientBrush(Color.FromRgb(22, 42, 64), Color.FromRgb(48, 84, 112), 90),
                "atardecer" => new LinearGradientBrush(Color.FromRgb(28, 16, 42), Color.FromRgb(74, 34, 72), 90),
                _ => new LinearGradientBrush(Color.FromRgb(10, 15, 26), Color.FromRgb(20, 32, 52), 90)
            };
        }
    }
}
