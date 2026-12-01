using System;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;

namespace LiteWall3D.Engine
{
    public class AppSettings
    {
        public string ActiveScene { get; set; } = "isla";
        public string TimeMood { get; set; } = "auto"; // auto, dia, atardecer, noche
        public double AnimationSpeed { get; set; } = 1.0;
        public double MouseParallax { get; set; } = 1.0;
        public int TargetFps { get; set; } = 30;
        public bool AutoPauseOnMaximized { get; set; } = true;
        public bool DesktopBehindIcons { get; set; } = true;
        public bool StartWithWindows { get; set; } = false;

        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LiteWall3D");

        private static string SettingsPath => Path.Combine(SettingsDir, "settings.json");

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    string json = File.ReadAllText(SettingsPath);
                    return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch { }
            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(SettingsDir);
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsPath, json);
                ApplyStartupRegistry(StartWithWindows);
            }
            catch { }
        }

        public static void ApplyStartupRegistry(bool enable)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
                if (key == null) return;

                if (enable)
                {
                    string? exePath = Environment.ProcessPath;
                    if (!string.IsNullOrEmpty(exePath))
                    {
                        key.SetValue("LiteWall3D", $"\"{exePath}\"");
                    }
                }
                else
                {
                    key.DeleteValue("LiteWall3D", false);
                }
            }
            catch { }
        }
    }
}
