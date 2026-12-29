// PULSE · 轻量系统监控面板
// Copyright © 2026 Gacob2014. All rights reserved.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace PulseMonitor
{
    /// <summary>v2.2: slimmer settings dialog — nine accents, three sliders, 4x2 monitors, 2x2 behavior array, no helper blurbs.</summary>
    public sealed class SettingsWindow : Window
    {
        private readonly MainWindow _owner;
        private readonly AppSettings _settings;
        private readonly bool _snapshotMode;
        private readonly List<ColorSwatch> _swatches = new List<ColorSwatch>();
        private readonly Dictionary<MonitorKind, ToggleChip> _chips = new Dictionary<MonitorKind, ToggleChip>();
        private Border _card;
        private HueSlider _hue;
        private TextBlock _hexLabel;
        private ValueSlider _bgSlider, _cardSlider;
        private TextBlock _bgValue, _cardValue;
        private ToggleChip _chipHide, _chipIgnore, _chipStartup, _chipTactical;
        private Border _langBtn;
        private TextBlock _note;
        private DispatcherTimer _noteTimer;
        private bool _syncingHue;
        private bool _quiet;
        private bool _dragging;
        private Point _dragCursor;
        private double _dragLeft, _dragTop;
        private UIElement _dragHeader;

        public SettingsWindow(MainWindow owner, AppSettings settings, bool snapshot)
        {
            _owner = owner;
            _settings = settings;
            _snapshotMode = snapshot;

            Title = Loc.T("PULSE 设置", "PULSE Settings");
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            WindowStartupLocation = WindowStartupLocation.Manual;
            SizeToContent = SizeToContent.Height;
            Width = 348;
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;
            Topmost = !snapshot;

            // The dialog always keeps a neutral dark chrome, even while the panel runs in tactical red.
            bool prevTactical = Palette.Tactical;
            Palette.Tactical = false;
            try
            {
                InitializeResources();
                BuildUi();
                ApplyAccentVisuals(_settings.Accent);
            }
            finally
            {
                Palette.Tactical = prevTactical;
            }
            PreviewKeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Escape)
                {
                    e.Handled = true;
                    Close();
                }
            };
            Closed += OnClosed;
        }

        private void InitializeResources()
        {
            Color accent = _settings.Accent;
            Resources["AccentBrush"] = Palette.Freeze(accent);
            Resources["AccentBrightBrush"] = Palette.Freeze(Theme.Lighten(accent, 0.3));
            Resources["AccentSoftBrush"] = Palette.Freeze(accent, 0x28);
            Resources["AccentBorderBrush"] = Palette.Freeze(accent, 0x8E);

            Style tip = new Style(typeof(ToolTip));
            tip.Setters.Add(new Setter(Control.BackgroundProperty, Palette.Freeze(Color.FromRgb(0x1A, 0x1E, 0x20))));
            tip.Setters.Add(new Setter(Control.ForegroundProperty, Palette.TextPrimary));
            tip.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.Freeze(Color.FromRgb(0x38, 0x40, 0x44))));
            tip.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(1)));
            tip.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(8, 4, 8, 4)));
            tip.Setters.Add(new Setter(Control.FontSizeProperty, 11.0));
            tip.Setters.Add(new Setter(Control.FontFamilyProperty, Palette.TextFont));
            Resources[typeof(ToolTip)] = tip;
        }

        private void BuildUi()
        {
            _card = new Border();
            _card.CornerRadius = new CornerRadius(14);
            _card.BorderThickness = new Thickness(1);
            _card.BorderBrush = Palette.Freeze(Color.FromRgb(0x2D, 0x34, 0x38));
            LinearGradientBrush bg = new LinearGradientBrush();
            bg.StartPoint = new Point(0, 0);
            bg.EndPoint = new Point(1, 1);
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(0x17, 0x1B, 0x1E), 0.0));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(0x10, 0x13, 0x15), 0.5));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(0x0A, 0x0C, 0x0D), 1.0));
            bg.Freeze();
            _card.Background = bg;
            _card.Padding = new Thickness(16, 12, 16, 11);

            StackPanel root = new StackPanel();
            _card.Child = root;

            // ---- title row
            Grid header = new Grid();
            header.Height = 26;
            header.Background = Brushes.Transparent;
            header.Cursor = Cursors.SizeAll;
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            BrandMark mark = new BrandMark();
            mark.Width = 18; mark.Height = 18;
            mark.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(mark, 0);
            header.Children.Add(mark);
            TextBlock brand = UiHelp.Text("PULSE", 19, Palette.TextPrimary, FontWeights.Bold, Palette.BrandFont);
            brand.VerticalAlignment = VerticalAlignment.Center;
            brand.Margin = new Thickness(7, 0, 0, 1);
            Grid.SetColumn(brand, 1);
            header.Children.Add(brand);
            TextBlock title = UiHelp.Text(Loc.T("设置", "Settings"), 12.5, Palette.TextSecondary, FontWeights.Medium, Palette.TextFont);
            title.VerticalAlignment = VerticalAlignment.Center;
            title.Margin = new Thickness(9, 1, 0, 0);
            Grid.SetColumn(title, 2);
            header.Children.Add(title);

            _langBtn = BuildLangButton();
            _langBtn.VerticalAlignment = VerticalAlignment.Center;
            _langBtn.Margin = new Thickness(0, 0, 5, 0);
            Grid.SetColumn(_langBtn, 3);
            header.Children.Add(_langBtn);

            IconButton close = new IconButton(Icons.Close, 26, 11, Loc.T("关闭设置", "Close settings"), delegate { Close(); }, true);
            close.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(close, 4);
            header.Children.Add(close);
            header.MouseLeftButtonDown += Header_MouseLeftButtonDown;
            header.MouseMove += Header_MouseMove;
            header.MouseLeftButtonUp += Header_MouseLeftButtonUp;
            header.LostMouseCapture += delegate { if (_dragging) EndDrag(); };
            root.Children.Add(header);

            // ---- theme (label + hex on the left; tactical moved into the Behavior 2 x 2 grid in v2.5)
            Grid themeHead = new Grid();
            themeHead.Height = 26;
            themeHead.Margin = new Thickness(0, 10, 0, 0);
            themeHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            themeHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            StackPanel themeTitles = new StackPanel();
            themeTitles.Orientation = Orientation.Horizontal;
            themeTitles.VerticalAlignment = VerticalAlignment.Center;
            TextBlock themeLabel = UiHelp.Text(Loc.T("主题色", "Accent"), 11, Palette.TextSecondary, FontWeights.Medium, Palette.TextFont);
            themeLabel.VerticalAlignment = VerticalAlignment.Center;
            themeTitles.Children.Add(themeLabel);
            _hexLabel = UiHelp.Text("#44D62C", 8.8, Palette.Muted, FontWeights.SemiBold, Palette.Latin);
            _hexLabel.VerticalAlignment = VerticalAlignment.Center;
            _hexLabel.Margin = new Thickness(6, 0, 0, 1);
            _hexLabel.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
            themeTitles.Children.Add(_hexLabel);
            Grid.SetColumn(themeTitles, 0);
            themeHead.Children.Add(themeTitles);

            root.Children.Add(themeHead);

            WrapPanel swatchRow = new WrapPanel();
            swatchRow.Orientation = Orientation.Horizontal;
            swatchRow.Margin = new Thickness(0, 5, 0, 0);
            for (int i = 0; i < Theme.Presets.Length; i++)
            {
                ThemePreset preset = Theme.Presets[i];
                ColorSwatch sw = new ColorSwatch(preset.Color, preset.Name + "  " + preset.Hex, ChoosePreset);
                sw.Margin = new Thickness(0, 0, 6, 0);
                swatchRow.Children.Add(sw);
                _swatches.Add(sw);
            }
            root.Children.Add(swatchRow);

            _hue = new HueSlider();
            _hue.Height = 24;
            _hue.Margin = new Thickness(0, 3, 0, 0);
            _hue.Hue = _settings.Hue;
            _hue.HueChanged += OnHueChanged;
            root.Children.Add(_hue);

            // ---- backdrop opacity (no helper text)
            root.Children.Add(SliderHead(Loc.T("背景不透明度", "Backdrop opacity"), out _bgValue, 10));
            _bgSlider = new ValueSlider();
            _bgSlider.Height = 24;
            _bgSlider.Minimum = 0.0;
            _bgSlider.Maximum = 1.0;
            _bgSlider.Margin = new Thickness(0, 1, 0, 0);
            _bgSlider.Value = Math.Max(0.0, Math.Min(1.0, _settings.UiOpacity));
            _bgSlider.ValueChanged += OnBgOpacityChanged;
            root.Children.Add(_bgSlider);

            // ---- module opacity (renamed; no helper text)
            root.Children.Add(SliderHead(Loc.T("模块不透明度", "Module opacity"), out _cardValue, 8));
            _cardSlider = new ValueSlider();
            _cardSlider.Height = 24;
            _cardSlider.Minimum = 0.0;
            _cardSlider.Maximum = 1.0;
            _cardSlider.Margin = new Thickness(0, 1, 0, 0);
            _cardSlider.Value = Math.Max(0.0, Math.Min(1.0, _settings.CardOpacity));
            _cardSlider.ValueChanged += OnCardOpacityChanged;
            root.Children.Add(_cardSlider);

            root.Children.Add(MakeDivider(9));

            // ---- monitors: 4 x 2 chips, one word each
            root.Children.Add(SimpleHead(Loc.T("监视内容", "Monitored"), 9));

            Grid chipGrid = new Grid();
            chipGrid.Margin = new Thickness(0, 6, 0, 0);
            for (int c = 0; c < 4; c++)
            {
                if (c > 0) chipGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
                chipGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }
            chipGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(28) });
            chipGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(4) });
            chipGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(28) });

            AddChip(chipGrid, 0, 0, MonitorKind.Cpu, Loc.T("CPU", "CPU"), Loc.T("CPU 使用率与封装功耗（Intel RAPL）", "CPU load and package power (Intel RAPL)"));
            AddChip(chipGrid, 2, 0, MonitorKind.Gpu, Loc.T("GPU", "GPU"), Loc.T("独立显卡使用率、功耗与显存（NVIDIA NVML）", "GPU load, power and VRAM (NVIDIA NVML)"));
            AddChip(chipGrid, 4, 0, MonitorKind.Ram, Loc.T("内存", "RAM"), Loc.T("系统物理内存占用", "System physical memory usage"));
            AddChip(chipGrid, 6, 0, MonitorKind.Vram, Loc.T("显存", "VRAM"), Loc.T("独立显卡显存占用", "GPU memory usage"));
            AddChip(chipGrid, 0, 2, MonitorKind.Temp, Loc.T("温度", "Temp"), Loc.T("CPU 温度来自 Razer EC / 主板传感器，GPU 温度来自 NVML；台式机 CPU 温度通常需要管理员权限的硬件传感器", "CPU temp from Razer EC / board sensors, GPU temp from NVML; desktops usually need an admin sensor helper"));
            AddChip(chipGrid, 2, 2, MonitorKind.Fan, Loc.T("风扇", "Fan"), Loc.T("Blade 通过 EC 读取实际转速；NVIDIA 显卡通过 NVML 读取风扇占空比（%）", "Blade reads EC RPM; NVIDIA GPUs report fan duty (%) through NVML"));
            AddChip(chipGrid, 4, 2, MonitorKind.Fps, Loc.T("帧率", "FPS"), Loc.T("DXGI 桌面复制帧计数：反映窗口化游戏、视频与桌面合成帧率，全屏独占游戏可能读不到", "DXGI desktop duplication frame counter: windowed games, video and desktop compositing; exclusive fullscreen may not be visible"));
            AddChip(chipGrid, 6, 2, MonitorKind.Battery, Loc.T("电池", "Battery"), Loc.T("笔记本电池电量与供电状态", "Laptop battery level and power state"));
            root.Children.Add(chipGrid);

            root.Children.Add(MakeDivider(9));

            // ---- behavior: 2 x 2 array
            root.Children.Add(SimpleHead(Loc.T("窗口行为", "Behavior"), 9));

            Grid behGrid = new Grid();
            behGrid.Margin = new Thickness(0, 6, 0, 0);
            behGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            behGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(7) });
            behGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            behGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(28) });
            behGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(5) });
            behGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(28) });

            // v2.4: PULSE is always on top; the click-through toggle is named 穿透模式 and is pure click-through.
            _chipHide = new ToggleChip(Loc.T("自动隐藏", "Auto-hide"), Loc.T("鼠标移开后收起到屏幕边缘，悬停边缘把手展开", "Tuck into the screen edge when idle; hover the handle to expand"), delegate(bool on) { _owner.SettingsSetAutoHide(on); });
            _chipIgnore = new ToggleChip(Loc.T("穿透模式", "Click-through"), Loc.T("忽略鼠标，点击直接穿透到下方窗口；开启时取消自动隐藏，进入全屏游戏或全屏程序时自动启用、退出后还原。可在托盘菜单关闭", "Ignore the mouse and pass clicks straight through to the window below. Turns auto-hide off while on; engages automatically for a fullscreen game/app and restores on exit. Turn it off from the tray menu."), delegate(bool on) { _owner.SettingsSetIgnoreMouse(on); });
            _chipStartup = new ToggleChip(Loc.T("开机自启动", "Start with Windows"), Loc.T("登录 Windows 后自动运行 PULSE", "Launch PULSE when you sign in to Windows"), delegate(bool on) { OnStartupToggled(on); });
            // v2.5: tactical mode joins the Behavior 2 x 2 grid.
            _chipTactical = new ToggleChip(Loc.T("战术模式", "Tactical"), Loc.T("切换为紧凑的纯红色数字界面：只保留各项读数，去掉仪表与图表", "Switch to a compact pure-red numeric readout: readings only, no gauges or graphs"), delegate(bool on) { OnTacticalToggled(on); });

            _chipHide.SetOnSilently(_settings.AutoHide);
            _chipIgnore.SetOnSilently(_owner.IsIgnoreMouseOn);
            _chipStartup.SetOnSilently(_settings.AutoStart);
            _chipTactical.SetOnSilently(_settings.TacticalMode);

            Grid.SetColumn(_chipHide, 0); Grid.SetRow(_chipHide, 0);
            Grid.SetColumn(_chipIgnore, 2); Grid.SetRow(_chipIgnore, 0);
            Grid.SetColumn(_chipStartup, 0); Grid.SetRow(_chipStartup, 2);
            Grid.SetColumn(_chipTactical, 2); Grid.SetRow(_chipTactical, 2);
            behGrid.Children.Add(_chipHide);
            behGrid.Children.Add(_chipIgnore);
            behGrid.Children.Add(_chipStartup);
            behGrid.Children.Add(_chipTactical);
            root.Children.Add(behGrid);

            // ---- footer
            Grid footer = new Grid();
            footer.Margin = new Thickness(0, 9, 0, 0);
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _note = UiHelp.Text(Loc.T("更改即时生效并自动保存", "Changes save automatically"), 8.6, Palette.Muted, FontWeights.Normal, Palette.TextFont);
            _note.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_note, 0);
            footer.Children.Add(_note);
            TextBlock source = UiHelp.Text("V1.01 · NVML · RAPL · DXGI", 7.6, Palette.MutedDim, FontWeights.SemiBold, Palette.Latin);
            source.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(source, 1);
            footer.Children.Add(source);
            root.Children.Add(footer);

            Content = _card;
        }

        private Border BuildLangButton()
        {
            Border b = new Border();
            b.Height = 22;
            b.MinWidth = 30;
            b.Padding = new Thickness(7, 0, 7, 0);
            b.CornerRadius = new CornerRadius(6);
            b.BorderThickness = new Thickness(1);
            b.BorderBrush = Palette.Freeze(Color.FromRgb(0x33, 0x3B, 0x3F));
            b.Background = Palette.Freeze(Color.FromRgb(0x17, 0x1B, 0x1D));
            b.Cursor = Cursors.Hand;
            b.Focusable = false;
            b.ToolTip = Loc.T("Switch to English", "切换为中文");
            TextBlock t = new TextBlock();
            t.Text = Loc.English ? "中" : "EN";
            t.FontFamily = Loc.English ? Palette.TextFont : Palette.Latin;
            t.FontSize = 9.4;
            t.FontWeight = FontWeights.SemiBold;
            t.Foreground = Palette.TextSecondary;
            t.VerticalAlignment = VerticalAlignment.Center;
            t.HorizontalAlignment = HorizontalAlignment.Center;
            t.IsHitTestVisible = false;
            b.Child = t;
            b.MouseEnter += delegate
            {
                b.Background = Palette.Freeze(Color.FromRgb(0x22, 0x28, 0x2C));
                t.Foreground = Palette.TextPrimary;
            };
            b.MouseLeave += delegate
            {
                b.Background = Palette.Freeze(Color.FromRgb(0x17, 0x1B, 0x1D));
                t.Foreground = Palette.TextSecondary;
            };
            b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton != MouseButton.Left) return;
                e.Handled = true;
                ToggleLanguage();
            };
            return b;
        }

        private void ToggleLanguage()
        {
            _owner.SwitchLanguageFromDialog(!_settings.English);
        }

        private void AddChip(Grid grid, int col, int row, MonitorKind kind, string text, string tip)
        {
            ToggleChip chip = new ToggleChip(text, tip, delegate(bool on) { OnChipToggled(kind, on); });
            chip.SetOnSilently(_settings.GetMonitor(kind));
            Grid.SetColumn(chip, col);
            Grid.SetRow(chip, row);
            grid.Children.Add(chip);
            _chips[kind] = chip;
        }

        private static Grid SimpleHead(string text, double topMargin)
        {
            Grid g = new Grid();
            g.Margin = new Thickness(0, topMargin, 0, 0);
            TextBlock z = UiHelp.Text(text, 11, Palette.TextSecondary, FontWeights.Medium, Palette.TextFont);
            z.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(z);
            return g;
        }

        // One-line section head: title on the left, live value on the right. No helper text.
        private Grid SliderHead(string title, out TextBlock valueText, double topMargin)
        {
            Grid g = new Grid();
            g.Margin = new Thickness(0, topMargin, 0, 0);
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            TextBlock z = UiHelp.Text(title, 11, Palette.TextSecondary, FontWeights.Medium, Palette.TextFont);
            z.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(z, 0);
            g.Children.Add(z);

            valueText = UiHelp.Text("", 11, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin);
            valueText.VerticalAlignment = VerticalAlignment.Center;
            valueText.HorizontalAlignment = HorizontalAlignment.Right;
            valueText.Margin = new Thickness(0, 0, 2, 0);
            valueText.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
            Grid.SetColumn(valueText, 1);
            g.Children.Add(valueText);
            return g;
        }

        private static Border MakeDivider(double margin)
        {
            Border line = new Border();
            line.Height = 1;
            line.Background = Palette.Freeze(Color.FromRgb(0x24, 0x2A, 0x2D));
            line.Margin = new Thickness(0, margin, 0, 0);
            return line;
        }

        // ------------------------------------------------------------------ dragging & magnetic snapping

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            // v2.1 fix: never start a drag when the click lands on the language or close button.
            DependencyObject d = e.OriginalSource as DependencyObject;
            while (d != null && d != _card)
            {
                if (d is IconButton || d == _langBtn) return;
                d = VisualTreeHelper.GetParent(d);
            }
            PresentationSource src = PresentationSource.FromVisual(this);
            if (src == null || src.CompositionTarget == null) return;
            System.Drawing.Point cp;
            if (!GetCursorPos(out cp)) return;
            Matrix m = src.CompositionTarget.TransformFromDevice;
            _dragCursor = m.Transform(new Point(cp.X, cp.Y));
            _dragLeft = Left;
            _dragTop = Top;
            _dragging = true;
            _dragHeader = sender as UIElement;
            if (_dragHeader != null) _dragHeader.CaptureMouse();
            e.Handled = true;
        }

        private void Header_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragging) return;
            if (e.LeftButton != MouseButtonState.Pressed) { EndDrag(); return; }
            System.Drawing.Point cp;
            if (!GetCursorPos(out cp)) return;
            PresentationSource src = PresentationSource.FromVisual(this);
            if (src == null || src.CompositionTarget == null) return;
            Matrix m = src.CompositionTarget.TransformFromDevice;
            Point now = m.Transform(new Point(cp.X, cp.Y));
            double left = _dragLeft + (now.X - _dragCursor.X);
            double top = _dragTop + (now.Y - _dragCursor.Y);
            SnapDialog(ref left, ref top);
            Left = left;
            Top = top;
        }

        private void Header_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_dragging) EndDrag();
        }

        private void EndDrag()
        {
            if (!_dragging) return;
            _dragging = false;
            if (_dragHeader != null && _dragHeader.IsMouseCaptured) _dragHeader.ReleaseMouseCapture();
            _dragHeader = null;
        }

        // Magnetic snapping to the main panel edges and the work-area edges, then a hard clamp on-screen.
        private void SnapDialog(ref double left, ref double top)
        {
            double dw = ActualWidth > 0 ? ActualWidth : Width;
            double dh = ActualHeight > 0 ? ActualHeight : 540;
            double gap = 10.0, thr = 16.0;

            Rect panel = _owner.GetPanelRect();
            double leftOfPanel = panel.Left - gap - dw;
            double rightOfPanel = panel.Right + gap;
            if (Math.Abs(left - leftOfPanel) <= thr) left = leftOfPanel;
            else if (Math.Abs(left - rightOfPanel) <= thr) left = rightOfPanel;
            if (Math.Abs(top - panel.Top) <= thr) top = panel.Top;
            if (Math.Abs((top + dh) - panel.Bottom) <= thr) top = panel.Bottom - dh;
            if (Math.Abs((top + dh / 2.0) - (panel.Top + panel.Height / 2.0)) <= thr) top = panel.Top + panel.Height / 2.0 - dh / 2.0;

            Rect wa = _owner.GetWorkAreaPublic();
            if (Math.Abs(left - wa.Left) <= thr) left = wa.Left;
            else if (Math.Abs((left + dw) - wa.Right) <= thr) left = wa.Right - dw;
            if (Math.Abs(top - wa.Top) <= thr) top = wa.Top;
            else if (Math.Abs((top + dh) - wa.Bottom) <= thr) top = wa.Bottom - dh;

            if (left < wa.Left) left = wa.Left;
            if (left + dw > wa.Right) left = wa.Right - dw;
            if (top < wa.Top) top = wa.Top;
            if (top + dh > wa.Bottom) top = wa.Bottom - dh;
        }

        // ------------------------------------------------------------------ theme

        public void ApplyAccentVisuals(Color color)
        {
            Resources["AccentBrush"] = Palette.Freeze(color);
            Resources["AccentBrightBrush"] = Palette.Freeze(Theme.Lighten(color, 0.3));
            Resources["AccentSoftBrush"] = Palette.Freeze(color, 0x28);
            Resources["AccentBorderBrush"] = Palette.Freeze(color, 0x8E);
            if (_hexLabel != null) _hexLabel.Text = Theme.ToHex(color);
            for (int i = 0; i < _swatches.Count; i++)
                _swatches[i].Selected = _swatches[i].SwatchColor == color;
        }

        private void ChoosePreset(Color color)
        {
            _settings.Accent = color;
            _settings.Hue = Theme.HueOf(color);
            _syncingHue = true;
            if (_hue != null) _hue.Hue = _settings.Hue;
            _syncingHue = false;
            ApplyAccentVisuals(color);
            _owner.ApplyAccentFromDialog();
        }

        private void OnHueChanged(double hue)
        {
            if (_syncingHue) return;
            _settings.Hue = hue;
            Color color = Theme.FromHue(hue, 0.72, 0.90);
            _settings.Accent = color;
            ApplyAccentVisuals(color);
            _owner.ApplyAccentFromDialog();
        }

        private void OnBgOpacityChanged(double value)
        {
            if (_bgValue != null)
                _bgValue.Text = Math.Round(value * 100.0).ToString("0", CultureInfo.InvariantCulture) + "%";
            _settings.UiOpacity = value;
            _owner.ApplyOpacityFromDialog();
        }

        private void OnCardOpacityChanged(double value)
        {
            if (_cardValue != null)
                _cardValue.Text = Math.Round(value * 100.0).ToString("0", CultureInfo.InvariantCulture) + "%";
            _settings.CardOpacity = value;
            _owner.ApplyOpacityFromDialog();
        }

        private void OnChipToggled(MonitorKind kind, bool on)
        {
            _settings.SetMonitor(kind, on);
            _owner.ApplyMonitorSettingsFromDialog();
        }

        private void OnStartupToggled(bool on)
        {
            bool ok = _owner.SettingsSetAutoStart(on);
            if (!ok)
            {
                if (_chipStartup != null) _chipStartup.SetOnSilently(_settings.AutoStart);
                ShowNote(Loc.T("无法写入开机启动项，请检查系统权限", "Could not update the startup entry. Check your permissions."), true);
            }
        }

        private void OnTacticalToggled(bool on)
        {
            _settings.TacticalMode = on;
            _owner.ApplyTacticalFromDialog();
            SyncBehavior();
        }

        // Called by the main window after it rebuilds itself in or out of tactical red.
        public void OnOwnerTacticalChanged()
        {
            SyncBehavior();
        }

        public void SyncBehavior()
        {
            if (_chipHide != null) _chipHide.SetOnSilently(_settings.AutoHide);
            if (_chipIgnore != null) _chipIgnore.SetOnSilently(_owner.IsIgnoreMouseOn);
            if (_chipStartup != null) _chipStartup.SetOnSilently(_settings.AutoStart);
            if (_chipTactical != null) _chipTactical.SetOnSilently(_settings.TacticalMode);
        }

        public void RefreshValues()
        {
            if (_bgSlider != null) _bgSlider.Value = Math.Max(0.0, Math.Min(1.0, _settings.UiOpacity));
            if (_bgValue != null) _bgValue.Text = Math.Round(_settings.UiOpacity * 100.0).ToString("0", CultureInfo.InvariantCulture) + "%";
            if (_cardSlider != null) _cardSlider.Value = Math.Max(0.0, Math.Min(1.0, _settings.CardOpacity));
            if (_cardValue != null) _cardValue.Text = Math.Round(_settings.CardOpacity * 100.0).ToString("0", CultureInfo.InvariantCulture) + "%";
            foreach (KeyValuePair<MonitorKind, ToggleChip> pair in _chips)
                pair.Value.SetOnSilently(_settings.GetMonitor(pair.Key));
            ApplyAccentVisuals(_settings.Accent);
            SyncBehavior();
        }

        private void ShowNote(string text, bool error)
        {
            if (_note == null) return;
            _note.Text = text;
            _note.Foreground = error ? Palette.Freeze(Color.FromRgb(0xFF, 0x7F, 0x6E)) : Palette.Muted;
            if (_noteTimer == null)
            {
                _noteTimer = new DispatcherTimer();
                _noteTimer.Interval = TimeSpan.FromSeconds(3.5);
                _noteTimer.Tick += delegate
                {
                    _noteTimer.Stop();
                    if (_note != null)
                    {
                        _note.Text = Loc.T("更改即时生效并自动保存", "Changes save automatically");
                        _note.Foreground = Palette.Muted;
                    }
                };
            }
            _noteTimer.Stop();
            _noteTimer.Start();
        }

        public void CloseQuietly()
        {
            _quiet = true;
            Close();
        }

        private void OnClosed(object sender, EventArgs e)
        {
            if (_noteTimer != null) _noteTimer.Stop();
            if (!_snapshotMode)
            {
                if (!_quiet) _owner.SaveSettingsNow();
                _owner.NotifySettingsClosed(this);
            }
        }

        public void CaptureTo(string path)
        {
            if (string.IsNullOrEmpty(path) || _card == null) return;
            _card.UpdateLayout();
            double cw = _card.ActualWidth, ch = _card.ActualHeight;
            const double scale = 2.0;
            int w = (int)Math.Round(cw * scale);
            int h = (int)Math.Round(ch * scale);
            RenderTargetBitmap rtb = new RenderTargetBitmap(w, h, 96.0 * scale, 96.0 * scale, PixelFormats.Pbgra32);
            VisualBrush vb = new VisualBrush(_card);
            vb.ViewboxUnits = BrushMappingMode.Absolute;
            vb.Viewbox = new Rect(0, 0, cw, ch);
            vb.Stretch = Stretch.Fill;
            DrawingVisual dv = new DrawingVisual();
            using (DrawingContext dc = dv.RenderOpen())
            {
                LinearGradientBrush backdrop = new LinearGradientBrush();
                backdrop.StartPoint = new Point(0, 0);
                backdrop.EndPoint = new Point(1, 1);
                backdrop.GradientStops.Add(new GradientStop(Color.FromRgb(0x33, 0x3A, 0x44), 0));
                backdrop.GradientStops.Add(new GradientStop(Color.FromRgb(0x0E, 0x10, 0x14), 1));
                dc.DrawRectangle(backdrop, null, new Rect(0, 0, cw, ch));
                dc.DrawRectangle(vb, null, new Rect(0, 0, cw, ch));
            }
            rtb.Render(dv);
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            using (FileStream fs = File.Create(path)) encoder.Save(fs);
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetCursorPos(out System.Drawing.Point point);
    }
}