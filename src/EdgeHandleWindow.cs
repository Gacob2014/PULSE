// PULSE · 轻量系统监控面板
// Copyright © 2026 Gacob2014. All rights reserved.

using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace PulseMonitor
{
    // Tiny layered popup that lives at the screen edge while the main panel is slid off-screen (auto-hide).
    internal sealed class EdgeHandleWindow : Window
    {
        // v2.3: slimmer side handle (16 DIP instead of 28) and a slim horizontal handle for top-docked mode.
        public const double SideW = 16.0;
        public const double SideH = 96.0;
        public const double TopW = 72.0;
        public const double TopH = 16.0;

        private readonly CollapsedHandle _handle;

        public event Action Hovered;

        public EdgeHandleWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            ShowActivated = false;
            Width = SideW;
            Height = SideH;
            WindowStartupLocation = WindowStartupLocation.Manual;
            UseLayoutRounding = true;
            Topmost = true;

            _handle = new CollapsedHandle();
            _handle.ToolTip = Loc.T("PULSE · 悬停或点击展开", "PULSE · hover or click to expand");
            _handle.Cursor = Cursors.Hand;
            _handle.Opacity = 0;
            _handle.MouseEnter += delegate { RaiseHovered(); };
            _handle.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton == MouseButton.Left) RaiseHovered();
            };
            Content = _handle;
        }

        private void RaiseHovered()
        {
            Action h = Hovered;
            if (h != null) h();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            Native.ApplyNativeFrame(hwnd, false);
            try
            {
                long ex = GetWindowLongPtr(hwnd, -20).ToInt64();
                ex |= 0x00000080L | 0x08000000L; // WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE
                SetWindowLongPtr(hwnd, -20, new IntPtr(ex));
            }
            catch { }
        }

        public void ShowAt(bool dockRight, double left, double top, Color accent, bool dockTop)
        {
            _handle.DockRight = dockRight;
            _handle.DockTop = dockTop;
            _handle.ToolTip = Loc.T("PULSE · 悬停或点击展开", "PULSE · hover or click to expand");
            Resources["AccentBrush"] = Palette.Freeze(accent);
            _handle.BeginAnimation(OpacityProperty, null);
            _handle.Opacity = 0;
            Left = left;
            Top = top;
            Width = dockTop ? TopW : SideW;
            Height = dockTop ? TopH : SideH;
            if (!IsVisible)
            {
                ShowActivated = false;
                Show();
            }
            Topmost = true;
            DoubleAnimation fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(130));
            fade.EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut };
            _handle.BeginAnimation(OpacityProperty, fade);
        }

        public void KeepOnTop()
        {
            if (!IsVisible) return;
            try
            {
                IntPtr hwnd = new WindowInteropHelper(this).Handle;
                if (hwnd != IntPtr.Zero)
                    SetWindowPos(hwnd, new IntPtr(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010 | 0x0040);
            }
            catch { }
        }

        public void HideHandle()
        {
            _handle.BeginAnimation(OpacityProperty, null);
            _handle.Opacity = 0;
            if (IsVisible) Hide();
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
        private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
    }
}