using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;

namespace LiteWall3D.Engine
{
    public static class DesktopWallpaperHost
    {
        private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr FindWindow(string? lpClassName, string? lpWindowName);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string? className, string? windowTitle);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessageTimeout(
            IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam,
            uint fuFlags, uint uTimeout, out IntPtr lpdwResult);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool IsZoomed(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        private const int GWL_STYLE = -16;
        private const int GWL_EXSTYLE = -20;
        private const int WS_CHILD = 0x40000000;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        public static bool AttachBehindDesktopIcons(Window window)
        {
            var helper = new WindowInteropHelper(window);
            IntPtr hwnd = helper.Handle;
            if (hwnd == IntPtr.Zero) return false;

            IntPtr progman = FindWindow("Progman", null);
            if (progman == IntPtr.Zero) return false;

            // Solicita a Windows crear el WorkerW detrás de los íconos del escritorio
            SendMessageTimeout(progman, 0x052C, new IntPtr(0xD), new IntPtr(0x1), 0x0, 1000, out _);

            IntPtr workerw = IntPtr.Zero;

            // Método clásico (Windows 10 y Windows 11 <= 23H2)
            EnumWindows((topHandle, _) =>
            {
                IntPtr shellView = FindWindowEx(topHandle, IntPtr.Zero, "SHELLDLL_DefView", null);
                if (shellView != IntPtr.Zero)
                {
                    workerw = FindWindowEx(IntPtr.Zero, topHandle, "WorkerW", null);
                }
                return true;
            }, IntPtr.Zero);

            // Método alternativo para Windows 11 24H2 donde WorkerW es hijo directo de Progman
            if (workerw == IntPtr.Zero)
            {
                workerw = FindWindowEx(progman, IntPtr.Zero, "WorkerW", null);
            }

            if (workerw == IntPtr.Zero)
            {
                workerw = progman;
            }

            int style = GetWindowLong(hwnd, GWL_STYLE);
            SetWindowLong(hwnd, GWL_STYLE, style | WS_CHILD);

            int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, exStyle | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE);

            SetParent(hwnd, workerw);

            int width = GetSystemMetrics(78);  // SM_CXVIRTUALSCREEN
            int height = GetSystemMetrics(79); // SM_CYVIRTUALSCREEN
            if (width <= 0) width = (int)SystemParameters.PrimaryScreenWidth;
            if (height <= 0) height = (int)SystemParameters.PrimaryScreenHeight;

            MoveWindow(hwnd, 0, 0, width, height, true);
            return true;
        }

        public static void DetachFromDesktop(Window window)
        {
            var helper = new WindowInteropHelper(window);
            IntPtr hwnd = helper.Handle;
            if (hwnd == IntPtr.Zero) return;

            SetParent(hwnd, IntPtr.Zero);
            int style = GetWindowLong(hwnd, GWL_STYLE);
            SetWindowLong(hwnd, GWL_STYLE, style & ~WS_CHILD);

            window.Left = 100;
            window.Top = 80;
            window.Width = 960;
            window.Height = 540;
        }

        public static bool IsForegroundWindowCoveringDesktop()
        {
            IntPtr fg = GetForegroundWindow();
            if (fg == IntPtr.Zero) return false;

            var sb = new StringBuilder(64);
            GetClassName(fg, sb, sb.Capacity);
            string cls = sb.ToString();

            // Si el usuario está mirando el escritorio o la barra de tareas, no pausar
            if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd")
                return false;

            if (IsZoomed(fg))
                return true;

            if (GetWindowRect(fg, out RECT r))
            {
                int sw = GetSystemMetrics(0);
                int sh = GetSystemMetrics(1);
                if ((r.Right - r.Left) >= sw - 4 && (r.Bottom - r.Top) >= sh - 4)
                    return true;
            }

            return false;
        }
    }
}
