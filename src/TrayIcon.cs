// PULSE · 轻量系统监控面板
// Copyright © 2026 Gacob2014. All rights reserved.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PulseMonitor
{
    internal sealed class TrayController : IDisposable
    {
        private readonly NotifyIcon _notify;
        private readonly ContextMenuStrip _menu;
        private readonly DarkMenuRenderer _renderer;
        private readonly ToolStripMenuItem _show;
        private readonly ToolStripMenuItem _hide;
        private readonly ToolStripMenuItem _ignore;
        private readonly ToolStripMenuItem _boot;
        private readonly ToolStripMenuItem _settingsItem;
        private readonly ToolStripMenuItem _exit;
        private readonly MainWindow _window;
        private Icon _icon;
        private bool _syncing;
        private string _tipText = "";

        // v1.01: tray hover readout now uses the native notification-area tooltip (NotifyIcon.Text),
        // which the shell positions and draws itself. Only a lightweight timer remains for dismissing
        // the context menu on an outside click.
        private readonly System.Windows.Threading.DispatcherTimer _menuTimer;

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr handle);

        public TrayController(MainWindow window, Color accent)
        {
            _window = window;
            _renderer = new DarkMenuRenderer();
            _renderer.SetAccent(accent);
            _menuTimer = new System.Windows.Threading.DispatcherTimer();
            _menuTimer.Interval = TimeSpan.FromMilliseconds(110);
            _menuTimer.Tick += delegate { OnMenuTimerTick(); };
            _menuTimer.Start();

            _menu = new ContextMenuStrip();
            _menu.BackColor = System.Drawing.Color.FromArgb(18, 21, 23);
            _menu.ForeColor = System.Drawing.Color.FromArgb(230, 235, 237);
            _menu.ShowImageMargin = false;
            _menu.ShowCheckMargin = true;
            _menu.Font = new Font("Microsoft YaHei UI", 9.75f, FontStyle.Regular, GraphicsUnit.Point);
            // Assigning a custom ToolStripRenderer switches the menu to custom rendering automatically.
            _menu.Renderer = _renderer;
            _menu.Padding = new Padding(0, 5, 0, 5);

            _show = new ToolStripMenuItem("显示 PULSE 面板");
            _show.Font = new Font(_menu.Font, FontStyle.Bold);
            _show.Padding = new Padding(0, 5, 12, 5);
            _show.Click += delegate { _window.TrayShow(); };
            _menu.Items.Add(_show);
            _menu.Items.Add(new ToolStripSeparator());

            _hide = new ToolStripMenuItem("自动隐藏");
            _hide.Padding = new Padding(0, 5, 12, 5);
            _hide.Click += delegate { _window.TrayToggleAutoHide(); };
            _menu.Items.Add(_hide);

            // v2.4: pure click-through (穿透模式); also engages automatically for fullscreen apps.
            _ignore = new ToolStripMenuItem("穿透模式");
            _ignore.Padding = new Padding(0, 5, 12, 5);
            _ignore.Click += delegate { _window.TrayToggleIgnoreMouse(); };
            _menu.Items.Add(_ignore);

            // v1.01: "自动启动" writes the current exe (+ --autostart) to HKCU Run so PULSE starts with Windows.
            _boot = new ToolStripMenuItem("自动启动");
            _boot.Padding = new Padding(0, 5, 12, 5);
            _boot.Click += delegate { _window.TrayToggleAutoStart(); };
            _menu.Items.Add(_boot);

            _menu.Items.Add(new ToolStripSeparator());

            _settingsItem = new ToolStripMenuItem("设置…");
            _settingsItem.Padding = new Padding(0, 5, 12, 5);
            _settingsItem.Click += delegate { _window.TrayOpenSettings(); };
            _menu.Items.Add(_settingsItem);

            _menu.Items.Add(new ToolStripSeparator());

            _exit = new ToolStripMenuItem("退出 PULSE");
            _exit.Padding = new Padding(0, 5, 12, 5);
            _exit.Click += delegate { _window.TrayExit(); };
            _menu.Items.Add(_exit);

            _menu.Opening += delegate
            {
                _syncing = true;
                _hide.Checked = _window.IsAutoHideOn;
                _ignore.Checked = _window.IsIgnoreMouseOn;
                _boot.Checked = _window.IsAutoStartOn;
                _syncing = false;
                _window.NotifyTrayMenu(true);
            };
            _menu.Closed += delegate { _window.NotifyTrayMenu(false); };

            _icon = BuildTrayIcon(accent);
            _notify = new NotifyIcon();
            _notify.Icon = _icon;
            try { _notify.Text = string.Empty; } catch { }
            _notify.Visible = true;
            _notify.MouseClick += delegate(object s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left) _window.TrayShow();
                else if (e.Button == MouseButtons.Right)
                {
                    _menu.Show(System.Windows.Forms.Cursor.Position);
                    // v1.00: give the popup foreground ownership so clicking anywhere outside dismisses it.
                    try { Native.SetForegroundWindow(_menu.Handle); } catch { }
                }
            };
        }

        private void OnMenuTimerTick()
        {
            if (!_menu.Visible) return;
            // v1.00: fallback outside-click dismissal for the tray context menu.
            try
            {
                MouseButtons down = Control.MouseButtons;
                if ((down & (MouseButtons.Left | MouseButtons.Right)) != 0 && !_menu.Bounds.Contains(Cursor.Position))
                    _menu.Close(ToolStripDropDownCloseReason.AppClicked);
            }
            catch { }
        }

        public void ApplyLanguage()
        {
            _show.Text = Loc.T("显示 PULSE 面板", "Show PULSE Panel");
            _hide.Text = Loc.T("自动隐藏", "Auto-Hide");
            _ignore.Text = Loc.T("穿透模式", "Click-through");
            _boot.Text = Loc.T("自动启动", "Start automatically");
            _settingsItem.Text = Loc.T("设置…", "Settings…");
            _exit.Text = Loc.T("退出 PULSE", "Exit PULSE");
            _menu.Font = new Font(Loc.English ? "Segoe UI" : "Microsoft YaHei UI", 9.75f, FontStyle.Regular, GraphicsUnit.Point);
            _show.Font = new Font(_menu.Font, FontStyle.Bold);
            _menu.Invalidate();
        }

        public void SyncChecks(bool autoHide, bool ignoreMouse, bool autoStart)
        {
            if (_syncing) return;
            _hide.Checked = autoHide;
            _ignore.Checked = ignoreMouse;
            _boot.Checked = autoStart;
        }

        public void SetAccent(Color accent)
        {
            _renderer.SetAccent(accent);
            Icon next = BuildTrayIcon(accent);
            Icon old = _icon;
            _icon = next;
            _notify.Icon = next;
            if (old != null) old.Dispose();
            _menu.Invalidate();
        }

        // v1.01: native shell tooltip. CPU usage + temperature on the first line, GPU usage + temperature on the second.
        public void UpdateHover(string cpuPct, string cpuTemp, string gpuPct, string gpuTemp, bool showCpu, bool showGpu, bool showTemp)
        {
            string cpu = string.IsNullOrEmpty(cpuPct) ? "--" : cpuPct;
            string gpu = string.IsNullOrEmpty(gpuPct) ? "--" : gpuPct;
            string ct = string.IsNullOrEmpty(cpuTemp) ? "--" : cpuTemp;
            string gt = string.IsNullOrEmpty(gpuTemp) ? "--" : gpuTemp;
            string text = "";
            if (showCpu) text = "CPU " + cpu + (showTemp ? " " + ct : "");
            if (showGpu)
            {
                string row = "GPU " + gpu + (showTemp ? " " + gt : "");
                text = text.Length > 0 ? text + "\n" + row : row;
            }
            // NotifyIcon.Text in .NET Framework allows at most 63 characters.
            if (text.Length > 63) text = text.Substring(0, 63);
            if (text == _tipText) return;
            _tipText = text;
            try { _notify.Text = text; } catch { }
        }

        public void Hide()
        {
            _notify.Visible = false;
        }

        private static Icon BuildTrayIcon(Color accent)
        {
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.Clear(System.Drawing.Color.Transparent);

                    RectangleF plate = new RectangleF(1.0f, 1.0f, 30.0f, 30.0f);
                    using (GraphicsPath path = RoundedRect(plate, 8.0f))
                    {
                        using (LinearGradientBrush bg = new LinearGradientBrush(plate, System.Drawing.Color.FromArgb(255, 40, 45, 49), System.Drawing.Color.FromArgb(255, 7, 8, 9), 52.0f))
                            g.FillPath(bg, path);
                        using (Pen border = new Pen(System.Drawing.Color.FromArgb(170, 80, 89, 94), 1.2f))
                            g.DrawPath(border, path);
                    }

                    // v2: tray glyph mirrors the in-app instrument dial.
                    float cx = 16.0f, cy = 16.4f, radius = 7.9f;
                    using (Pen track = new Pen(System.Drawing.Color.FromArgb(255, 70, 80, 86), 2.1f))
                    {
                        track.StartCap = LineCap.Round; track.EndCap = LineCap.Round;
                        g.DrawArc(track, cx - radius, cy - radius, radius * 2f, radius * 2f, 140f, 260f);
                    }
                    using (Pen arc = new Pen(accent, 2.5f))
                    {
                        arc.StartCap = LineCap.Round; arc.EndCap = LineCap.Round;
                        g.DrawArc(arc, cx - radius, cy - radius, radius * 2f, radius * 2f, 140f, 154f);
                    }
                    double ang = 294.0 * Math.PI / 180.0;
                    using (Pen needle = new Pen(System.Drawing.Color.FromArgb(255, 242, 246, 248), 2.1f))
                    {
                        needle.StartCap = LineCap.Round; needle.EndCap = LineCap.Round;
                        g.DrawLine(needle, cx - (float)(Math.Cos(ang) * 1.6), cy - (float)(Math.Sin(ang) * 1.6),
                            cx + (float)(Math.Cos(ang) * 6.2), cy + (float)(Math.Sin(ang) * 6.2));
                    }
                    using (SolidBrush dot = new SolidBrush(accent))
                        g.FillEllipse(dot, cx - 2.0f, cy - 2.0f, 4.0f, 4.0f);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                        return (Icon)temp.Clone();
                }
                finally { DestroyIcon(hIcon); }
            }
        }

        private static GraphicsPath RoundedRect(RectangleF r, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2.0f;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public void Dispose()
        {
            try { _menuTimer.Stop(); } catch { }
            try { _notify.Visible = false; _notify.Dispose(); } catch { }
            try { _menu.Dispose(); } catch { }
            if (_icon != null) { try { _icon.Dispose(); } catch { } _icon = null; }
        }
    }

    internal sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        private static readonly Color Bg = Color.FromArgb(18, 21, 23);
        private static readonly Color Border = Color.FromArgb(48, 55, 59);
        private static readonly Color Separator = Color.FromArgb(42, 48, 52);
        private static readonly Color TextIdle = Color.FromArgb(225, 231, 234);
        private Color _accent = Color.FromArgb(68, 214, 44);
        private Color _highlight = Color.FromArgb(30, 44, 31);

        public DarkMenuRenderer() : base(new DarkColorTable())
        {
            RoundedEdges = false;
        }

        public void SetAccent(Color accent)
        {
            _accent = accent;
            _highlight = Color.FromArgb(
                (int)(12 + accent.R * 0.13),
                (int)(15 + accent.G * 0.13),
                (int)(17 + accent.B * 0.13));
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(Bg))
                e.Graphics.FillRectangle(b, new Rectangle(Point.Empty, e.ToolStrip.Size));
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            Rectangle r = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            using (Pen p = new Pen(Border, 1.0f))
                e.Graphics.DrawRectangle(p, r);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected || !e.Item.Enabled) return;
            Rectangle r = new Rectangle(3, 1, e.Item.Width - 6, e.Item.Height - 2);
            using (SolidBrush b = new SolidBrush(_highlight))
                e.Graphics.FillRectangle(b, r);
            using (Pen p = new Pen(Color.FromArgb(70, _accent.R, _accent.G, _accent.B), 1.0f))
                e.Graphics.DrawRectangle(p, r.X, r.Y, r.Width - 1, r.Height - 1);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            Color color = e.Item.Enabled ? (e.Item.Selected ? Color.White : TextIdle) : Color.FromArgb(105, 113, 118);
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
            // v2 fix: TextRectangle is already in the item's drawing coordinates. Mixing it with
            // Item.Bounds.Top pushed every row except the first one outside its clip rectangle,
            // which is why the old tray menu looked empty.
            // v2.1 fix: center each label vertically inside the full row height; the old TextRectangle
            // sat slightly high once item padding was applied.
            Rectangle textRect = e.TextRectangle;
            int textLeft = textRect.Left > 0 ? textRect.Left : 28;
            Rectangle rowRect = new Rectangle(textLeft, 0, Math.Max(10, e.Item.Width - textLeft - 10), e.Item.Height);
            TextRenderer.DrawText(e.Graphics, e.Item.Text, e.Item.Font, rowRect, color, flags);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            SmoothingMode old = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle b = e.ImageRectangle;
            float x = b.Left + b.Width * 0.5f - 5f;
            float y = b.Top + b.Height * 0.5f;
            using (Pen p = new Pen(_accent, 1.9f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;
                e.Graphics.DrawLines(p, new PointF[]
                {
                    new PointF(x, y + 0.5f),
                    new PointF(x + 3.4f, y + 4.0f),
                    new PointF(x + 9.4f, y - 4.2f)
                });
            }
            e.Graphics.SmoothingMode = old;
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (Pen p = new Pen(Separator, 1.0f))
                e.Graphics.DrawLine(p, 12, y, e.Item.Width - 12, y);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            // Keep the dropdown a single flat dark surface.
        }
    }

    internal sealed class DarkColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground { get { return Color.FromArgb(18, 21, 23); } }
        public override Color MenuBorder { get { return Color.FromArgb(48, 55, 59); } }
        public override Color MenuItemBorder { get { return Color.FromArgb(18, 21, 23); } }
        public override Color MenuItemSelected { get { return Color.FromArgb(30, 44, 31); } }
        public override Color ImageMarginGradientBegin { get { return Color.FromArgb(18, 21, 23); } }
        public override Color ImageMarginGradientMiddle { get { return Color.FromArgb(18, 21, 23); } }
        public override Color ImageMarginGradientEnd { get { return Color.FromArgb(18, 21, 23); } }
        public override Color SeparatorDark { get { return Color.FromArgb(42, 48, 52); } }
        public override Color SeparatorLight { get { return Color.FromArgb(42, 48, 52); } }
    }
}