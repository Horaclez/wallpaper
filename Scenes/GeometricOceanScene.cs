using System;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using LiteWall3D.Engine;

namespace LiteWall3D.Scenes
{
    /// <summary>
    /// Escena 2: Océano Geométrico Low-Poly con olas animadas en tiempo real y horizonte solar/lunar.
    /// </summary>
    public class GeometricOceanScene : IWallpaperScene
    {
        public string Id => "oceano";
        public string DisplayName => "Océano Geométrico";
        public string Subtitle => "Malla de agua low-poly ondulante con horizonte minimalista";

        private PerspectiveCamera? _camera;
        private MeshGeometry3D? _waterMesh;
        private GeometryModel3D? _sunOrb;
        private AmbientLight? _ambientLight;
        private DirectionalLight? _dirLight;

        private const int Cols = 26;
        private const int Rows = 18;
        private readonly Point3D[,] _grid = new Point3D[Rows + 1, Cols + 1];

        public void Build(Model3DGroup rootGroup, PerspectiveCamera camera)
        {
            _camera = camera;
            _camera.Position = new Point3D(0, 3.1, 9.2);
            _camera.LookDirection = new Vector3D(0, -0.26, -1);
            _camera.UpDirection = new Vector3D(0, 1, 0);
            _camera.FieldOfView = 45;

            _ambientLight = new AmbientLight(Color.FromRgb(45, 70, 95));
            _dirLight = new DirectionalLight(Color.FromRgb(120, 210, 235), new Vector3D(0.0, -0.65, -0.75));
            rootGroup.Children.Add(_ambientLight);
            rootGroup.Children.Add(_dirLight);

            // Sol / Luna low-poly en el horizonte
            _sunOrb = LowPolyBuilder.CreateIcosahedron(2.1, Color.FromRgb(56, 189, 248), emissive: true);
            _sunOrb.Transform = new TranslateTransform3D(0, 1.4, -13.5);
            rootGroup.Children.Add(_sunOrb);

            // Montañas minimalistas lejanas
            AddMountain(rootGroup, -6.5, -0.2, -11.5, 3.2, 2.8, Color.FromRgb(22, 34, 52));
            AddMountain(rootGroup, 6.2, -0.2, -11.8, 3.6, 3.1, Color.FromRgb(20, 30, 46));
            AddMountain(rootGroup, -3.2, -0.2, -12.2, 2.5, 2.0, Color.FromRgb(28, 42, 64));

            // Malla de océano
            _waterMesh = new MeshGeometry3D();
            UpdateWaterMesh(0);

            var waterMat = new MaterialGroup();
            waterMat.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(18, 92, 128))));
            waterMat.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(130, 180, 245, 255)), 36.0));

            var waterModel = new GeometryModel3D(_waterMesh, waterMat) { BackMaterial = waterMat };
            rootGroup.Children.Add(waterModel);
        }

        private static void AddMountain(Model3DGroup root, double x, double y, double z, double radius, double height, Color color)
        {
            var m = LowPolyBuilder.CreateLowPolyCone(radius, height, 5, color);
            m.Transform = new TranslateTransform3D(x, y, z);
            root.Children.Add(m);
        }

        private void UpdateWaterMesh(double t)
        {
            if (_waterMesh == null) return;

            double width = 22.0;
            double depth = 17.0;

            for (int r = 0; r <= Rows; r++)
            {
                double z = -10.5 + (depth * r) / Rows;
                for (int c = 0; c <= Cols; c++)
                {
                    double x = -width / 2.0 + (width * c) / Cols;
                    double y = Math.Sin(x * 0.65 + t * 1.4) * 0.22
                             + Math.Cos(z * 0.75 + t * 1.1) * 0.18
                             + Math.Sin((x + z) * 0.45 - t * 0.9) * 0.12;
                    _grid[r, c] = new Point3D(x, y, z);
                }
            }

            _waterMesh.Positions.Clear();
            _waterMesh.Normals.Clear();
            _waterMesh.TriangleIndices.Clear();

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    Point3D p00 = _grid[r, c];
                    Point3D p10 = _grid[r, c + 1];
                    Point3D p11 = _grid[r + 1, c + 1];
                    Point3D p01 = _grid[r + 1, c];

                    LowPolyBuilder.AddFlatTriangle(_waterMesh, p00, p01, p11);
                    LowPolyBuilder.AddFlatTriangle(_waterMesh, p00, p11, p10);
                }
            }
        }

        public void Update(double elapsedSeconds, double deltaSeconds, double mouseX, double mouseY, string mood)
        {
            UpdateWaterMesh(elapsedSeconds);
            ApplyMood(mood);

            if (_camera != null)
            {
                double cx = mouseX * 1.2;
                double cy = 3.1 + mouseY * 0.6;
                _camera.Position = new Point3D(cx, cy, 9.2);
                _camera.LookDirection = new Vector3D(-cx * 0.4, -cy * 0.85, -9.2);
            }
        }

        private void ApplyMood(string mood)
        {
            if (_ambientLight == null || _dirLight == null || _sunOrb == null) return;
            Color orbColor = mood switch
            {
                "dia" => Color.FromRgb(253, 224, 71),
                "atardecer" => Color.FromRgb(251, 113, 133),
                _ => Color.FromRgb(45, 212, 191)
            };

            _dirLight.Color = orbColor;
            _ambientLight.Color = mood switch
            {
                "dia" => Color.FromRgb(70, 115, 145),
                "atardecer" => Color.FromRgb(75, 45, 72),
                _ => Color.FromRgb(30, 52, 78)
            };

            if (_sunOrb.Material is MaterialGroup mg && mg.Children[0] is DiffuseMaterial dm && dm.Brush is SolidColorBrush sb)
            {
                sb.Color = orbColor;
            }
        }

        public Brush GetSkyBrush(string mood)
        {
            return mood switch
            {
                "dia" => new LinearGradientBrush(Color.FromRgb(18, 68, 115), Color.FromRgb(110, 180, 218), 90),
                "atardecer" => new LinearGradientBrush(Color.FromRgb(26, 16, 44), Color.FromRgb(168, 66, 92), 90),
                _ => new LinearGradientBrush(Color.FromRgb(8, 13, 24), Color.FromRgb(16, 36, 56), 90)
            };
        }
    }
}
