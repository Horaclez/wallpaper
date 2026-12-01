using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace LiteWall3D.Scenes
{
    public interface IWallpaperScene
    {
        string Id { get; }
        string DisplayName { get; }
        string Subtitle { get; }
        void Build(Model3DGroup rootGroup, PerspectiveCamera camera);
        void Update(double elapsedSeconds, double deltaSeconds, double mouseX, double mouseY, string mood);
        Brush GetSkyBrush(string mood);
    }
}
