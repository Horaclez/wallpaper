using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using LiteWall3D.Engine;

namespace LiteWall3D.UI
{
    public partial class ControlWindow : Window
    {
        private readonly AppSettings _settings;
        private readonly WallpaperWindow _wallpaper;
        private bool _initializing = true;

        public ControlWindow(AppSettings settings, WallpaperWindow wallpaper)
        {
            InitializeComponent();
            _settings = settings;
            _wallpaper = wallpaper;

            SceneList.ItemsSource = _wallpaper.AvailableScenes.ToList();
            SceneList.SelectedItem = _wallpaper.AvailableScenes.FirstOrDefault(s => s.Id == _settings.ActiveScene);

            SpeedSlider.Value = _settings.AnimationSpeed;
            ParallaxSlider.Value = _settings.MouseParallax;
            FpsSlider.Value = _settings.TargetFps;

            DesktopModeCheck.IsChecked = _settings.DesktopBehindIcons;
            AutoPauseCheck.IsChecked = _settings.AutoPauseOnMaximized;
            StartupCheck.IsChecked = _settings.StartWithWindows;

            UpdateLabels();
            HighlightMoodButton(_settings.TimeMood);

            try
            {
                long mb = Process.GetCurrentProcess().WorkingSet64 / (1024 * 1024);
                RamLabel.Text = $"RAM: {mb} MB";
            }
            catch { }

            _initializing = false;
        }

        private void UpdateLabels()
        {
            SpeedValText.Text = $"{_settings.AnimationSpeed:0.0}x";
            ParallaxValText.Text = $"{(int)(_settings.MouseParallax * 100)}%";
            FpsValText.Text = $"{_settings.TargetFps} FPS";
            PauseBtn.Content = _wallpaper.IsPaused ? "Reanudar" : "Pausar";
        }

        private void HighlightMoodButton(string activeMood)
        {
            var buttons = new[] { MoodAutoBtn, MoodDiaBtn, MoodTardeBtn, MoodNocheBtn };
            foreach (var btn in buttons)
            {
                bool isSelected = (btn.Tag?.ToString() == activeMood);
                btn.BorderBrush = new SolidColorBrush(isSelected
                    ? Color.FromRgb(45, 212, 191)
                    : Color.FromRgb(38, 53, 71));
                btn.Background = new SolidColorBrush(isSelected
                    ? Color.FromRgb(27, 44, 59)
                    : Color.FromRgb(23, 34, 48));
            }
        }

        private void SceneList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_initializing) return;
            if (SceneList.SelectedItem is LiteWall3D.Scenes.IWallpaperScene scene)
            {
                _wallpaper.LoadScene(scene.Id);
                _settings.Save();
            }
        }

        private void MoodBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn && btn.Tag is string mood)
            {
                _settings.TimeMood = mood;
                HighlightMoodButton(mood);
                _wallpaper.UpdateSkyAppearance();
                _settings.Save();
            }
        }

        private void SpeedSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_initializing) return;
            _settings.AnimationSpeed = Math.Round(e.NewValue, 1);
            UpdateLabels();
            _settings.Save();
        }

        private void ParallaxSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_initializing) return;
            _settings.MouseParallax = Math.Round(e.NewValue, 1);
            UpdateLabels();
            _settings.Save();
        }

        private void FpsSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_initializing) return;
            _settings.TargetFps = (int)e.NewValue;
            UpdateLabels();
            _settings.Save();
        }

        private void DesktopModeCheck_Changed(object sender, RoutedEventArgs e)
        {
            if (_initializing) return;
            bool behind = DesktopModeCheck.IsChecked == true;
            _wallpaper.SetDesktopMode(behind);
            _settings.Save();
        }

        private void AutoPauseCheck_Changed(object sender, RoutedEventArgs e)
        {
            if (_initializing) return;
            _settings.AutoPauseOnMaximized = AutoPauseCheck.IsChecked == true;
            _settings.Save();
        }

        private void StartupCheck_Changed(object sender, RoutedEventArgs e)
        {
            if (_initializing) return;
            _settings.StartWithWindows = StartupCheck.IsChecked == true;
            _settings.Save();
        }

        private void PauseBtn_Click(object sender, RoutedEventArgs e)
        {
            _wallpaper.ToggleManualPause();
            UpdateLabels();
        }

        private void HideBtn_Click(object sender, RoutedEventArgs e)
        {
            _settings.Save();
            Close();
        }
    }
}
