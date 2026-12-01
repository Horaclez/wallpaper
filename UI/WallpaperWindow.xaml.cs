using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using LiteWall3D.Engine;
using LiteWall3D.Scenes;

namespace LiteWall3D.UI
{
    public partial class WallpaperWindow : Window
    {
        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X; public int Y; }

        private readonly AppSettings _settings;
        private readonly Dictionary<string, IWallpaperScene> _scenes;
        private IWallpaperScene _currentScene;

        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private TimeSpan _lastRender = TimeSpan.Zero;
        private double _accumulatedSimTime = 0;
        private double _smoothMouseX = 0;
        private double _smoothMouseY = 0;

        private bool _manualPaused = false;
        private bool _autoPaused = false;
        private bool _allowClose = false;
        private readonly DispatcherTimer _occlusionTimer;

        public bool IsPaused => _manualPaused || _autoPaused;
        public string CurrentSceneId => _currentScene.Id;
        public IReadOnlyCollection<IWallpaperScene> AvailableScenes => _scenes.Values;

        public WallpaperWindow(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;

            var list = new IWallpaperScene[]
            {
                new FloatingIslandScene(),
                new GeometricOceanScene(),
                new OrbitalMonolithScene(),
                new CrystalGardenScene()
            };
            _scenes = list.ToDictionary(s => s.Id, s => s);
            _currentScene = _scenes.TryGetValue(_settings.ActiveScene, out var found) ? found : list[0];

            Loaded += OnLoaded;
            Closing += (_, e) => { if (!_allowClose) e.Cancel = true; };

            _occlusionTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.2) };
            _occlusionTimer.Tick += (_, _) => CheckOcclusion();
            _occlusionTimer.Start();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            LoadScene(_currentScene.Id);

            if (_settings.DesktopBehindIcons)
            {
                DesktopWallpaperHost.AttachBehindDesktopIcons(this);
            }
            else
            {
                DesktopWallpaperHost.DetachFromDesktop(this);
            }

            CompositionTarget.Rendering += OnCompositionRendering;
        }

        public void LoadScene(string sceneId)
        {
            if (!_scenes.TryGetValue(sceneId, out var scene)) return;
            _currentScene = scene;
            _settings.ActiveScene = sceneId;

            SceneRoot.Children.Clear();
            _currentScene.Build(SceneRoot, MainCamera);
            UpdateSkyAppearance();
        }

        public void UpdateSkyAppearance()
        {
            string resolvedMood = ResolveMood(_settings.TimeMood);
            RootGrid.Background = _currentScene.GetSkyBrush(resolvedMood);
        }

        private static string ResolveMood(string mood)
        {
            if (mood != "auto") return mood;
            int hour = DateTime.Now.Hour;
            if (hour >= 7 && hour < 17) return "dia";
            if (hour >= 17 && hour < 20) return "atardecer";
            return "noche";
        }

        public void SetDesktopMode(bool behindIcons)
        {
            _settings.DesktopBehindIcons = behindIcons;
            if (behindIcons)
            {
                WindowStyle = WindowStyle.None;
                ShowInTaskbar = false;
                DesktopWallpaperHost.AttachBehindDesktopIcons(this);
            }
            else
            {
                DesktopWallpaperHost.DetachFromDesktop(this);
                WindowStyle = WindowStyle.SingleBorderWindow;
                ShowInTaskbar = true;
                Activate();
            }
        }

        public void ReattachToDesktop()
        {
            if (_settings.DesktopBehindIcons)
            {
                DesktopWallpaperHost.AttachBehindDesktopIcons(this);
            }
        }

        public void ToggleManualPause()
        {
            _manualPaused = !_manualPaused;
        }

        private void CheckOcclusion()
        {
            if (!_settings.AutoPauseOnMaximized || !_settings.DesktopBehindIcons)
            {
                _autoPaused = false;
                return;
            }
            _autoPaused = DesktopWallpaperHost.IsForegroundWindowCoveringDesktop();
        }

        private void OnCompositionRendering(object? sender, EventArgs e)
        {
            if (IsPaused)
            {
                _lastRender = _clock.Elapsed;
                return;
            }

            var now = _clock.Elapsed;
            double dt = (now - _lastRender).TotalSeconds;
            double minFrameInterval = 1.0 / Math.Clamp(_settings.TargetFps, 15, 60);

            if (dt < minFrameInterval) return;
            _lastRender = now;

            if (dt > 0.25) dt = 0.25;
            _accumulatedSimTime += dt * _settings.AnimationSpeed;

            // Lectura suave del cursor para paralaje
            double targetMx = 0;
            double targetMy = 0;
            if (_settings.MouseParallax > 0.01 && GetCursorPos(out POINT pt))
            {
                double sw = Math.Max(1.0, SystemParameters.PrimaryScreenWidth);
                double sh = Math.Max(1.0, SystemParameters.PrimaryScreenHeight);
                targetMx = ((pt.X / sw) - 0.5) * 2.0 * _settings.MouseParallax;
                targetMy = -((pt.Y / sh) - 0.5) * 2.0 * _settings.MouseParallax;
            }

            _smoothMouseX += (targetMx - _smoothMouseX) * 0.08;
            _smoothMouseY += (targetMy - _smoothMouseY) * 0.08;

            string resolvedMood = ResolveMood(_settings.TimeMood);
            RootGrid.Background = _currentScene.GetSkyBrush(resolvedMood);
            _currentScene.Update(_accumulatedSimTime, dt, _smoothMouseX, _smoothMouseY, resolvedMood);
        }

        public void ForceClose()
        {
            _allowClose = true;
            _occlusionTimer.Stop();
            CompositionTarget.Rendering -= OnCompositionRendering;
            Close();
        }
    }
}
