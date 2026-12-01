using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using LiteWall3D.Engine;

namespace LiteWall3D.Scenes
{
    /// <summary>
    /// Escena 3: Monolitos Orbitales — Escultura cinética minimalista con anillos y satélites geométricos.
    /// </summary>
    public class OrbitalMonolithScene : IWallpaperScene
    {
        public string Id => "orbital";
        public string DisplayName => "Monolitos Orbitales";
        public string Subtitle => "Núcleo icosaédrico con anillos cinéticos y partículas 3D";

        private PerspectiveCamera? _camera;
        private RotateTransform3D? _coreRotY;
        private RotateTransform3D? _coreRotX;
        private RotateTransform3D? _ring1Rot;
        private RotateTransform3D? _ring2Rot;
        private readonly List<(RotateTransform3D orbit, double speed, double offset)> _satellites = new();
        private PointLight? _coreLight;

        public void Build(Model3DGroup rootGroup, PerspectiveCamera camera)
        {
            _camera = camera;
            _camera.Position = new Point3D(0, 0.8, 10.5);
            _camera.LookDirection = new Vector3D(0, -0.07, -1);
            _camera.UpDirection = new Vector3D(0, 1, 0);
            _camera.FieldOfView = 42;
            _satellites.Clear();

            rootGroup.Children.Add(new AmbientLight(Color.FromRgb(42, 54, 72)));
            rootGroup.Children.Add(new DirectionalLight(Color.FromRgb(190, 220, 255), new Vector3D(-0.5, -0.8, -0.6)));
            _coreLight = new PointLight(Color.FromRgb(45, 212, 191), new Point3D(0, 0, 0))
            {
                Range = 12.0,
                ConstantAttenuation = 0.3,
                LinearAttenuation = 0.2
            };
            rootGroup.Children.Add(_coreLight);

            // Núcleo central
            var core = LowPolyBuilder.CreateIcosahedron(1.15, Color.FromRgb(45, 212, 191), emissive: true);
            _coreRotY = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), 0));
            _coreRotX = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0), 18));
            var coreT = new Transform3DGroup();
            coreT.Children.Add(_coreRotY);
            coreT.Children.Add(_coreRotX);
            core.Transform = coreT;
            rootGroup.Children.Add(core);

            // Anillo interior inclinado
            var ring1 = LowPolyBuilder.CreateTorusRing(2.15, 0.055, 28, 6, Color.FromRgb(148, 163, 184));
            _ring1Rot = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), 0));
            var r1Tilt = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 26));
            var r1T = new Transform3DGroup();
            r1T.Children.Add(_ring1Rot);
            r1T.Children.Add(r1Tilt);
            ring1.Transform = r1T;
            rootGroup.Children.Add(ring1);

            // Anillo exterior contra-inclinado
            var ring2 = LowPolyBuilder.CreateTorusRing(2.95, 0.045, 32, 6, Color.FromRgb(100, 116, 139));
            _ring2Rot = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), 0));
            var r2Tilt = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 1), -32));
            var r2T = new Transform3DGroup();
            r2T.Children.Add(_ring2Rot);
            r2T.Children.Add(r2Tilt);
            ring2.Transform = r2T;
            rootGroup.Children.Add(ring2);

            // Satélites orbitales
            Color[] satColors =
            {
                Color.FromRgb(94, 234, 212),
                Color.FromRgb(129, 140, 248),
                Color.FromRgb(244, 114, 182),
                Color.FromRgb(56, 189, 248)
            };

            for (int i = 0; i < 4; i++)
            {
                double dist = 2.15 + i * 0.45;
                var sat = LowPolyBuilder.CreateOctahedron(0.18, satColors[i], emissive: true);
                var pos = new TranslateTransform3D(dist, 0, 0);
                var orbit = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), i * 90));
                var tilt = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), (i % 2 == 0 ? 1 : -1) * (18 + i * 7)));

                var tg = new Transform3DGroup();
                tg.Children.Add(pos);
                tg.Children.Add(orbit);
                tg.Children.Add(tilt);
                sat.Transform = tg;
                rootGroup.Children.Add(sat);
                _satellites.Add((orbit, 18.0 + i * 7.5, i * 90.0));
            }

            // Estrellas 3D minimalistas de fondo
            var rnd = new Random(99);
            for (int i = 0; i < 28; i++)
            {
                var star = LowPolyBuilder.CreateOctahedron(0.05 + rnd.NextDouble() * 0.05, Color.FromRgb(203, 213, 225), emissive: true);
                star.Transform = new TranslateTransform3D(
                    (rnd.NextDouble() - 0.5) * 16.0,
                    (rnd.NextDouble() - 0.5) * 9.5,
                    -3.5 - rnd.NextDouble() * 6.0);
                rootGroup.Children.Add(star);
            }
        }

        public void Update(double elapsedSeconds, double deltaSeconds, double mouseX, double mouseY, string mood)
        {
            if (_coreRotY?.Rotation is AxisAngleRotation3D cy)
                cy.Angle = (elapsedSeconds * 22.0) % 360.0;
            if (_coreRotX?.Rotation is AxisAngleRotation3D cx)
                cx.Angle = 18.0 + Math.Sin(elapsedSeconds * 0.8) * 12.0;

            if (_ring1Rot?.Rotation is AxisAngleRotation3D r1)
                r1.Angle = (elapsedSeconds * 35.0) % 360.0;
            if (_ring2Rot?.Rotation is AxisAngleRotation3D r2)
                r2.Angle = (-elapsedSeconds * 24.0) % 360.0;

            foreach (var (orbit, speed, offset) in _satellites)
            {
                if (orbit.Rotation is AxisAngleRotation3D rot)
                    rot.Angle = (elapsedSeconds * speed + offset) % 360.0;
            }

            if (_camera != null)
            {
                double camX = mouseX * 1.4;
                double camY = 0.8 + mouseY * 0.9;
                _camera.Position = new Point3D(camX, camY, 10.5);
                _camera.LookDirection = new Vector3D(-camX * 0.8, -camY * 0.8, -10.5);
            }
        }

        public Brush GetSkyBrush(string mood)
        {
            return mood switch
            {
                "dia" => new LinearGradientBrush(Color.FromRgb(20, 32, 48), Color.FromRgb(38, 58, 82), 90),
                "atardecer" => new LinearGradientBrush(Color.FromRgb(22, 14, 34), Color.FromRgb(56, 28, 58), 90),
                _ => new LinearGradientBrush(Color.FromRgb(9, 13, 22), Color.FromRgb(17, 25, 40), 90)
            };
        }
    }
}
