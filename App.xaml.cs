using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows;
using LiteWall3D.Engine;
using LiteWall3D.UI;
using WinForms = System.Windows.Forms;

namespace LiteWall3D
{
    public partial class App : System.Windows.Application
    {
        private Mutex? _singleInstanceMutex;
        private WinForms.NotifyIcon? _trayIcon;
        private WallpaperWindow? _wallpaperWindow;
        private ControlWindow? _controlWindow;
        private AppSettings _settings = new();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            bool createdNew;
            _singleInstanceMutex = new Mutex(true, "LiteWall3D_SingleInstance_Mutex", out createdNew);
            if (!createdNew)
            {
                System.Windows.MessageBox.Show(
                    "LiteWall 3D ya se está ejecutando en la bandeja del sistema (junto al reloj).",
                    "LiteWall 3D",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                Shutdown();
                return;
            }

            _settings = AppSettings.Load();

            _wallpaperWindow = new WallpaperWindow(_settings);
            _wallpaperWindow.Show();

            SetupTrayIcon();

            // Abrir el panel de control la primera vez para que el usuario vea las opciones de inmediato
            ShowControlPanel();
        }

        private void SetupTrayIcon()
        {
            Icon? icon = null;
            try
            {
                var uri = new Uri("pack://application:,,,/Assets/app.ico");
                var streamInfo = GetResourceStream(uri);
                if (streamInfo != null)
                {
                    icon = new Icon(streamInfo.Stream);
                }
            }
            catch
            {
                icon = SystemIcons.Application;
            }

            _trayIcon = new WinForms.NotifyIcon
            {
                Icon = icon ?? SystemIcons.Application,
                Text = "LiteWall 3D — Fondo 3D Minimalista",
                Visible = true
            };

            var menu = new WinForms.ContextMenuStrip();
            menu.Items.Add("Abrir Panel de Escenas 3D", null, (_, _) => ShowControlPanel());
            menu.Items.Add("Pausar / Reanudar Animación", null, (_, _) => _wallpaperWindow?.ToggleManualPause());
            menu.Items.Add("Reanclar al Escritorio", null, (_, _) => _wallpaperWindow?.ReattachToDesktop());
            menu.Items.Add(new WinForms.ToolStripSeparator());
            menu.Items.Add("Salir", null, (_, _) => ExitApp());

            _trayIcon.ContextMenuStrip = menu;
            _trayIcon.DoubleClick += (_, _) => ShowControlPanel();
            _trayIcon.MouseClick += (_, args) =>
            {
                if (args.Button == WinForms.MouseButtons.Left)
                {
                    ShowControlPanel();
                }
            };
        }

        public void ShowControlPanel()
        {
            if (_wallpaperWindow == null) return;

            if (_controlWindow == null || !_controlWindow.IsLoaded)
            {
                _controlWindow = new ControlWindow(_settings, _wallpaperWindow);
                _controlWindow.Closed += (_, _) => _controlWindow = null;
                _controlWindow.Show();
            }
            else
            {
                if (_controlWindow.WindowState == WindowState.Minimized)
                    _controlWindow.WindowState = WindowState.Normal;
                _controlWindow.Activate();
            }
        }

        public void ExitApp()
        {
            _settings.Save();
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }
            _controlWindow?.Close();
            _wallpaperWindow?.ForceClose();
            _singleInstanceMutex?.ReleaseMutex();
            _singleInstanceMutex?.Dispose();
            Shutdown();
        }
    }
}
