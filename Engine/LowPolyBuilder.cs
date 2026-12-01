using System;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace LiteWall3D.Engine
{
    /// <summary>
    /// Constructor procedural de geometrías 3D low-poly con sombreado plano (flat shading)
    /// duplicando vértices por triángulo para que cada cara poligonal brille nítidamente.
    /// </summary>
    public static class LowPolyBuilder
    {
        public static void AddFlatTriangle(MeshGeometry3D mesh, Point3D p0, Point3D p1, Point3D p2)
        {
            int idx = mesh.Positions.Count;
            mesh.Positions.Add(p0);
            mesh.Positions.Add(p1);
            mesh.Positions.Add(p2);

            Vector3D normal = Vector3D.CrossProduct(p1 - p0, p2 - p0);
            if (normal.LengthSquared > 1e-10)
                normal.Normalize();
            else
                normal = new Vector3D(0, 1, 0);

            mesh.Normals.Add(normal);
            mesh.Normals.Add(normal);
            mesh.Normals.Add(normal);

            mesh.TriangleIndices.Add(idx);
            mesh.TriangleIndices.Add(idx + 1);
            mesh.TriangleIndices.Add(idx + 2);
        }

        public static void AddFlatQuad(MeshGeometry3D mesh, Point3D p0, Point3D p1, Point3D p2, Point3D p3)
        {
            AddFlatTriangle(mesh, p0, p1, p2);
            AddFlatTriangle(mesh, p0, p2, p3);
        }

        public static GeometryModel3D CreateIcosahedron(double radius, Color color, bool emissive = false)
        {
            double t = (1.0 + Math.Sqrt(5.0)) / 2.0;
            Point3D[] raw =
            {
                new(-1,  t,  0), new( 1,  t,  0), new(-1, -t,  0), new( 1, -t,  0),
                new( 0, -1,  t), new( 0,  1,  t), new( 0, -1, -t), new( 0,  1, -t),
                new( t,  0, -1), new( t,  0,  1), new(-t,  0, -1), new(-t,  0,  1)
            };

            Point3D[] v = new Point3D[raw.Length];
            for (int i = 0; i < raw.Length; i++)
            {
                Vector3D dir = (Vector3D)raw[i];
                dir.Normalize();
                v[i] = (Point3D)(dir * radius);
            }

            int[,] faces =
            {
                {0,11,5}, {0,5,1}, {0,1,7}, {0,7,10}, {0,10,11},
                {1,5,9}, {5,11,4}, {11,10,2}, {10,7,6}, {7,1,8},
                {3,9,4}, {3,4,2}, {3,2,6}, {3,6,8}, {3,8,9},
                {4,9,5}, {2,4,11}, {6,2,10}, {8,6,7}, {9,8,1}
            };

            var mesh = new MeshGeometry3D();
            for (int i = 0; i < faces.GetLength(0); i++)
            {
                AddFlatTriangle(mesh, v[faces[i, 0]], v[faces[i, 1]], v[faces[i, 2]]);
            }

            return BuildModel(mesh, color, emissive);
        }

        public static GeometryModel3D CreateOctahedron(double radius, Color color, bool emissive = false)
        {
            var mesh = new MeshGeometry3D();
            Point3D top = new(0, radius, 0);
            Point3D bot = new(0, -radius, 0);
            Point3D px = new(radius, 0, 0);
            Point3D nx = new(-radius, 0, 0);
            Point3D pz = new(0, 0, radius);
            Point3D nz = new(0, 0, -radius);

            AddFlatTriangle(mesh, top, pz, px);
            AddFlatTriangle(mesh, top, px, nz);
            AddFlatTriangle(mesh, top, nz, nx);
            AddFlatTriangle(mesh, top, nx, pz);

            AddFlatTriangle(mesh, bot, px, pz);
            AddFlatTriangle(mesh, bot, nz, px);
            AddFlatTriangle(mesh, bot, nx, nz);
            AddFlatTriangle(mesh, bot, pz, nx);

            return BuildModel(mesh, color, emissive);
        }

        public static GeometryModel3D CreateCrystalPrism(double radiusBottom, double radiusTop, double height, double tipHeight, int sides, Color color, bool emissive = false)
        {
            var mesh = new MeshGeometry3D();
            Point3D[] ringB = new Point3D[sides];
            Point3D[] ringT = new Point3D[sides];

            for (int i = 0; i < sides; i++)
            {
                double ang = (2.0 * Math.PI * i) / sides;
                ringB[i] = new Point3D(Math.Cos(ang) * radiusBottom, 0, Math.Sin(ang) * radiusBottom);
                ringT[i] = new Point3D(Math.Cos(ang) * radiusTop, height, Math.Sin(ang) * radiusTop);
            }

            Point3D apex = new(0, height + tipHeight, 0);
            Point3D baseCenter = new(0, 0, 0);

            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                AddFlatQuad(mesh, ringB[i], ringB[next], ringT[next], ringT[i]);
                AddFlatTriangle(mesh, ringT[i], ringT[next], apex);
                AddFlatTriangle(mesh, baseCenter, ringB[next], ringB[i]);
            }

            return BuildModel(mesh, color, emissive);
        }

        public static GeometryModel3D CreateLowPolyCone(double radius, double height, int sides, Color color)
        {
            var mesh = new MeshGeometry3D();
            Point3D apex = new(0, height, 0);
            Point3D center = new(0, 0, 0);
            Point3D[] pts = new Point3D[sides];

            for (int i = 0; i < sides; i++)
            {
                double a = (2.0 * Math.PI * i) / sides;
                pts[i] = new Point3D(Math.Cos(a) * radius, 0, Math.Sin(a) * radius);
            }

            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                AddFlatTriangle(mesh, pts[i], pts[next], apex);
                AddFlatTriangle(mesh, center, pts[next], pts[i]);
            }

            return BuildModel(mesh, color, false);
        }

        public static GeometryModel3D CreateTorusRing(double majorRadius, double tubeRadius, int majorSegs, int minorSegs, Color color, bool emissive = false)
        {
            var mesh = new MeshGeometry3D();
            Point3D[,] grid = new Point3D[majorSegs, minorSegs];

            for (int i = 0; i < majorSegs; i++)
            {
                double u = (2.0 * Math.PI * i) / majorSegs;
                double cu = Math.Cos(u);
                double su = Math.Sin(u);

                for (int j = 0; j < minorSegs; j++)
                {
                    double v = (2.0 * Math.PI * j) / minorSegs;
                    double r = majorRadius + tubeRadius * Math.Cos(v);
                    double y = tubeRadius * Math.Sin(v);
                    grid[i, j] = new Point3D(r * cu, y, r * su);
                }
            }

            for (int i = 0; i < majorSegs; i++)
            {
                int ni = (i + 1) % majorSegs;
                for (int j = 0; j < minorSegs; j++)
                {
                    int nj = (j + 1) % minorSegs;
                    AddFlatQuad(mesh, grid[i, j], grid[ni, j], grid[ni, nj], grid[i, nj]);
                }
            }

            return BuildModel(mesh, color, emissive);
        }

        public static GeometryModel3D BuildModel(MeshGeometry3D mesh, Color color, bool emissive)
        {
            var group = new MaterialGroup();
            group.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
            if (emissive)
            {
                group.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromArgb(190, color.R, color.G, color.B))));
            }
            else
            {
                group.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(65, 255, 255, 255)), 24.0));
            }

            return new GeometryModel3D(mesh, group)
            {
                BackMaterial = group
            };
        }
    }
}
