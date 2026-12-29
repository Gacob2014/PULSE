// PULSE · 轻量系统监控面板
// Copyright © 2026 Gacob2014. All rights reserved.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Path = System.Windows.Shapes.Path;

namespace PulseMonitor
{
    public sealed class MainWindow : Window
    {
        private const double FullW = 320.0;
        // v2.3: compact numeric tactical panel and horizontal top-docked bar.
        private const double TacW = 188.0;
        // v1.00: fixed content slots + clear group rhythm. Related items stay close, independent groups breathe.
        // v1.01: power / temperature / battery readouts are 1.5x larger, so their slots grow to keep everything aligned.
        private const double FallbackDockW = 704.0;
        private const double DockPadLeft = 16.0;
        private const double DockPadRight = 14.0;
        private const double DockGapTight = 12.0;      // RAM <-> VRAM
        private const double DockGapPair = 18.0;       // CPU <-> GPU
        private const double DockGapGroup = 22.0;      // gauge / memory / temp / FPS groups
        private const double DockGapBattery = 24.0;    // FPS <-> battery
        private const double DockGapActions = 14.0;    // battery (or FPS) <-> action buttons
        private const double DockBlockBig = 106.0;
        private const double DockBlockMem = 58.0;
        private const double DockBlockTemp = 60.0;
        private const double DockBlockFps = 48.0;
        private const double DockBlockBattery = 38.0;
        private const double DockSmallValueSize = 15.75;
        private const double DockContentH = 38.0;
        private const double DockCaptionH = 11.0;
        private const double DockValueH = 27.0;
        private const double CenterSnapThreshold = 28.0;
        private const double FallbackPanelH = 384.0;
        private const double FallbackTacH = 182.0;
        private const double FallbackDockH = 56.0;
        private const double ShadowPad = 20.0;
        private const double SnapThreshold = 22.0;
        internal static int SnapshotDelayMs = 2700;
        internal static string SnapshotDialogPath = null;

        private readonly AppSettings _settings;
        private readonly SensorEngine _engine;
        private readonly bool _snapshotMode;
        private readonly string _snapshotPath;
        private readonly bool _openSettingsInstant;
        private Color _accent;
        private double _uiOpacity = 1.0;
        private double _cardOpacity = 0.94;
        private Sample _lastSample;
        private bool _collapsed;
        private bool _animating;
        private bool _dragging;
        private bool _closing;
        private bool _trayMenuOpen;
        private bool _ignoreMouse;
        private bool _autoIgnoreActive;
        private bool _autoHideBeforeFullscreen;
        private IntPtr _suppressedAutoForFg = IntPtr.Zero;
        private bool _ignoreHookAdded;
        private bool _topDocked;
        private bool _hasBattery;
        private string _dockSide;
        private string _collapseSide = "right";
        private double _normalLeft, _normalTop;
        private double _collapseCenterY;
        private double _collapseCenterX;
        private Point _dragStartCursorDip;
        private double _dragStartLeft, _dragStartTop;
        private UIElement _dragElement;
        private DateTime _lastInside = DateTime.UtcNow;
        private DateTime _loadedAt = DateTime.UtcNow;
        private int _sampleCount;
        private string _lastCpuModel = "";
        private string _lastGpuModel = "";
        private readonly List<FooterTextToggle> _tacticalToggles = new List<FooterTextToggle>();
        private readonly List<FooterTextToggle> _hideToggles = new List<FooterTextToggle>();
        private readonly List<FooterTextToggle> _ignoreToggles = new List<FooterTextToggle>();
        private readonly List<IconButton> _closeButtons = new List<IconButton>();

        private Border _card;
        private Grid _rootGrid;
        private Grid _cardGrid;
        private Border _glowOverlay;
        private ShadowLayer _shadow;
        private Border _contentHost;
        private Grid _header;
        private Grid _tacHeader;
        private StackPanel _tacRoot;
        private Border _dockBar;
        private UIElement _normalContent, _tacticalContent, _dockContent;
        private StackPanel _topRow;
        private Border _cpuCard, _gpuCard, _memoryCard, _graphCard;
        private Grid _memoryGrid;
        private StackPanel _ramCol, _vramCol;
        private Border _memDivider;
        private EdgeHandleWindow _handleWin;
        private SettingsWindow _settingsWin;
        private TranslateTransform _cardTransform;

        // normal vertical panel fields
        private RingGauge _cpuRing, _gpuRing;
        private HistoryGraph _history;
        private SegmentedBar _ramBar, _vramBar;
        private BatteryIcon _batteryIcon;
        private StackPanel _batteryWrap;
        private TextBlock _batteryText;
        private TextBlock _cpuPower, _gpuPower;
        private TextBlock _cpuTempVal, _cpuTempUnit, _cpuFanVal, _cpuFanUnit;
        private TextBlock _gpuTempVal, _gpuTempUnit, _gpuFanVal, _gpuFanUnit;
        private TextBlock _ramPct, _ramDetail, _vramPct, _vramDetail;
        private Grid _cpuStats, _gpuStats;
        private StackPanel _cpuTempWrap, _cpuFanWrap, _gpuTempWrap, _gpuFanWrap;
        private Ellipse _legendCpuDot, _legendGpuDot;
        private TextBlock _legendCpuLabel, _legendGpuLabel;
        private FooterTextToggle _tacticalBtn;
        private FooterTextToggle _hideBtn;
        private FooterTextToggle _ignoreBtn;
        private StackPanel _fpsWrap;
        private TextBlock _fpsVal;
        private TextBlock _fpsLabel, _graphTitle, _ramZh, _vramZh;
        private StackPanel _cpuTitle, _gpuTitle;
        private IconButton _closeBtn;

        // compact vertical tactical readout (numbers only, no diagrams)
        private Grid _tacCpuRow, _tacGpuRow, _tacRamRow, _tacVramRow, _tacTempRow, _tacFanRow, _tacFpsRow, _tacBatteryRow;
        private TextBlock _tacCpuLabel, _tacGpuLabel, _tacMemLabel, _tacVramLabel, _tacTempLabel, _tacFanLabel, _tacFpsLabel, _tacBatteryLabel;
        private TextBlock _tacCpuVal, _tacGpuVal, _tacRamVal, _tacVramVal, _tacTempVal, _tacFanVal, _tacFpsVal, _tacBatteryVal;
        private FooterTextToggle _tacTacticalBtn, _tacHideBtn, _tacIgnoreBtn;
        private IconButton _tacCloseBtn;

        // horizontal top-docked bar (also used as the top-docked tactical bar):
        // big bold CPU/GPU numbers with label+power stacked to their right, memory as energy cells, big FPS.
        private double _dockPanelWidth = FallbackDockW;
        private StackPanel _dockCpuBlock, _dockGpuBlock, _dockRamBlock, _dockVramBlock, _dockTempBlock, _dockFpsBlock, _dockBatteryBlock;
        private StackPanel _dockRightStack;
        private TextBlock _dockCpuPct, _dockGpuPct, _dockCpuCap, _dockGpuCap, _dockCpuPower, _dockGpuPower;
        private TextBlock _dockRamCap, _dockVramCap, _dockRamPct, _dockVramPct, _dockTempCap, _dockTempVal, _dockFpsCap, _dockFpsVal, _dockBatteryCap, _dockBatteryVal;
        private SegmentedBar _dockRamBar, _dockVramBar;
        private FooterTextToggle _dockTacticalBtn, _dockHideBtn, _dockIgnoreBtn;
        private IconButton _dockCloseBtn;

        private DispatcherTimer _timer;
        private DispatcherTimer _topTimer;
        private DispatcherTimer _saveTimer;
        private TrayController _tray;

        private static readonly SolidColorBrush ShieldBackground = Palette.Freeze(Color.FromArgb(1, 0, 0, 0));

        // v2.3: tactical mode is a chromeless compact readout, so it uses no shadow padding either.
        private double Pad { get { return Palette.Tactical ? 0.0 : ShadowPad; } }
        private double PanelWidth { get { return _topDocked ? _dockPanelWidth : (Palette.Tactical ? TacW : FullW); } }
        private double FallbackHeight { get { return _topDocked ? FallbackDockH : (Palette.Tactical ? FallbackTacH : FallbackPanelH); } }
        private double PanelHeight()
        {
            double h = ActualHeight - Pad * 2.0;
            return h > 12.0 ? h : FallbackHeight;
        }

        public MainWindow(AppSettings settings, SensorEngine engine, bool snapshotMode, string snapshotPath, bool openSettingsInstant)
        {
            _settings = settings;
            _engine = engine;
            _snapshotMode = snapshotMode;
            _snapshotPath = snapshotPath;
            _openSettingsInstant = openSettingsInstant;
            Loc.English = settings.English;
            Palette.Tactical = settings.TacticalMode;
            _topDocked = settings.TopDocked;
            _ignoreMouse = settings.IgnoreMouse && !snapshotMode;
            // v2.4: PULSE is always on top; click-through mode only controls mouse pass-through.
            settings.TopMost = true;
            if (_ignoreMouse) settings.AutoHide = false;
            _accent = settings.TacticalMode ? Palette.TacticalAccentColor : settings.Accent;
            _uiOpacity = Math.Max(0.0, Math.Min(1.0, settings.UiOpacity));
            _cardOpacity = Math.Max(0.0, Math.Min(1.0, settings.CardOpacity));
            _dockSide = settings.Dock == "left" ? "left" : "right";
            // v2.7: probe battery presence before the first layout so a top-docked bar on a laptop
            // already includes the battery slot at startup (no initial width/position jump).
            _hasBattery = ProbeBatteryPresent();

            Title = Loc.T("PULSE 系统监控", "PULSE System Monitor");
            WindowStyle = WindowStyle.None;
            // v2: a layered window lets the backdrop be translucent while every glyph and reading stays opaque.
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.Manual;
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;
            Topmost = !snapshotMode;
            Width = PanelWidth + Pad * 2.0;
            SourceInitialized += delegate { if (_ignoreMouse || Palette.Tactical) UpdatePointerMode(true); };

            InitializeResources();
            BuildUi();
            ApplyAccent(settings.Accent, false);
            ApplyOpacity(_uiOpacity, false);
            ApplyCardOpacity(_cardOpacity, false);
            SyncToggleVisuals();
            ApplyLanguage();
            ApplyMonitorVisibility(false);
            PositionInitial();

            Loaded += OnLoaded;
            Closed += OnClosed;
            if (!snapshotMode)
            {
                _handleWin = new EdgeHandleWindow();
                _handleWin.Hovered += delegate { if (_collapsed && !_animating) Expand(); };
            }

            _engine.Sampled += OnSample;
            _engine.Start();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(140);
            _timer.Tick += OnTimerTick;
            _timer.Start();

            // v2.3: periodically re-assert topmost so the panel stays above borderless fullscreen games.
            _topTimer = new DispatcherTimer();
            _topTimer.Interval = TimeSpan.FromMilliseconds(800);
            _topTimer.Tick += delegate { ReassertTopMost(); UpdateFullscreenAutoIgnore(); };
            _topTimer.Start();

            _saveTimer = new DispatcherTimer();
            _saveTimer.Interval = TimeSpan.FromMilliseconds(550);
            _saveTimer.Tick += delegate { _saveTimer.Stop(); SaveNow(); };
        }

        public bool IsTopMostOn { get { return true; } }
        public bool IsAutoHideOn { get { return _settings.AutoHide; } }
        public bool IsAutoStartOn { get { return _settings.AutoStart; } }
        public bool IsIgnoreMouseOn { get { return _ignoreMouse; } }

        // v2.2: in tactical mode the backdrop, module cards and drop shadow become fully invisible.
        private double EffectiveUiOpacity { get { return Palette.Tactical ? 0.0 : _uiOpacity; } }
        private double EffectiveCardOpacity { get { return Palette.Tactical ? 0.0 : _cardOpacity; } }

        private Color TacticalOr(Color normal)
        {
            return Palette.Tactical ? Palette.TacticalAccentColor : normal;
        }

        private void InitializeResources()
        {
            Color accent = _accent;
            Resources["AccentBrush"] = Palette.Freeze(accent);
            Resources["AccentBrightBrush"] = Palette.Freeze(Theme.Lighten(accent, 0.3));
            Resources["AccentSoftBrush"] = Palette.Freeze(accent, 0x28);
            Resources["AccentFaintBrush"] = Palette.Freeze(accent, 0x14);
            Resources["AccentBorderBrush"] = Palette.Freeze(accent, 0x8E);
            Resources["AccentGlowBrush"] = Palette.Freeze(accent, 0x40);
            Resources["CardBgBrush"] = BuildCardFillBrush(EffectiveCardOpacity);
            Resources["CardStrokeBrush"] = BuildCardStrokeBrush(EffectiveCardOpacity);

            Style tip = new Style(typeof(ToolTip));
            tip.Setters.Add(new Setter(Control.BackgroundProperty, Palette.Freeze(Palette.Mute(Color.FromRgb(0x1A, 0x1E, 0x20)))));
            tip.Setters.Add(new Setter(Control.ForegroundProperty, Palette.TextPrimary));
            tip.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.Freeze(Palette.Mute(Color.FromRgb(0x38, 0x40, 0x44)))));
            tip.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(1)));
            tip.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(8, 4, 8, 4)));
            tip.Setters.Add(new Setter(Control.FontSizeProperty, 11.0));
            tip.Setters.Add(new Setter(Control.FontFamilyProperty, Palette.TextFont));
            Resources[typeof(ToolTip)] = tip;
        }

        private void BuildUi()
        {
            _rootGrid = new Grid();
            _rootGrid.Background = Brushes.Transparent;
            _tacticalToggles.Clear();
            _hideToggles.Clear();
            _ignoreToggles.Clear();
            _closeButtons.Clear();

            _shadow = new ShadowLayer();
            _shadow.PanelInset = Pad > 0 ? ShadowPad : 1.0;
            _shadow.Strength = EffectiveUiOpacity;
            _shadow.CornerRadiusValue = 10.0;
            _shadow.SquareTop = _topDocked;
            _rootGrid.Children.Add(_shadow);

            _card = new Border();
            _card.Margin = new Thickness(Pad);
            _card.CornerRadius = new CornerRadius(10);
            _card.BorderThickness = new Thickness(1);
            _card.BorderBrush = Palette.Freeze(Color.FromRgb(0x30, 0x36, 0x39));
            _cardTransform = new TranslateTransform();
            _card.RenderTransform = _cardTransform;

            _cardGrid = new Grid();

            _glowOverlay = new Border();
            _glowOverlay.CornerRadius = new CornerRadius(9);
            _glowOverlay.IsHitTestVisible = false;
            _glowOverlay.Background = BuildGlowBrush(_accent, EffectiveUiOpacity);
            _cardGrid.Children.Add(_glowOverlay);

            // v2.3: build all three layouts once so switching between normal / tactical / top-docked is instant
            // and every set of value bindings stays live.
            _contentHost = new Border();
            _normalContent = BuildContent();
            _tacticalContent = BuildTacticalContent();
            _dockContent = BuildTopDockContent();
            _contentHost.Child = _normalContent;
            _cardGrid.Children.Add(_contentHost);

            _card.Child = _cardGrid;
            _rootGrid.Children.Add(_card);

            Content = _rootGrid;
            // v2.6: in the normal layout every non-button surface is a drag handle (gauges, text, cards, graph, backdrop).
            WireDrag(_rootGrid);
            ApplyLayoutMode();
        }

        private void ApplyLayoutMode()
        {
            if (_contentHost != null)
            {
                if (_topDocked)
                {
                    _contentHost.Child = _dockContent;
                    // v2.4: top-docked bar draws directly on the backdrop (no module cards), so keep its padding tight.
                    _contentHost.Padding = new Thickness(DockPadLeft, 5, DockPadRight, 6);
                }
                else if (Palette.Tactical)
                {
                    _contentHost.Child = _tacticalContent;
                    _contentHost.Padding = new Thickness(10, 5, 10, 8);
                }
                else
                {
                    _contentHost.Child = _normalContent;
                    _contentHost.Padding = new Thickness(14, 8, 14, 9);
                }
            }
            if (_rootGrid != null)
                _rootGrid.Background = Palette.Tactical ? ShieldBackground : Brushes.Transparent;
            // v2.4: the top-docked bar is flush with the screen top edge, so its top corners are square.
            if (_card != null)
            {
                _card.CornerRadius = _topDocked ? new CornerRadius(0, 0, 10, 10) : new CornerRadius(10);
                // v1.01: no top outline in top-docked mode (removes the 1 px light line on the screen top edge).
                _card.BorderThickness = _topDocked ? new Thickness(0, 0, 1, 1) : new Thickness(1);
            }
            if (_glowOverlay != null)
                _glowOverlay.CornerRadius = _topDocked ? new CornerRadius(0, 0, 9, 9) : new CornerRadius(9);
            if (_shadow != null)
            {
                _shadow.PanelInset = Pad > 0 ? ShadowPad : 1.0;
                _shadow.SquareTop = _topDocked;
                _shadow.InvalidateVisual();
            }
            Width = PanelWidth + Pad * 2.0;
        }

        private Brush BuildCardBackground(double opacity)
        {
            if (opacity <= 0.001) return Brushes.Transparent;
            byte a = (byte)Math.Round(255.0 * opacity);
            Color c1, c2, c3;
            if (Palette.Tactical)
            {
                c1 = Color.FromArgb(a, 0x22, 0x0A, 0x0A);
                c2 = Color.FromArgb(a, 0x15, 0x06, 0x06);
                c3 = Color.FromArgb(a, 0x0A, 0x02, 0x02);
            }
            else
            {
                c1 = Color.FromArgb(a, 0x1A, 0x1E, 0x20);
                c2 = Color.FromArgb(a, 0x11, 0x13, 0x15);
                c3 = Color.FromArgb(a, 0x09, 0x0A, 0x0B);
            }
            LinearGradientBrush cardBg = new LinearGradientBrush();
            cardBg.StartPoint = new Point(0, 0);
            cardBg.EndPoint = new Point(1, 1);
            cardBg.GradientStops.Add(new GradientStop(c1, 0.0));
            cardBg.GradientStops.Add(new GradientStop(c2, 0.48));
            cardBg.GradientStops.Add(new GradientStop(c3, 1.0));
            cardBg.Freeze();
            return cardBg;
        }

        private Brush BuildCardFillBrush(double opacity)
        {
            if (opacity <= 0.001) return Brushes.Transparent;
            byte a = (byte)Math.Round(255.0 * opacity);
            Color c = Palette.Tactical ? Color.FromArgb(a, 0x1E, 0x0A, 0x0A) : Color.FromArgb(a, 0x13, 0x16, 0x18);
            return Palette.Freeze(c);
        }

        private Brush BuildCardStrokeBrush(double opacity)
        {
            byte a = (byte)Math.Round(255.0 * opacity);
            Color c = Palette.Tactical ? Color.FromArgb(a, 0x58, 0x22, 0x1E) : Color.FromArgb(a, 0x27, 0x2C, 0x2F);
            return Palette.Freeze(c);
        }

        private Brush BuildGlowBrush(Color accent, double opacity)
        {
            double k = Math.Max(0.0, opacity);
            RadialGradientBrush glow = new RadialGradientBrush();
            glow.Center = new Point(0.06, 0.0);
            glow.GradientOrigin = new Point(0.06, 0.0);
            glow.RadiusX = 0.92;
            glow.RadiusY = 0.72;
            glow.GradientStops.Add(new GradientStop(Color.FromArgb((byte)Math.Round(0x30 * k), accent.R, accent.G, accent.B), 0.0));
            glow.GradientStops.Add(new GradientStop(Color.FromArgb((byte)Math.Round(0x10 * k), accent.R, accent.G, accent.B), 0.42));
            glow.GradientStops.Add(new GradientStop(Color.FromArgb(0x00, accent.R, accent.G, accent.B), 1.0));
            glow.Freeze();
            return glow;
        }

        private UIElement BuildContent()
        {
            StackPanel root = new StackPanel();
            root.Background = Brushes.Transparent;

            _header = BuildHeader();
            root.Children.Add(_header);

            _topRow = new StackPanel();
            _topRow.Orientation = Orientation.Horizontal;
            _topRow.HorizontalAlignment = HorizontalAlignment.Center;
            _topRow.Margin = new Thickness(0, 8, 0, 0);
            _cpuCard = BuildCpuCard();
            _gpuCard = BuildGpuCard();
            _topRow.Children.Add(_cpuCard);
            _topRow.Children.Add(_gpuCard);
            root.Children.Add(_topRow);

            _memoryCard = BuildMemoryCard();
            _memoryCard.Margin = new Thickness(0, 8, 0, 0);
            root.Children.Add(_memoryCard);

            _graphCard = BuildGraphCard();
            _graphCard.Margin = new Thickness(0, 8, 0, 0);
            root.Children.Add(_graphCard);

            Grid footer = BuildFooter();
            footer.Margin = new Thickness(0, 8, 0, 0);
            root.Children.Add(footer);

            return root;
        }

        private Grid BuildHeader()
        {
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
            mark.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(mark, 0);
            header.Children.Add(mark);

            TextBlock brand = UiHelp.Text("PULSE", 21, Palette.TextPrimary, FontWeights.Bold, Palette.BrandFont);
            brand.VerticalAlignment = VerticalAlignment.Center;
            brand.Margin = new Thickness(7, 0, 0, 1);
            Grid.SetColumn(brand, 1);
            header.Children.Add(brand);

            _batteryWrap = new StackPanel();
            _batteryWrap.Orientation = Orientation.Horizontal;
            _batteryWrap.VerticalAlignment = VerticalAlignment.Center;
            _batteryWrap.HorizontalAlignment = HorizontalAlignment.Right;
            _batteryWrap.Margin = new Thickness(0, 0, 5, 0);
            _batteryWrap.Visibility = Visibility.Collapsed;
            _batteryIcon = new BatteryIcon();
            _batteryIcon.VerticalAlignment = VerticalAlignment.Center;
            _batteryWrap.Children.Add(_batteryIcon);
            _batteryText = UiHelp.Text("--", 10, Palette.TextSecondary, FontWeights.SemiBold, Palette.Latin);
            _batteryText.Margin = new Thickness(4, 0, 0, 0);
            _batteryText.VerticalAlignment = VerticalAlignment.Center;
            _batteryWrap.Children.Add(_batteryText);
            Grid.SetColumn(_batteryWrap, 3);
            header.Children.Add(_batteryWrap);

            // v2: no minimize button; the close button collapses the panel into the tray.
            IconButton close = new IconButton(Icons.Close, 24, 11, "", delegate { MinimizeToTray(); }, true);
            _closeBtn = close;
            _closeButtons.Add(close);
            close.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(close, 4);
            header.Children.Add(close);

            WireDrag(header);
            return header;
        }

        private Border BuildCpuCard()
        {
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(94) });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel title = MakeCardTitle("CPU", "--");
            _cpuTitle = title;
            Grid.SetColumn(title, 0);
            head.Children.Add(title);
            _cpuPower = UiHelp.Text("--", 12.8, Palette.Silver, FontWeights.SemiBold, Palette.Latin);
            _cpuPower.HorizontalAlignment = HorizontalAlignment.Right;
            _cpuPower.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_cpuPower, 2);
            head.Children.Add(_cpuPower);
            Grid.SetRow(head, 0);
            inner.Children.Add(head);

            _cpuRing = new RingGauge();
            _cpuRing.Caption = "CPU";
            _cpuRing.HorizontalAlignment = HorizontalAlignment.Center;
            _cpuRing.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetRow(_cpuRing, 1);
            inner.Children.Add(_cpuRing);

            _cpuStats = new Grid();
            _cpuStats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _cpuStats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _cpuTempWrap = MakeStat(Icons.Thermometer, new Thickness(0, 1, 0, 0), "", out _cpuTempVal, out _cpuTempUnit);
            _cpuFanWrap = MakeStat(Icons.Wind, new Thickness(0, 0, 0, 0), "", out _cpuFanVal, out _cpuFanUnit);
            Grid.SetColumn(_cpuTempWrap, 0);
            Grid.SetColumn(_cpuFanWrap, 1);
            _cpuStats.Children.Add(_cpuTempWrap);
            _cpuStats.Children.Add(_cpuFanWrap);
            Grid.SetRow(_cpuStats, 2);
            inner.Children.Add(_cpuStats);

            Border card = UiHelp.Card(inner, new Thickness(10, 9, 10, 9));
            card.Width = 140;
            card.Height = 156;
            return card;
        }

        private Border BuildGpuCard()
        {
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(94) });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel title = MakeCardTitle("GPU", "--");
            _gpuTitle = title;
            Grid.SetColumn(title, 0);
            head.Children.Add(title);
            _gpuPower = UiHelp.Text("--", 12.8, Palette.Silver, FontWeights.SemiBold, Palette.Latin);
            _gpuPower.HorizontalAlignment = HorizontalAlignment.Right;
            _gpuPower.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_gpuPower, 2);
            head.Children.Add(_gpuPower);
            Grid.SetRow(head, 0);
            inner.Children.Add(head);

            _gpuRing = new RingGauge();
            _gpuRing.Caption = "GPU";
            _gpuRing.HorizontalAlignment = HorizontalAlignment.Center;
            _gpuRing.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetRow(_gpuRing, 1);
            inner.Children.Add(_gpuRing);

            _gpuStats = new Grid();
            _gpuStats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _gpuStats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _gpuTempWrap = MakeStat(Icons.Thermometer, new Thickness(0, 1, 0, 0), "", out _gpuTempVal, out _gpuTempUnit);
            _gpuFanWrap = MakeStat(Icons.Wind, new Thickness(0, 0, 0, 0), "", out _gpuFanVal, out _gpuFanUnit);
            Grid.SetColumn(_gpuTempWrap, 0);
            Grid.SetColumn(_gpuFanWrap, 1);
            _gpuStats.Children.Add(_gpuTempWrap);
            _gpuStats.Children.Add(_gpuFanWrap);
            Grid.SetRow(_gpuStats, 2);
            inner.Children.Add(_gpuStats);

            Border card = UiHelp.Card(inner, new Thickness(10, 9, 10, 9));
            card.Width = 140;
            card.Height = 156;
            card.Margin = new Thickness(10, 0, 0, 0);
            return card;
        }

        private StackPanel MakeCardTitle(string text, string tip)
        {
            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            sp.VerticalAlignment = VerticalAlignment.Center;
            ToolTipService.SetToolTip(sp, tip);
            Border dash = new Border();
            dash.Width = 7;
            dash.Height = 2.5;
            dash.CornerRadius = new CornerRadius(1.25);
            dash.SetResourceReference(BackgroundProperty, "AccentBrush");
            dash.VerticalAlignment = VerticalAlignment.Center;
            dash.Margin = new Thickness(0, 0, 5, 0);
            sp.Children.Add(dash);
            TextBlock label = UiHelp.Text(text, 10.2, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin);
            label.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(label);
            return sp;
        }

        private StackPanel MakeStat(Geometry iconData, Thickness iconMargin, string tip, out TextBlock value, out TextBlock unit)
        {
            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            sp.HorizontalAlignment = HorizontalAlignment.Center;
            sp.VerticalAlignment = VerticalAlignment.Center;
            ToolTipService.SetToolTip(sp, tip);

            Path icon = new Path();
            icon.Data = iconData;
            icon.Width = 12; icon.Height = 12;
            icon.Stretch = Stretch.Uniform;
            icon.Stroke = Palette.IconIdle;
            icon.StrokeThickness = 1.15;
            icon.StrokeStartLineCap = PenLineCap.Round;
            icon.StrokeEndLineCap = PenLineCap.Round;
            icon.StrokeLineJoin = PenLineJoin.Round;
            icon.Fill = Brushes.Transparent;
            icon.VerticalAlignment = VerticalAlignment.Center;
            icon.Margin = new Thickness(0, 0, 3.5, 0);
            icon.IsHitTestVisible = false;
            sp.Children.Add(icon);

            value = UiHelp.Text("--", 13.8, Palette.Muted, FontWeights.SemiBold, Palette.Latin);
            value.VerticalAlignment = VerticalAlignment.Center;
            value.MinWidth = 16;
            value.TextAlignment = TextAlignment.Center;
            sp.Children.Add(value);

            unit = UiHelp.Text("", 8.1, Palette.Muted, FontWeights.SemiBold, Palette.Latin);
            unit.VerticalAlignment = VerticalAlignment.Bottom;
            unit.Margin = new Thickness(1.8, 0, 0, 2.0);
            sp.Children.Add(unit);

            return sp;
        }

        private Border BuildMemoryCard()
        {
            _memoryGrid = new Grid();
            _memoryGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            _ramCol = BuildMemoryColumn("内存", "RAM", out _ramZh, out _ramPct, out _ramBar, out _ramDetail);
            _vramCol = BuildMemoryColumn("显存", "VRAM", out _vramZh, out _vramPct, out _vramBar, out _vramDetail);

            _memDivider = new Border();
            _memDivider.Width = 1;
            _memDivider.Background = Palette.FreezeMuted(Color.FromRgb(0x25, 0x2B, 0x2E));
            _memDivider.Margin = new Thickness(0, 5, 0, 5);

            Border card = UiHelp.Card(_memoryGrid, new Thickness(10, 7, 10, 7));
            card.Height = 62;
            return card;
        }

        private StackPanel BuildMemoryColumn(string zh, string en, out TextBlock zhText, out TextBlock pct, out SegmentedBar bar, out TextBlock detail)
        {
            StackPanel col = new StackPanel();
            col.VerticalAlignment = VerticalAlignment.Center;

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel label = new StackPanel();
            label.Orientation = Orientation.Horizontal;
            label.VerticalAlignment = VerticalAlignment.Center;
            // v2.3: memory / graph module titles use the exact same colour & weight as CPU / GPU titles.
            zhText = UiHelp.Text(zh, 10.2, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin);
            zhText.VerticalAlignment = VerticalAlignment.Center;
            label.Children.Add(zhText);
            // v2.2: one label per memory module (no duplicated "内存 RAM" / "显存 VRAM" suffix).
            Grid.SetColumn(label, 0);
            head.Children.Add(label);

            pct = UiHelp.Text("--", 11.2, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin);
            pct.HorizontalAlignment = HorizontalAlignment.Right;
            pct.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(pct, 1);
            head.Children.Add(pct);

            col.Children.Add(head);

            bar = new SegmentedBar();
            bar.Margin = new Thickness(0, 5, 0, 4);
            col.Children.Add(bar);

            detail = UiHelp.Text("-- / -- GB", 8.8, Palette.Muted, FontWeights.Normal, Palette.Latin);
            detail.VerticalAlignment = VerticalAlignment.Center;
            col.Children.Add(detail);

            return col;
        }

        private Border BuildGraphCard()
        {
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(15) });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel left = new StackPanel();
            left.Orientation = Orientation.Horizontal;
            left.VerticalAlignment = VerticalAlignment.Center;
            _graphTitle = UiHelp.Text("实时负载", 10.2, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin);
            _graphTitle.VerticalAlignment = VerticalAlignment.Center;
            left.Children.Add(_graphTitle);
            TextBlock windowText = UiHelp.Text("60S", 7.8, Palette.Muted, FontWeights.SemiBold, Palette.Latin);
            windowText.VerticalAlignment = VerticalAlignment.Center;
            windowText.Margin = new Thickness(6, 0, 0, 1);
            left.Children.Add(windowText);
            Grid.SetColumn(left, 0);
            head.Children.Add(left);

            StackPanel legend = new StackPanel();
            legend.Orientation = Orientation.Horizontal;
            legend.VerticalAlignment = VerticalAlignment.Center;
            _legendCpuDot = MakeLegendDot("AccentBrush");
            _legendCpuLabel = MakeLegendLabel("CPU");
            _legendGpuDot = MakeLegendDot(null);
            _legendGpuLabel = MakeLegendLabel("GPU");
            legend.Children.Add(_legendCpuDot);
            legend.Children.Add(_legendCpuLabel);
            legend.Children.Add(_legendGpuDot);
            legend.Children.Add(_legendGpuLabel);
            Grid.SetColumn(legend, 1);
            head.Children.Add(legend);

            Grid.SetRow(head, 0);
            inner.Children.Add(head);

            _history = new HistoryGraph();
            _history.Margin = new Thickness(0, 2, 0, 0);
            Grid.SetRow(_history, 1);
            inner.Children.Add(_history);

            Border card = UiHelp.Card(inner, new Thickness(10, 6, 10, 7));
            card.Height = 62;
            return card;
        }

        private Ellipse MakeLegendDot(string resourceKey)
        {
            Ellipse e = new Ellipse();
            e.Width = 5; e.Height = 5;
            e.VerticalAlignment = VerticalAlignment.Center;
            if (resourceKey != null) e.SetResourceReference(Shape.FillProperty, resourceKey);
            else e.Fill = Palette.Silver;
            return e;
        }

        private TextBlock MakeLegendLabel(string text)
        {
            TextBlock t = UiHelp.Text(text, 7.8, Palette.Muted, FontWeights.SemiBold, Palette.Latin);
            t.VerticalAlignment = VerticalAlignment.Center;
            t.Margin = new Thickness(3.5, 0, 8, 0);
            return t;
        }

        private Grid BuildFooter()
        {
            Grid footer = new Grid();
            footer.Height = 28;
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // v2.4: always on top, so this slot now toggles tactical mode.
            _tacticalBtn = new FooterTextToggle(Loc.T("战术模式", "Tactical"), "", delegate(bool on) { SetTacticalMode(on, true); });
            _tacticalBtn.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_tacticalBtn, 0);
            footer.Children.Add(_tacticalBtn);
            _tacticalToggles.Add(_tacticalBtn);

            _hideBtn = new FooterTextToggle("AUTO H", "", delegate(bool on) { SetAutoHide(on, true); });
            _hideBtn.VerticalAlignment = VerticalAlignment.Center;
            _hideBtn.Margin = new Thickness(3, 0, 0, 0);
            Grid.SetColumn(_hideBtn, 1);
            footer.Children.Add(_hideBtn);
            _hideToggles.Add(_hideBtn);

            // v2.5: click-through toggle on the panel itself; once active, return via the tray menu or settings.
            _ignoreBtn = new FooterTextToggle(Loc.T("穿透模式", "Click-through"), "", delegate(bool on) { SetIgnoreMouse(on, true); });
            _ignoreBtn.VerticalAlignment = VerticalAlignment.Center;
            _ignoreBtn.Margin = new Thickness(3, 0, 0, 0);
            Grid.SetColumn(_ignoreBtn, 2);
            footer.Children.Add(_ignoreBtn);
            _ignoreToggles.Add(_ignoreBtn);

            _fpsWrap = new StackPanel();
            _fpsWrap.Orientation = Orientation.Horizontal;
            _fpsWrap.VerticalAlignment = VerticalAlignment.Center;
            _fpsWrap.HorizontalAlignment = HorizontalAlignment.Right;
            _fpsWrap.Margin = new Thickness(0, 0, 2, 0);
            // v2.5: FPS caption uses the same primary text colour as the section titles.
            _fpsLabel = UiHelp.Text("FPS", 8.2, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin);
            _fpsLabel.VerticalAlignment = VerticalAlignment.Center;
            _fpsLabel.Margin = new Thickness(0, 1, 5, 0);
            _fpsWrap.Children.Add(_fpsLabel);
            _fpsVal = UiHelp.Text("--", 14.5, Palette.Muted, FontWeights.SemiBold, Palette.Latin);
            _fpsVal.VerticalAlignment = VerticalAlignment.Center;
            _fpsVal.MinWidth = 24;
            _fpsVal.TextAlignment = TextAlignment.Right;
            _fpsWrap.Children.Add(_fpsVal);
            Grid.SetColumn(_fpsWrap, 4);
            footer.Children.Add(_fpsWrap);

            return footer;
        }

        // ------------------------------------------------------------------ compact tactical & top-docked layouts

        private UIElement BuildTacticalContent()
        {
            StackPanel root = new StackPanel();
            root.Background = Brushes.Transparent;
            root.Cursor = Cursors.SizeAll;
            _tacRoot = root;

            Grid header = new Grid();
            header.Height = 20;
            header.Background = Brushes.Transparent;
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock brand = UiHelp.Text("PULSE", 14.5, Palette.TextPrimary, FontWeights.Bold, Palette.BrandFont);
            brand.VerticalAlignment = VerticalAlignment.Center;
            brand.Margin = new Thickness(0, 0, 0, 1);
            Grid.SetColumn(brand, 0);
            header.Children.Add(brand);

            // v1.01: in the compact tactical layout the three toggles use short labels (战/Tac, AH, 穿/Th)
            // so the click-through toggle fits beside the other controls without crowding.
            _tacTacticalBtn = new FooterTextToggle(Loc.T("战", "Tac"), "", delegate(bool on) { SetTacticalMode(on, true); });
            _tacTacticalBtn.Height = 20;
            _tacTacticalBtn.Padding = new Thickness(3, 0, 3, 0);
            _tacTacticalBtn.VerticalAlignment = VerticalAlignment.Center;
            _tacticalToggles.Add(_tacTacticalBtn);
            Grid.SetColumn(_tacTacticalBtn, 2);
            header.Children.Add(_tacTacticalBtn);

            _tacHideBtn = new FooterTextToggle("AH", "", delegate(bool on) { SetAutoHide(on, true); });
            _tacHideBtn.Height = 20;
            _tacHideBtn.Padding = new Thickness(3, 0, 3, 0);
            _tacHideBtn.Margin = new Thickness(2, 0, 0, 0);
            _tacHideBtn.VerticalAlignment = VerticalAlignment.Center;
            _hideToggles.Add(_tacHideBtn);
            Grid.SetColumn(_tacHideBtn, 3);
            header.Children.Add(_tacHideBtn);

            _tacIgnoreBtn = new FooterTextToggle(Loc.T("穿", "Th"), "", delegate(bool on) { SetIgnoreMouse(on, true); });
            _tacIgnoreBtn.Height = 20;
            _tacIgnoreBtn.Padding = new Thickness(3, 0, 3, 0);
            _tacIgnoreBtn.Margin = new Thickness(2, 0, 0, 0);
            _tacIgnoreBtn.VerticalAlignment = VerticalAlignment.Center;
            _ignoreToggles.Add(_tacIgnoreBtn);
            Grid.SetColumn(_tacIgnoreBtn, 4);
            header.Children.Add(_tacIgnoreBtn);

            IconButton close = new IconButton(Icons.Close, 20, 9, "", delegate { MinimizeToTray(); }, true);
            _tacCloseBtn = close;
            _closeButtons.Add(close);
            close.VerticalAlignment = VerticalAlignment.Center;
            close.Margin = new Thickness(2, 0, 0, 0);
            Grid.SetColumn(close, 5);
            header.Children.Add(close);
            _tacHeader = header;
            root.Children.Add(header);

            StackPanel rows = new StackPanel();
            rows.Margin = new Thickness(0, 4, 0, 0);
            _tacCpuRow = MakeTacRow("CPU", 14.4, out _tacCpuLabel, out _tacCpuVal);
            _tacGpuRow = MakeTacRow("GPU", 14.4, out _tacGpuLabel, out _tacGpuVal);
            _tacRamRow = MakeTacRow("内存", 12.2, out _tacMemLabel, out _tacRamVal);
            _tacVramRow = MakeTacRow("显存", 12.2, out _tacVramLabel, out _tacVramVal);
            _tacTempRow = MakeTacRow("温度", 12.2, out _tacTempLabel, out _tacTempVal);
            _tacFanRow = MakeTacRow("风扇", 12.2, out _tacFanLabel, out _tacFanVal);
            _tacFpsRow = MakeTacRow("帧率", 12.2, out _tacFpsLabel, out _tacFpsVal);
            _tacBatteryRow = MakeTacRow("电池", 12.2, out _tacBatteryLabel, out _tacBatteryVal);
            rows.Children.Add(_tacCpuRow);
            rows.Children.Add(_tacGpuRow);
            rows.Children.Add(_tacRamRow);
            rows.Children.Add(_tacVramRow);
            rows.Children.Add(_tacTempRow);
            rows.Children.Add(_tacFanRow);
            rows.Children.Add(_tacFpsRow);
            rows.Children.Add(_tacBatteryRow);
            root.Children.Add(rows);

            WireDrag(root);
            return root;
        }

        private Grid MakeTacRow(string label, double valueSize, out TextBlock labelBlock, out TextBlock valueBlock)
        {
            Grid row = new Grid();
            row.Height = valueSize > 13.0 ? 21.5 : 19.5;
            row.Background = Brushes.Transparent;
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(38) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            labelBlock = UiHelp.Text(label, 8.8, Palette.TextSecondary, FontWeights.Medium, Palette.TextFont);
            labelBlock.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(labelBlock, 0);
            row.Children.Add(labelBlock);

            valueBlock = UiHelp.Text("--", valueSize, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin);
            valueBlock.HorizontalAlignment = HorizontalAlignment.Right;
            valueBlock.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(valueBlock, 1);
            row.Children.Add(valueBlock);
            return row;
        }

        private UIElement BuildTopDockContent()
        {
            // v1.00: top-docked strip — every metric is a fixed-width block laid out on a shared two-row grid
            // (caption row + value row), so labels line up, primary numbers share one size and slot widths
            // never change with digit count. Disabled metrics collapse and release their slot.
            Grid grid = new Grid();
            grid.Background = Brushes.Transparent;
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel left = new StackPanel();
            left.Orientation = Orientation.Horizontal;
            left.VerticalAlignment = VerticalAlignment.Center;

            _dockCpuBlock = MakeDockBigBlock("CPU", out _dockCpuPct, out _dockCpuCap, out _dockCpuPower);
            _dockGpuBlock = MakeDockBigBlock("GPU", out _dockGpuPct, out _dockGpuCap, out _dockGpuPower);
            _dockRamBlock = MakeDockMemBlock("内存", out _dockRamCap, out _dockRamPct, out _dockRamBar);
            _dockVramBlock = MakeDockMemBlock("显存", out _dockVramCap, out _dockVramPct, out _dockVramBar);
            _dockTempBlock = MakeDockMetricBlock("温度", out _dockTempCap, out _dockTempVal, DockBlockTemp);
            _dockFpsBlock = MakeDockFpsBlock(out _dockFpsCap, out _dockFpsVal);
            _dockBatteryBlock = MakeDockMetricBlock("电池", out _dockBatteryCap, out _dockBatteryVal, DockBlockBattery);
            left.Children.Add(_dockCpuBlock);
            left.Children.Add(_dockGpuBlock);
            left.Children.Add(_dockRamBlock);
            left.Children.Add(_dockVramBlock);
            left.Children.Add(_dockTempBlock);
            left.Children.Add(_dockFpsBlock);
            left.Children.Add(_dockBatteryBlock);
            Grid.SetColumn(left, 0);
            grid.Children.Add(left);

            StackPanel right = new StackPanel();
            right.Orientation = Orientation.Horizontal;
            right.VerticalAlignment = VerticalAlignment.Center;
            right.Margin = new Thickness(DockGapActions, 0, 0, 0);
            _dockRightStack = right;

            _dockTacticalBtn = new FooterTextToggle(Loc.T("战术模式", "Tactical"), "", delegate(bool on) { SetTacticalMode(on, true); });
            _dockTacticalBtn.Height = 22;
            _dockTacticalBtn.Padding = new Thickness(2, 0, 2, 0);
            _dockTacticalBtn.VerticalAlignment = VerticalAlignment.Center;
            _tacticalToggles.Add(_dockTacticalBtn);
            right.Children.Add(_dockTacticalBtn);

            _dockHideBtn = new FooterTextToggle("AUTO H", "", delegate(bool on) { SetAutoHide(on, true); });
            _dockHideBtn.Height = 22;
            _dockHideBtn.Padding = new Thickness(2, 0, 2, 0);
            _dockHideBtn.Margin = new Thickness(6, 0, 0, 0);
            _dockHideBtn.VerticalAlignment = VerticalAlignment.Center;
            _hideToggles.Add(_dockHideBtn);
            right.Children.Add(_dockHideBtn);

            _dockIgnoreBtn = new FooterTextToggle(Loc.T("穿透模式", "Click-through"), "", delegate(bool on) { SetIgnoreMouse(on, true); });
            _dockIgnoreBtn.Height = 22;
            _dockIgnoreBtn.Padding = new Thickness(2, 0, 2, 0);
            _dockIgnoreBtn.Margin = new Thickness(6, 0, 0, 0);
            _dockIgnoreBtn.VerticalAlignment = VerticalAlignment.Center;
            _ignoreToggles.Add(_dockIgnoreBtn);
            right.Children.Add(_dockIgnoreBtn);

            IconButton close = new IconButton(Icons.Close, 22, 10, "", delegate { MinimizeToTray(); }, true);
            _dockCloseBtn = close;
            _closeButtons.Add(close);
            close.VerticalAlignment = VerticalAlignment.Center;
            close.Margin = new Thickness(6, 0, 0, 0);
            right.Children.Add(close);

            Grid.SetColumn(right, 1);
            grid.Children.Add(right);

            // Transparent drag surface only; the visible backdrop is the outer _card (no module card here).
            Border bar = new Border();
            bar.Background = Brushes.Transparent;
            bar.Padding = new Thickness(0);
            bar.MinHeight = DockContentH;
            bar.Child = grid;
            bar.Cursor = Cursors.SizeAll;
            bar.SnapsToDevicePixels = true;
            _dockBar = bar;
            WireDrag(bar);
            return bar;
        }

        private static Grid CreateDockGrid(double width)
        {
            Grid g = new Grid();
            g.Width = width;
            g.Height = DockContentH;
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(DockCaptionH) });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(DockValueH) });
            return g;
        }

        private StackPanel MakeDockBigBlock(string caption, out TextBlock pctBlock, out TextBlock captionBlock, out TextBlock powerBlock)
        {
            StackPanel sp = new StackPanel();
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Width = DockBlockBig;

            Grid g = CreateDockGrid(DockBlockBig);
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(47) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(DockBlockBig - 47) });

            // Primary readout: one fixed right-aligned slot for 1–3 digits, sharing the same 24 px bold
            // style and baseline as FPS so the big figures align across the whole bar.
            pctBlock = UiHelp.Text("--", 24.0, Palette.TextPrimary, FontWeights.Bold, Palette.Latin);
            pctBlock.Width = 47;
            pctBlock.TextAlignment = TextAlignment.Right;
            pctBlock.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(pctBlock, 0);
            Grid.SetRow(pctBlock, 1);
            g.Children.Add(pctBlock);

            captionBlock = UiHelp.Text(caption, 8.6, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin);
            captionBlock.Margin = new Thickness(4, 0, 0, 0);
            captionBlock.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(captionBlock, 1);
            Grid.SetRow(captionBlock, 0);
            g.Children.Add(captionBlock);

            powerBlock = UiHelp.Text("--", DockSmallValueSize, Palette.TextSecondary, FontWeights.SemiBold, Palette.Latin);
            powerBlock.Margin = new Thickness(4, 0, 0, 0);
            powerBlock.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(powerBlock, 1);
            Grid.SetRow(powerBlock, 1);
            g.Children.Add(powerBlock);

            sp.Children.Add(g);
            return sp;
        }

        private StackPanel MakeDockMemBlock(string caption, out TextBlock captionBlock, out TextBlock pctBlock, out SegmentedBar bar)
        {
            StackPanel sp = new StackPanel();
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Width = DockBlockMem;

            Grid g = CreateDockGrid(DockBlockMem);
            StackPanel head = new StackPanel();
            head.Orientation = Orientation.Horizontal;
            head.HorizontalAlignment = HorizontalAlignment.Center;
            head.VerticalAlignment = VerticalAlignment.Center;
            captionBlock = UiHelp.Text(caption, 8.6, Palette.TextPrimary, FontWeights.SemiBold, Palette.TextFont);
            captionBlock.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(captionBlock);
            pctBlock = UiHelp.Text("--", 10.5, Palette.TextSecondary, FontWeights.SemiBold, Palette.Latin);
            pctBlock.Margin = new Thickness(4, 0, 0, 0);
            pctBlock.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(pctBlock);
            Grid.SetRow(head, 0);
            g.Children.Add(head);

            bar = new SegmentedBar();
            bar.Width = DockBlockMem;
            bar.Height = 9.5;
            bar.SegmentCount = 8;
            bar.Gap = 2.0;
            bar.CellHeight = 7.6;
            bar.CellRadius = 1.3;
            bar.HorizontalAlignment = HorizontalAlignment.Center;
            bar.VerticalAlignment = VerticalAlignment.Center;
            bar.Value = 0;
            bar.IsHitTestVisible = false;
            Grid.SetRow(bar, 1);
            g.Children.Add(bar);

            sp.Children.Add(g);
            return sp;
        }

        private StackPanel MakeDockMetricBlock(string caption, out TextBlock captionBlock, out TextBlock valueBlock, double blockWidth)
        {
            StackPanel sp = new StackPanel();
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Width = blockWidth;

            Grid g = CreateDockGrid(blockWidth);
            captionBlock = UiHelp.Text(caption, 8.6, Palette.TextPrimary, FontWeights.SemiBold, Palette.TextFont);
            captionBlock.HorizontalAlignment = HorizontalAlignment.Stretch;
            captionBlock.TextAlignment = TextAlignment.Center;
            captionBlock.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetRow(captionBlock, 0);
            g.Children.Add(captionBlock);

            valueBlock = UiHelp.Text("--", DockSmallValueSize, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin);
            valueBlock.HorizontalAlignment = HorizontalAlignment.Stretch;
            valueBlock.TextAlignment = TextAlignment.Center;
            valueBlock.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetRow(valueBlock, 1);
            g.Children.Add(valueBlock);

            sp.Children.Add(g);
            return sp;
        }

        private StackPanel MakeDockFpsBlock(out TextBlock captionBlock, out TextBlock valueBlock)
        {
            StackPanel sp = new StackPanel();
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Width = DockBlockFps;

            Grid g = CreateDockGrid(DockBlockFps);
            captionBlock = UiHelp.Text("FPS", 8.6, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin);
            captionBlock.HorizontalAlignment = HorizontalAlignment.Stretch;
            captionBlock.TextAlignment = TextAlignment.Center;
            captionBlock.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetRow(captionBlock, 0);
            g.Children.Add(captionBlock);

            // Same 24 px bold style as CPU / GPU, inside a wide centred slot so 3 digits never clip.
            valueBlock = UiHelp.Text("--", 24.0, Palette.TextPrimary, FontWeights.Bold, Palette.Latin);
            valueBlock.HorizontalAlignment = HorizontalAlignment.Stretch;
            valueBlock.TextAlignment = TextAlignment.Center;
            valueBlock.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetRow(valueBlock, 1);
            g.Children.Add(valueBlock);

            sp.Children.Add(g);
            return sp;
        }

        private void WireDrag(UIElement element)
        {
            element.MouseLeftButtonDown += Header_MouseLeftButtonDown;
            element.MouseMove += Header_MouseMove;
            element.MouseLeftButtonUp += Header_MouseLeftButtonUp;
            element.LostMouseCapture += delegate { if (_dragging) EndDrag(); };
        }

        private void SyncToggleVisuals()
        {
            foreach (FooterTextToggle t in _tacticalToggles)
                if (t != null) t.SetOnSilently(_settings.TacticalMode);
            foreach (FooterTextToggle t in _hideToggles)
                if (t != null) t.SetOnSilently(_settings.AutoHide);
            foreach (FooterTextToggle t in _ignoreToggles)
                if (t != null) t.SetOnSilently(_ignoreMouse);
            UpdateToggleTooltips();
        }

        private void SetTacticalMode(bool on, bool sync)
        {
            if (_snapshotMode || _closing) return;
            if (_settings.TacticalMode == on)
            {
                SyncToggleVisuals();
                return;
            }
            _settings.TacticalMode = on;
            ApplyTacticalFromDialog();
            SaveSoon();
        }

        // ------------------------------------------------------------------ opacity & theming

        private void ApplyOpacity(double opacity, bool save)
        {
            // v2.2: backdrop opacity (plate, glow, border and drop shadow) — may go all the way down to 0.
            // In tactical mode the stored values are kept, but the effective backdrop is always fully hidden.
            _uiOpacity = Math.Max(0.0, Math.Min(1.0, opacity));
            double eff = EffectiveUiOpacity;
            byte a = (byte)Math.Round(255.0 * eff);
            if (_card != null)
            {
                _card.Background = BuildCardBackground(eff);
                Color borderCol = Palette.Tactical ? Color.FromRgb(0x5C, 0x00, 0x00) : Color.FromRgb(0x30, 0x36, 0x39);
                _card.BorderBrush = Palette.Freeze(Color.FromArgb(a, borderCol.R, borderCol.G, borderCol.B));
            }
            if (_glowOverlay != null) _glowOverlay.Background = BuildGlowBrush(_accent, eff);
            if (_shadow != null) _shadow.Strength = eff;
            // Top-docked energy cells sit directly on the backdrop, so their empty wells follow the backdrop opacity
            // (tactical mode has no backdrop at all, so the dim red wells stay fully visible).
            double dockWell = Palette.Tactical ? 1.0 : eff;
            if (_dockRamBar != null) _dockRamBar.BaseOpacity = dockWell;
            if (_dockVramBar != null) _dockVramBar.BaseOpacity = dockWell;
            UpdatePointerMode(false);
            if (save) SaveSoon();
        }

        private void ApplyCardOpacity(double opacity, bool save)
        {
            // v2.3: module-card opacity, independent of the backdrop. In tactical mode the cards are invisible.
            // The dial base (ticks / track arc / memory slot wells) follows this opacity as well while keeping fixed brightness.
            _cardOpacity = Math.Max(0.0, Math.Min(1.0, opacity));
            double eff = EffectiveCardOpacity;
            Resources["CardBgBrush"] = BuildCardFillBrush(eff);
            Resources["CardStrokeBrush"] = BuildCardStrokeBrush(eff);
            if (_cpuRing != null) _cpuRing.BaseOpacity = eff;
            if (_gpuRing != null) _gpuRing.BaseOpacity = eff;
            if (_ramBar != null) _ramBar.BaseOpacity = eff;
            if (_vramBar != null) _vramBar.BaseOpacity = eff;
            if (_history != null) _history.BaseOpacity = eff;
            if (save) SaveSoon();
        }

        private void ApplyAccent(Color color, bool fromUser)
        {
            _accent = Palette.Tactical ? Palette.TacticalAccentColor : color;
            Resources["AccentBrush"] = Palette.Freeze(_accent);
            Resources["AccentBrightBrush"] = Palette.Freeze(Theme.Lighten(_accent, 0.3));
            Resources["AccentSoftBrush"] = Palette.Freeze(_accent, 0x28);
            Resources["AccentFaintBrush"] = Palette.Freeze(_accent, 0x14);
            Resources["AccentBorderBrush"] = Palette.Freeze(_accent, 0x8E);
            Resources["AccentGlowBrush"] = Palette.Freeze(_accent, 0x40);
            if (_glowOverlay != null) _glowOverlay.Background = BuildGlowBrush(_accent, EffectiveUiOpacity);
            if (_tray != null) _tray.SetAccent(ToDrawingColor(_accent));
            if (fromUser) SaveSoon();
        }

        private void ApplyLanguage()
        {
            bool en = Loc.English;
            Title = Loc.T("PULSE 系统监控", "PULSE System Monitor");
            if (_closeBtn != null) ToolTipService.SetToolTip(_closeBtn, Loc.T("最小化到托盘（退出请在托盘菜单）", "Minimize to tray (use the tray menu to exit)"));
            if (_cpuTitle != null)
            {
                ToolTipService.SetToolTip(_cpuTitle, Loc.T("处理器负载", "Processor load"));
                if (_cpuTitle.Children.Count > 1) ((TextBlock)_cpuTitle.Children[1]).Text = "CPU";
            }
            if (_gpuTitle != null)
            {
                ToolTipService.SetToolTip(_gpuTitle, Loc.T("显卡负载", "Graphics load"));
                if (_gpuTitle.Children.Count > 1) ((TextBlock)_gpuTitle.Children[1]).Text = "GPU";
            }
            if (_cpuPower != null) ToolTipService.SetToolTip(_cpuPower, Loc.T("CPU 封装实时功耗 · Intel RAPL Energy Meter", "CPU package power · Intel RAPL Energy Meter"));
            if (_gpuPower != null) ToolTipService.SetToolTip(_gpuPower, Loc.T("显卡实时功耗 · NVIDIA NVML", "GPU power draw · NVIDIA NVML"));
            if (_cpuRing != null) ToolTipService.SetToolTip(_cpuRing, Loc.T("CPU 使用率 · 每秒刷新", "CPU usage · refreshed every second"));
            if (_gpuRing != null) ToolTipService.SetToolTip(_gpuRing, Loc.T("独立显卡使用率 · NVIDIA NVML", "GPU usage · NVIDIA NVML"));
            if (_cpuTempWrap != null) ToolTipService.SetToolTip(_cpuTempWrap, Loc.T("CPU 温度 · Razer EC / 主板传感器（台式机 CPU 温度通常需要管理员权限的硬件传感器）", "CPU temperature · Razer EC / board sensors (desktops usually need an admin sensor helper)"));
            if (_cpuFanWrap != null) ToolTipService.SetToolTip(_cpuFanWrap, Loc.T("CPU 风扇 · Razer EC 实际转速（部分台式机不向普通权限程序开放）", "CPU fan · Razer EC tachometer (some desktops do not expose it to standard apps)"));
            if (_gpuTempWrap != null) ToolTipService.SetToolTip(_gpuTempWrap, Loc.T("GPU 温度 · NVIDIA NVML", "GPU temperature · NVIDIA NVML"));
            if (_gpuFanWrap != null) ToolTipService.SetToolTip(_gpuFanWrap, Loc.T("GPU 风扇占空比 · NVIDIA NVML（百分比）", "GPU fan duty · NVIDIA NVML (percent)"));
            if (_ramCol != null) ToolTipService.SetToolTip(_ramCol, Loc.T("系统内存占用 · 每秒刷新", "System memory usage · refreshed every second"));
            if (_vramCol != null) ToolTipService.SetToolTip(_vramCol, Loc.T("独立显卡显存占用 · NVIDIA NVML", "GPU memory usage · NVIDIA NVML"));
            if (_ramZh != null) _ramZh.Text = Loc.T("内存", "Memory");
            if (_vramZh != null) _vramZh.Text = Loc.T("显存", "VRAM");
            if (_graphTitle != null) _graphTitle.Text = Loc.T("实时负载", "Live load");
            if (_history != null) ToolTipService.SetToolTip(_history, Loc.T("最近 60 秒 CPU / GPU 使用率趋势", "CPU / GPU usage over the last 60 seconds"));
            if (_fpsWrap != null) ToolTipService.SetToolTip(_fpsWrap, Loc.T("FPS · DXGI Desktop Duplication 桌面合成帧率（窗口化游戏、视频与桌面动画）", "FPS · DXGI Desktop Duplication compositor frame rate (windowed games, video, desktop animations)"));
            if (_fpsLabel != null) _fpsLabel.Text = "FPS";

            // v2.3: labels for the compact tactical readout and the top-docked bar.
            if (_tacMemLabel != null) _tacMemLabel.Text = Loc.T("内存", "RAM");
            if (_tacVramLabel != null) _tacVramLabel.Text = Loc.T("显存", "VRAM");
            if (_tacTempLabel != null) _tacTempLabel.Text = Loc.T("温度", "TEMP");
            if (_tacFanLabel != null) _tacFanLabel.Text = Loc.T("风扇", "FAN");
            if (_tacFpsLabel != null) _tacFpsLabel.Text = Loc.T("帧率", "FPS");
            if (_tacBatteryLabel != null) _tacBatteryLabel.Text = Loc.T("电池", "BATT");
            if (_dockRamCap != null) _dockRamCap.Text = Loc.T("内存", "RAM");
            if (_dockVramCap != null) _dockVramCap.Text = Loc.T("显存", "VRAM");
            if (_dockTempCap != null) _dockTempCap.Text = Loc.T("温度", "TEMP");
            // v2.4: top-docked FPS title is always "FPS" in both languages.
            if (_dockFpsCap != null) _dockFpsCap.Text = "FPS";
            if (_dockBatteryCap != null) _dockBatteryCap.Text = Loc.T("电池", "BATT");

            string tacticalLabel = Loc.T("战术模式", "Tactical");
            string ignoreLabel = Loc.T("穿透模式", "Click-through");
            if (_tacticalBtn != null) _tacticalBtn.SetLabel(tacticalLabel);
            if (_dockTacticalBtn != null) _dockTacticalBtn.SetLabel(tacticalLabel);
            if (_ignoreBtn != null) _ignoreBtn.SetLabel(ignoreLabel);
            if (_dockIgnoreBtn != null) _dockIgnoreBtn.SetLabel(ignoreLabel);
            // v1.01: compact tactical header uses short labels so the click-through toggle fits in 188 DIP.
            if (_tacTacticalBtn != null) _tacTacticalBtn.SetLabel(Loc.T("战", "Tac"));
            if (_tacIgnoreBtn != null) _tacIgnoreBtn.SetLabel(Loc.T("穿", "Th"));

            UpdateToggleTooltips();

            string closeTip = Loc.T("最小化到托盘（退出请在托盘菜单）", "Minimize to tray (use the tray menu to exit)");
            foreach (IconButton b in _closeButtons) if (b != null) ToolTipService.SetToolTip(b, closeTip);

            if (_tray != null) _tray.ApplyLanguage();
        }

        // v1.01: active toggles explain how to turn them off ("返回正常模式" / "停用自动隐藏").
        private void UpdateToggleTooltips()
        {
            string tacTip = _settings.TacticalMode
                ? Loc.T("返回正常模式", "Return to normal mode")
                : Loc.T("战术模式：切换为纯红数字简约界面，隐藏所有图示", "Tactical: switch to a compact pure-red numeric readout with no diagrams");
            string hideTip = _settings.AutoHide
                ? Loc.T("停用自动隐藏", "Disable auto-hide")
                : Loc.T("自动隐藏：鼠标移开后滑出屏幕边缘，悬停边缘把手展开", "Auto-hide: slide off-screen when idle, hover the edge handle to expand");
            string igTip = Loc.T("穿透模式：点击直接穿透到下方窗口；开启后界面不可操作，可在托盘菜单或设置中关闭", "Click-through: pass clicks straight through; while on the panel cannot be clicked — turn it off from the tray menu or settings");
            foreach (FooterTextToggle t in _tacticalToggles) if (t != null) t.SetTooltip(tacTip);
            foreach (FooterTextToggle t in _hideToggles) if (t != null) t.SetTooltip(hideTip);
            foreach (FooterTextToggle t in _ignoreToggles) if (t != null) t.SetTooltip(igTip);
        }

        // Called by the settings dialog.
        public void ApplyAccentFromDialog()
        {
            ApplyAccent(_settings.Accent, true);
        }

        public void ApplyOpacityFromDialog()
        {
            ApplyOpacity(_settings.UiOpacity, true);
            ApplyCardOpacity(_settings.CardOpacity, true);
        }

        public void ApplyMonitorSettingsFromDialog()
        {
            ApplyMonitorVisibility(true);
            SaveSoon();
        }

        public void ApplyTacticalFromDialog()
        {
            bool on = _settings.TacticalMode;
            Palette.Tactical = on;
            RebuildUi(true);
            if (_settingsWin != null) _settingsWin.OnOwnerTacticalChanged();
        }

        private void RebuildUi(bool save)
        {
            if (_closing) return;
            double oldPad = Pad;
            double panelLeft = Left + oldPad, panelTop = Top + oldPad;
            InitializeResources();
            BuildUi();
            ApplyAccent(_settings.Accent, false);
            ApplyOpacity(_settings.UiOpacity, false);
            ApplyCardOpacity(_settings.CardOpacity, false);
            SyncToggleVisuals();
            ApplyLanguage();
            ApplyMonitorVisibility(false);
            if (_lastSample != null) ApplySample(_lastSample);
            UpdateLayout();
            if (!_snapshotMode)
            {
                Left = panelLeft - Pad;
                Top = (_topDocked ? GetWorkArea().Top : panelTop) - Pad;
            }
            ClampWindowToWorkArea();
            UpdatePointerMode(true);
            if (_tray != null) _tray.SetAccent(ToDrawingColor(_accent));
            if (save) SaveSettingsNow();
        }

        private void SetTopDocked(bool on, double anchorCenterX, double anchorTop)
        {
            if (_topDocked == on || _closing) return;
            _topDocked = on;
            _settings.TopDocked = on;
            RebuildUi(false);
            UpdateLayout();
            Rect wa = GetWorkArea();
            double w = PanelWidth;
            double h = PanelHeight();
            double left = anchorCenterX - w / 2.0;
            double maxLeft = wa.Right - w;
            if (maxLeft < wa.Left) maxLeft = wa.Left;
            if (left < wa.Left) left = wa.Left;
            if (left > maxLeft) left = maxLeft;
            double top = on ? wa.Top : Math.Max(wa.Top, Math.Min(wa.Bottom - h, anchorTop));
            Left = left - Pad;
            Top = top - Pad;
            _normalLeft = left;
            _normalTop = top;
            UpdateLayout();
            ClampWindowToWorkArea();
            _lastInside = DateTime.UtcNow;
            SaveSoon();
        }

        public void SwitchLanguageFromDialog(bool english)
        {
            _settings.English = english;
            Loc.English = english;
            double keepLeft = double.NaN, keepTop = double.NaN;
            if (_settingsWin != null)
            {
                SettingsWindow old = _settingsWin;
                keepLeft = old.Left;
                keepTop = old.Top;
                _settingsWin = null;
                try { old.CloseQuietly(); } catch { }
            }
            ApplyLanguage();
            RefreshDockGeometry(true);
            SaveSettingsNow();
            OpenSettingsWindowAt(keepLeft, keepTop);
        }

        public void SaveSettingsNow()
        {
            SaveNow();
        }

        // ------------------------------------------------------------------ layout visibility

        private void ApplyMonitorVisibility(bool resetGraph)
        {
            bool cpu = _settings.ShowCpu;
            bool gpu = _settings.ShowGpu;
            bool temp = _settings.ShowTemp;
            bool fan = _settings.ShowFan;
            bool ram = _settings.ShowRam;
            // Without GPU monitoring there is no VRAM source, so hide that column instead of leaving an empty cell.
            bool vram = _settings.ShowVram && gpu;
            bool fps = _settings.ShowFps;

            _topRow.Visibility = (cpu || gpu) ? Visibility.Visible : Visibility.Collapsed;
            _cpuCard.Visibility = cpu ? Visibility.Visible : Visibility.Collapsed;
            _gpuCard.Visibility = gpu ? Visibility.Visible : Visibility.Collapsed;
            _gpuCard.Margin = new Thickness(cpu ? 10 : 0, 0, 0, 0);
            _graphCard.Visibility = (cpu || gpu) ? Visibility.Visible : Visibility.Collapsed;
            _fpsWrap.Visibility = fps ? Visibility.Visible : Visibility.Collapsed;

            LayoutStats(_cpuStats, _cpuTempWrap, _cpuFanWrap, temp, fan);
            LayoutStats(_gpuStats, _gpuTempWrap, _gpuFanWrap, temp, fan);

            _memoryCard.Visibility = (ram || vram) ? Visibility.Visible : Visibility.Collapsed;
            LayoutMemory(ram, vram);

            _batteryWrap.Visibility = (_settings.ShowBattery && _hasBattery) ? Visibility.Visible : Visibility.Collapsed;

            // v2.3: same monitor switches drive the compact tactical readout and the top-docked bar.
            bool batt = _settings.ShowBattery && _hasBattery;
            ShowUi(_tacCpuRow, cpu);
            ShowUi(_tacGpuRow, gpu);
            ShowUi(_tacRamRow, ram);
            ShowUi(_tacVramRow, vram);
            ShowUi(_tacTempRow, temp && (cpu || gpu));
            ShowUi(_tacFanRow, fan && (cpu || gpu));
            ShowUi(_tacFpsRow, fps);
            ShowUi(_tacBatteryRow, batt);
            ShowUi(_dockCpuBlock, cpu);
            ShowUi(_dockGpuBlock, gpu);
            ShowUi(_dockRamBlock, ram);
            ShowUi(_dockVramBlock, vram);
            ShowUi(_dockTempBlock, temp && (cpu || gpu));
            // v2.4: the top-docked bar no longer shows fan speeds at all.
            ShowUi(_dockFpsBlock, fps);
            ShowUi(_dockBatteryBlock, batt);

            // v2.7: the top-docked strip is only as wide as its visible groups, so turning a monitor
            // off reclaims that slot (and turning it back on re-centres the strip around its old centre).
            RefreshDockGeometry(resetGraph && !_snapshotMode && IsVisible && !_collapsed);

            _legendCpuDot.Visibility = cpu ? Visibility.Visible : Visibility.Collapsed;
            _legendCpuLabel.Visibility = cpu ? Visibility.Visible : Visibility.Collapsed;
            _legendGpuDot.Visibility = gpu ? Visibility.Visible : Visibility.Collapsed;
            _legendGpuLabel.Visibility = gpu ? Visibility.Visible : Visibility.Collapsed;
            _history.Configure(cpu, gpu);
            if (resetGraph) _history.Clear();

            _engine.WantCpu = cpu;
            _engine.WantGpu = gpu;
            _engine.WantTemp = temp;
            _engine.WantFan = fan;
            _engine.WantRam = ram;
            _engine.WantBattery = _settings.ShowBattery;

            UpdateFpsWanted();

            if (resetGraph && !_snapshotMode && IsVisible && !_collapsed)
            {
                Dispatcher.BeginInvoke(new Action(delegate { ClampWindowToWorkArea(); }), DispatcherPriority.Loaded);
            }
        }

        private static void ShowUi(UIElement element, bool visible)
        {
            if (element != null) element.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        }

        // v1.00: grouped rhythm in the top-docked strip. Fixed slots keep positions steady; gaps express
        // the grouping (RAM+VRAM and CPU+GPU are pairs, independent readings get a wider gap, battery sits
        // closer to the action buttons than to FPS so its reading has room without wasting right-side space).
        private void ApplyDockSpacing()
        {
            StackPanel[] blocks = { _dockCpuBlock, _dockGpuBlock, _dockRamBlock, _dockVramBlock, _dockTempBlock, _dockFpsBlock, _dockBatteryBlock };
            int[] groups = { 0, 1, 2, 2, 3, 4, 5 };
            bool any = false;
            int prevGroup = -1;
            int prevIndex = -1;
            for (int i = 0; i < blocks.Length; i++)
            {
                StackPanel b = blocks[i];
                if (b == null) continue;
                if (b.Visibility != Visibility.Visible)
                {
                    b.Margin = new Thickness(0);
                    continue;
                }
                double gap = 0.0;
                if (any)
                {
                    if (groups[i] == prevGroup) gap = DockGapTight;              // RAM <-> VRAM
                    else if (i == 1 && prevIndex == 0) gap = DockGapPair;        // CPU <-> GPU
                    else if (i == 6) gap = DockGapBattery;                       // FPS <-> battery
                    else gap = DockGapGroup;
                }
                b.Margin = new Thickness(gap, 0, 0, 0);
                prevGroup = groups[i];
                prevIndex = i;
                any = true;
            }
            if (_dockRightStack != null)
            {
                // Battery sits close to the action buttons; when there is no battery the buttons are just another group.
                double actionGap = 0.0;
                if (any)
                    actionGap = (_dockBatteryBlock != null && _dockBatteryBlock.Visibility == Visibility.Visible)
                        ? DockGapActions : DockGapGroup;
                _dockRightStack.Margin = new Thickness(actionGap, 0, 0, 0);
            }
        }

        private void RefreshDockGeometry(bool keepCenter)
        {
            if (_dockBar == null) return;
            ApplyDockSpacing();
            _dockBar.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double w = Math.Ceiling(_dockBar.DesiredSize.Width + DockPadLeft + DockPadRight);
            if (w < 120.0) w = 120.0;
            double oldW = _dockPanelWidth;
            _dockPanelWidth = w;
            if (!_topDocked) return;
            Width = w + Pad * 2.0;
            if (keepCenter && !_snapshotMode && !_closing && !_collapsed && !_animating && IsVisible && Math.Abs(w - oldW) > 0.1)
            {
                Rect wa = GetWorkArea();
                double pad = Pad;
                double left = Left + pad + oldW / 2.0 - w / 2.0;
                double top = Top + pad;
                SnapAndClamp(ref left, ref top, false);
                Left = left - pad;
                Top = wa.Top - pad;
                _normalLeft = left;
                _normalTop = wa.Top;
            }
        }

        private void LayoutStats(Grid stats, StackPanel tempWrap, StackPanel fanWrap, bool showTemp, bool showFan)
        {
            stats.ColumnDefinitions.Clear();
            stats.Children.Clear();
            if (!showTemp && !showFan)
            {
                stats.Visibility = Visibility.Collapsed;
                return;
            }
            stats.Visibility = Visibility.Visible;
            stats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            if (showTemp && showFan)
            {
                stats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                Grid.SetColumn(tempWrap, 0);
                Grid.SetColumn(fanWrap, 1);
                stats.Children.Add(tempWrap);
                stats.Children.Add(fanWrap);
            }
            else if (showTemp)
            {
                Grid.SetColumn(tempWrap, 0);
                stats.Children.Add(tempWrap);
            }
            else
            {
                Grid.SetColumn(fanWrap, 0);
                stats.Children.Add(fanWrap);
            }
        }

        private void LayoutMemory(bool ram, bool vram)
        {
            _memoryGrid.ColumnDefinitions.Clear();
            _memoryGrid.Children.Clear();
            if (!ram && !vram) return;
            if (ram && vram)
            {
                _memoryGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                _memoryGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1) });
                _memoryGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                _ramCol.Margin = new Thickness(0, 0, 11, 0);
                _vramCol.Margin = new Thickness(11, 0, 0, 0);
                Grid.SetColumn(_ramCol, 0);
                Grid.SetColumn(_memDivider, 1);
                Grid.SetColumn(_vramCol, 2);
                _memoryGrid.Children.Add(_ramCol);
                _memoryGrid.Children.Add(_memDivider);
                _memoryGrid.Children.Add(_vramCol);
            }
            else if (ram)
            {
                _memoryGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                _ramCol.Margin = new Thickness(0);
                Grid.SetColumn(_ramCol, 0);
                _memoryGrid.Children.Add(_ramCol);
            }
            else
            {
                _memoryGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                _vramCol.Margin = new Thickness(0);
                Grid.SetColumn(_vramCol, 0);
                _memoryGrid.Children.Add(_vramCol);
            }
        }

        private void UpdateFpsWanted()
        {
            bool on = _settings.ShowFps && IsVisible && !_collapsed && !_closing;
            _engine.SetFpsEnabled(on);
        }

        // ------------------------------------------------------------------ positioning & drag

        private static double SystemDpiScale()
        {
            try
            {
                using (System.Drawing.Graphics g = System.Drawing.Graphics.FromHwnd(IntPtr.Zero))
                {
                    if (g.DpiX > 0) return g.DpiX / 96.0;
                }
            }
            catch { }
            return 1.0;
        }

        private static Rect PrimaryWorkAreaDip()
        {
            try
            {
                System.Windows.Forms.Screen s = System.Windows.Forms.Screen.PrimaryScreen;
                if (s != null)
                {
                    double scale = SystemDpiScale();
                    System.Drawing.Rectangle r = s.WorkingArea;
                    return new Rect(r.Left / scale, r.Top / scale, r.Width / scale, r.Height / scale);
                }
            }
            catch { }
            return SystemParameters.WorkArea;
        }

        private Rect GetWorkArea()
        {
            try
            {
                IntPtr hwnd = new WindowInteropHelper(this).Handle;
                PresentationSource source = PresentationSource.FromVisual(this);
                if (hwnd != IntPtr.Zero && source != null && source.CompositionTarget != null)
                {
                    System.Windows.Forms.Screen screen = System.Windows.Forms.Screen.FromHandle(hwnd);
                    if (screen != null)
                    {
                        Matrix m = source.CompositionTarget.TransformFromDevice;
                        Point tl = m.Transform(new Point(screen.WorkingArea.Left, screen.WorkingArea.Top));
                        Point br = m.Transform(new Point(screen.WorkingArea.Right, screen.WorkingArea.Bottom));
                        return new Rect(tl, br);
                    }
                }
            }
            catch { }
            return PrimaryWorkAreaDip();
        }

        // Magnetic snapping to the work-area edges plus a hard clamp so no part can be dragged off-screen.
        // Coordinates are for the visible panel card; the transparent shadow padding is added by callers.
        private void SnapAndClamp(ref double left, ref double top, bool snap)
        {
            double w = PanelWidth;
            double h = PanelHeight();
            Rect wa = GetWorkArea();
            double minLeft = wa.Left;
            double maxLeft = wa.Right - w;
            double minTop = wa.Top;
            double maxTop = wa.Bottom - h;
            if (maxLeft < minLeft) maxLeft = minLeft;
            if (maxTop < minTop) maxTop = minTop;
            if (snap)
            {
                // v1.00: horizontal centre magnet for the top-docked strip (and while dragging to the top edge),
                // so centring the bar at the top takes a gentle tug instead of pixel-perfect aiming.
                bool nearTop = Math.Abs(top - minTop) <= SnapThreshold;
                if ((_topDocked || nearTop) && left > minLeft + 0.6 && left < maxLeft - 0.6)
                {
                    double centerX = left + w / 2.0;
                    double waCenter = wa.Left + wa.Width / 2.0;
                    if (Math.Abs(centerX - waCenter) <= CenterSnapThreshold) left = waCenter - w / 2.0;
                }
                if (Math.Abs(left - minLeft) <= SnapThreshold) left = minLeft;
                else if (Math.Abs(left - maxLeft) <= SnapThreshold) left = maxLeft;
                if (Math.Abs(top - minTop) <= SnapThreshold) top = minTop;
                else if (Math.Abs(top - maxTop) <= SnapThreshold) top = maxTop;
            }
            if (left < minLeft) left = minLeft;
            if (left > maxLeft) left = maxLeft;
            if (top < minTop) top = minTop;
            if (top > maxTop) top = maxTop;
        }

        private void ClampWindowToWorkArea()
        {
            if (_collapsed || _animating || _closing) return;
            double pad = Pad;
            double left = Left + pad, top = Top + pad;
            if (_topDocked) top = GetWorkArea().Top;
            SnapAndClamp(ref left, ref top, false);
            if (Math.Abs(left - pad - Left) > 0.1 || Math.Abs(top - pad - Top) > 0.1)
            {
                Left = left - pad;
                Top = top - pad;
            }
            _normalLeft = left;
            _normalTop = top;
        }

        public Rect GetWorkAreaPublic() { return GetWorkArea(); }

        public Rect GetPanelRect()
        {
            double pad = Pad;
            return new Rect(Left + pad, Top + pad, PanelWidth, PanelHeight());
        }

        private void PositionInitial()
        {
            if (_snapshotMode)
            {
                Left = -4000;
                Top = -2000;
                _normalLeft = Left;
                _normalTop = Top;
                return;
            }

            Rect wa = PrimaryWorkAreaDip();
            double left = wa.Right - PanelWidth - 22;
            double top = _topDocked ? wa.Top : wa.Top + 22;
            if (_topDocked) left = wa.Left + (wa.Width - PanelWidth) / 2.0;

            if (!double.IsNaN(_settings.Left) && !double.IsNaN(_settings.Top))
            {
                double scale = SystemDpiScale();
                double virtLeft = SystemParameters.VirtualScreenLeft / scale;
                double virtTop = SystemParameters.VirtualScreenTop / scale;
                double virtW = SystemParameters.VirtualScreenWidth / scale;
                double virtH = SystemParameters.VirtualScreenHeight / scale;
                bool visible = _settings.Left + 90 > virtLeft
                    && _settings.Left < virtLeft + virtW - 90
                    && _settings.Top + 50 > virtTop
                    && _settings.Top < virtTop + virtH - 50;
                if (visible)
                {
                    left = _settings.Left;
                    top = _topDocked ? wa.Top : _settings.Top;
                }
            }

            SnapAndClamp(ref left, ref top, false);
            double pad = Pad;
            Left = left - pad;
            Top = top - pad;
            _normalLeft = left;
            _normalTop = top;
        }

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            UIElement root = sender as UIElement;
            if (root == null || e.LeftButton != MouseButtonState.Pressed || _collapsed || _closing) return;
            DependencyObject d = e.OriginalSource as DependencyObject;
            while (d != null && d != root)
            {
                if (d is IconButton || d is FooterTextToggle || d is ToggleChip || d is ValueSlider || d is HueSlider || d is ColorSwatch) return;
                d = VisualTreeHelper.GetParent(d);
            }
            PresentationSource src = PresentationSource.FromVisual(this);
            if (src == null || src.CompositionTarget == null) return;
            System.Drawing.Point cp;
            if (!GetCursorPos(out cp)) return;
            Matrix m = src.CompositionTarget.TransformFromDevice;
            _dragStartCursorDip = m.Transform(new Point(cp.X, cp.Y));
            _dragStartLeft = Left;
            _dragStartTop = Top;
            _dragging = true;
            _dragElement = root;
            root.CaptureMouse();
            e.Handled = true;
        }

        private void Header_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragging) return;
            if (e.LeftButton != MouseButtonState.Pressed)
            {
                EndDrag();
                return;
            }
            System.Drawing.Point cp;
            if (!GetCursorPos(out cp)) return;
            PresentationSource src = PresentationSource.FromVisual(this);
            if (src == null || src.CompositionTarget == null) return;
            Matrix m = src.CompositionTarget.TransformFromDevice;
            Point now = m.Transform(new Point(cp.X, cp.Y));
            double pad = Pad;
            double panelLeft = (_dragStartLeft + pad) + (now.X - _dragStartCursorDip.X);
            double panelTop = (_dragStartTop + pad) + (now.Y - _dragStartCursorDip.Y);
            SnapAndClamp(ref panelLeft, ref panelTop, true);
            Left = panelLeft - pad;
            Top = panelTop - pad;
        }

        private void Header_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_dragging) EndDrag();
        }

        private void EndDrag()
        {
            if (!_dragging) return;
            _dragging = false;
            if (_dragElement != null && _dragElement.IsMouseCaptured) _dragElement.ReleaseMouseCapture();
            _dragElement = null;
            double pad = Pad;
            double left = Left + pad;
            double top = Top + pad;
            _normalLeft = left;
            _normalTop = top;
            Rect wa = GetWorkArea();
            bool atTop = top <= wa.Top + 0.6;
            bool touchingSide = left <= wa.Left + 0.6 || (left + PanelWidth) >= wa.Right - 0.6;
            // v2.3: dropping against the top edge away from the left/right edges activates the top-docked bar.
            bool wantTopDock = atTop && !touchingSide;
            if (wantTopDock != _topDocked)
            {
                SetTopDocked(wantTopDock, left + PanelWidth / 2.0, top);
            }
            else
            {
                _dockSide = (left + PanelWidth / 2.0) < (wa.Left + wa.Width / 2.0) ? "left" : "right";
            }
            _lastInside = DateTime.UtcNow;
            SaveSoon();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _loadedAt = DateTime.UtcNow;
            _lastInside = _loadedAt;

            if (_snapshotMode)
            {
                SettingsWindow dialog = null;
                if (_openSettingsInstant)
                {
                    dialog = new SettingsWindow(this, _settings, true);
                    dialog.Left = -4000;
                    dialog.Top = -2000;
                    dialog.Show();
                }
                UpdateFpsWanted();
                DispatcherTimer shot = new DispatcherTimer();
                shot.Interval = TimeSpan.FromMilliseconds(SnapshotDelayMs);
                shot.Tick += delegate
                {
                    shot.Stop();
                    try { CaptureSnapshot(); } catch { }
                    if (dialog != null)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(SnapshotDialogPath)) dialog.CaptureTo(SnapshotDialogPath);
                            dialog.Close();
                        }
                        catch { }
                    }
                    ExitApp();
                };
                shot.Start();
                return;
            }

            _tray = new TrayController(this, ToDrawingColor(_accent));
            _tray.SyncChecks(_settings.AutoHide, _ignoreMouse, _settings.AutoStart);
            _tray.ApplyLanguage();
            if (_ignoreMouse)
            {
                Topmost = true;
                UpdatePointerMode(true);
                SaveSoon();
            }
            UpdateFpsWanted();
            if (_openSettingsInstant)
            {
                Dispatcher.BeginInvoke(new Action(delegate { OpenSettingsWindow(); }), DispatcherPriority.Background);
            }
        }

        private System.Drawing.Color ToDrawingColor(Color c)
        {
            return System.Drawing.Color.FromArgb(c.A, c.R, c.G, c.B);
        }

        // ------------------------------------------------------------------ sensors

        private void OnSample(Sample sample)
        {
            if (_closing) return;
            Dispatcher.BeginInvoke(new Action(delegate { ApplySample(sample); }), DispatcherPriority.Background);
        }

        private void ApplySample(Sample s)
        {
            if (_closing) return;
            _sampleCount++;
            _lastSample = s;

            if (_sampleCount == 4 || (_sampleCount > 4 && (_sampleCount - 4) % 300 == 0))
                Native.TrimWorkingSet();

            // v2.1: pass the full cleaned model name; RingGauge wraps onto two lines when needed.
            if (!string.IsNullOrEmpty(s.CpuModel) && s.CpuModel != _lastCpuModel)
            {
                _lastCpuModel = s.CpuModel;
                _cpuRing.Caption = s.CpuModel.Trim().Length == 0 ? "CPU" : s.CpuModel.Trim();
            }
            if (!string.IsNullOrEmpty(s.GpuModel) && s.GpuModel != _lastGpuModel)
            {
                _lastGpuModel = s.GpuModel;
                _gpuRing.Caption = s.GpuModel.Trim().Length == 0 ? "GPU" : s.GpuModel.Trim();
            }

            double cpu = SafePercent(s.CpuLoad);
            double gpu = SafePercent(s.GpuLoad);
            _cpuRing.Value = cpu;
            _gpuRing.Value = gpu;

            SetPower(_cpuPower, s.CpuPower);
            SetPower(_gpuPower, s.GpuPower);

            SetStat(_cpuTempVal, _cpuTempUnit, s.CpuTemp, "0", "°C");
            SetStat(_cpuFanVal, _cpuFanUnit, s.CpuFan, "0", s.CpuFanPercent ? "%" : "RPM");
            SetStat(_gpuTempVal, _gpuTempUnit, s.GpuTemp, "0", "°C");
            SetStat(_gpuFanVal, _gpuFanUnit, s.GpuFan, "0", s.GpuFanPercent ? "%" : "RPM");

            if (_settings.ShowFps)
            {
                if (double.IsNaN(s.Fps))
                {
                    _fpsVal.Text = "--";
                    _fpsVal.Foreground = Palette.Muted;
                }
                else
                {
                    _fpsVal.Text = Math.Round(s.Fps).ToString("0", CultureInfo.InvariantCulture);
                    _fpsVal.Foreground = Palette.TextPrimary;
                }
            }

            SetMemory(_ramPct, _ramBar, _ramDetail, s.RamPct, s.RamUsedGB, s.RamTotalGB);
            SetMemory(_vramPct, _vramBar, _vramDetail, s.VramUsedGB >= 0 && s.VramTotalGB > 0 ? s.VramUsedGB / s.VramTotalGB * 100.0 : double.NaN, s.VramUsedGB, s.VramTotalGB);

            _history.Push(cpu, gpu);

            _hasBattery = s.BatteryPct >= 0;
            if (_hasBattery)
            {
                _batteryIcon.Level = s.BatteryPct;
                _batteryIcon.AcOnline = s.AcOnline;
                _batteryText.Text = s.BatteryPct.ToString(CultureInfo.InvariantCulture) + "%";
                ToolTipService.SetToolTip(_batteryWrap, Loc.T("电池 ", "Battery ") + s.BatteryPct + "% · " + (s.AcOnline ? Loc.T("已接通电源", "Plugged in") : Loc.T("使用电池", "On battery")));
            }
            _batteryWrap.Visibility = (_hasBattery && _settings.ShowBattery) ? Visibility.Visible : Visibility.Collapsed;
            ShowUi(_tacBatteryRow, _hasBattery && _settings.ShowBattery);
            bool dockBattery = _hasBattery && _settings.ShowBattery;
            bool dockBatteryWasVisible = _dockBatteryBlock != null && _dockBatteryBlock.Visibility == Visibility.Visible;
            ShowUi(_dockBatteryBlock, dockBattery);
            if (dockBatteryWasVisible != dockBattery) RefreshDockGeometry(true);

            UpdateCompactValues(s, cpu, gpu);

            if (_tray != null)
            {
                // v1.01: native notification-area tooltip (CPU / GPU usage + temperature), positioned and drawn by the shell.
                _tray.UpdateHover(
                    PercentText(cpu), TempText(s.CpuTemp),
                    PercentText(gpu), TempText(s.GpuTemp),
                    _settings.ShowCpu, _settings.ShowGpu, _settings.ShowTemp);
            }
        }

        private void UpdateCompactValues(Sample s, double cpu, double gpu)
        {
            double vramPct = (s.VramUsedGB >= 0 && s.VramTotalGB > 0) ? s.VramUsedGB / s.VramTotalGB * 100.0 : double.NaN;
            string cpuLine = PercentText(cpu) + "  " + PowerText(s.CpuPower);
            string gpuLine = PercentText(gpu) + "  " + PowerText(s.GpuPower);
            string ramLine = PercentText(s.RamPct);
            string vramLine = PercentText(vramPct);
            string tempLine = TempText(s.CpuTemp) + " / " + TempText(s.GpuTemp);
            string fanLine = FanText(s.CpuFan, s.CpuFanPercent) + " / " + FanText(s.GpuFan, s.GpuFanPercent);
            string fpsLine = FpsText(s.Fps);
            string battLine = s.BatteryPct >= 0 ? s.BatteryPct.ToString("0", CultureInfo.InvariantCulture) + "%" : "--";
            bool tempOk = IsNum(s.CpuTemp) || IsNum(s.GpuTemp);
            bool fanOk = IsNum(s.CpuFan) || IsNum(s.GpuFan);

            SetCompact(_tacCpuVal, cpuLine, true);
            SetCompact(_tacGpuVal, gpuLine, true);
            SetCompact(_tacRamVal, ramLine, IsNum(s.RamPct));
            SetCompact(_tacVramVal, vramLine, IsNum(vramPct));
            SetCompact(_tacTempVal, tempLine, tempOk);
            SetCompact(_tacFanVal, fanLine, fanOk);
            SetCompact(_tacFpsVal, fpsLine, IsNum(s.Fps));
            SetCompact(_tacBatteryVal, battLine, s.BatteryPct >= 0);

            // v2.4 top-docked bar: large bold percentages + stacked label/power, energy-cell memory, big FPS.
            if (_dockCpuPct != null)
            {
                _dockCpuPct.Text = PercentText(cpu);
                _dockCpuPct.Foreground = Palette.TextPrimary;
                bool cpuPw = IsNum(s.CpuPower) && s.CpuPower > 0.2;
                _dockCpuPower.Text = PowerText(s.CpuPower);
                _dockCpuPower.Foreground = cpuPw ? Palette.TextSecondary : Palette.Muted;
            }
            if (_dockGpuPct != null)
            {
                _dockGpuPct.Text = PercentText(gpu);
                _dockGpuPct.Foreground = Palette.TextPrimary;
                bool gpuPw = IsNum(s.GpuPower) && s.GpuPower > 0.2;
                _dockGpuPower.Text = PowerText(s.GpuPower);
                _dockGpuPower.Foreground = gpuPw ? Palette.TextSecondary : Palette.Muted;
            }
            bool ramOk = IsNum(s.RamPct);
            SetCompact(_dockRamPct, ramLine, ramOk);
            if (_dockRamBar != null) _dockRamBar.Value = ramOk ? SafePercent(s.RamPct) : 0;
            bool vramOk = IsNum(vramPct);
            SetCompact(_dockVramPct, vramLine, vramOk);
            if (_dockVramBar != null) _dockVramBar.Value = vramOk ? SafePercent(vramPct) : 0;
            SetCompact(_dockTempVal, tempLine, tempOk);
            SetCompact(_dockFpsVal, fpsLine, IsNum(s.Fps));
            SetCompact(_dockBatteryVal, battLine, s.BatteryPct >= 0);
        }

        private static bool IsNum(double v) { return !double.IsNaN(v) && !double.IsInfinity(v); }

        private static bool ProbeBatteryPresent()
        {
            try
            {
                Native.SYSTEM_POWER_STATUS ps;
                return Native.GetSystemPowerStatus(out ps) && ps.BatteryFlag != 128 && ps.BatteryLifePercent <= 100;
            }
            catch { return false; }
        }

        private static string PercentText(double v)
        {
            if (!IsNum(v)) return "--";
            double p = Math.Max(0.0, Math.Min(100.0, v));
            return Math.Round(p).ToString("0", CultureInfo.InvariantCulture) + "%";
        }

        private static string PowerText(double w)
        {
            if (!IsNum(w) || w <= 0.2) return "--";
            string fmt = w >= 100.0 ? "0" : "0.0";
            return w.ToString(fmt, CultureInfo.InvariantCulture) + " W";
        }

        private static string TempText(double c)
        {
            if (!IsNum(c)) return "--";
            return Math.Round(c).ToString("0", CultureInfo.InvariantCulture) + "°";
        }

        private static string FanText(double v, bool percent)
        {
            if (!IsNum(v)) return "--";
            return Math.Round(v).ToString("0", CultureInfo.InvariantCulture) + (percent ? "%" : "");
        }

        private static string FpsText(double v)
        {
            if (!IsNum(v)) return "--";
            return Math.Round(v).ToString("0", CultureInfo.InvariantCulture);
        }

        private static void SetCompact(TextBlock tb, string text, bool hasData)
        {
            if (tb == null) return;
            tb.Text = text;
            tb.Foreground = hasData ? Palette.TextPrimary : Palette.Muted;
        }

        private static double SafePercent(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return 0;
            if (value < 0) return 0;
            if (value > 100) return 100;
            return value;
        }

        private static void SetPower(TextBlock target, double watts)
        {
            if (double.IsNaN(watts) || double.IsInfinity(watts) || watts <= 0.2)
            {
                target.Text = "--";
                target.Foreground = Palette.Muted;
                return;
            }
            string fmt = watts >= 100.0 ? "0" : "0.0";
            target.Text = watts.ToString(fmt, CultureInfo.InvariantCulture) + " W";
            target.Foreground = Palette.Silver;
        }

        private static void SetStat(TextBlock value, TextBlock unit, double number, string format, string unitText)
        {
            if (double.IsNaN(number) || double.IsInfinity(number))
            {
                value.Text = "--";
                value.Foreground = Palette.Muted;
                unit.Text = "";
                return;
            }
            value.Text = number.ToString(format, CultureInfo.InvariantCulture);
            value.Foreground = Palette.TextPrimary;
            unit.Text = unitText;
        }

        private static void SetMemory(TextBlock pct, SegmentedBar bar, TextBlock detail, double percent, double usedGB, double totalGB)
        {
            if (double.IsNaN(percent) || double.IsNaN(usedGB) || double.IsNaN(totalGB) || totalGB <= 0)
            {
                pct.Text = "--";
                pct.Foreground = Palette.Muted;
                bar.Value = 0;
                detail.Text = "-- / -- GB";
                return;
            }
            pct.Text = Math.Round(percent).ToString("0", CultureInfo.InvariantCulture) + "%";
            pct.Foreground = Palette.TextPrimary;
            bar.Value = SafePercent(percent);
            detail.Text = usedGB.ToString("0.0", CultureInfo.InvariantCulture) + " / " + totalGB.ToString("0.0", CultureInfo.InvariantCulture) + " GB";
        }

        // ------------------------------------------------------------------ preferences

        private void SetAutoHide(bool value, bool sync)
        {
            // v2.2: ignore-mouse mode and edge auto-hide are mutually exclusive (the edge handle would be unreachable).
            if (value && _ignoreMouse) value = false;
            _settings.AutoHide = value;
            UpdateToggleTooltips();
            if (sync)
            {
                SyncToggleVisuals();
                if (_settingsWin != null) _settingsWin.SyncBehavior();
            }
            _lastInside = DateTime.UtcNow;
            if (!value && _collapsed) Expand();
            if (_tray != null) _tray.SyncChecks(_settings.AutoHide, _ignoreMouse, _settings.AutoStart);
            SaveSoon();
        }

        private bool SetAutoStart(bool value, bool sync)
        {
            bool ok = AutoStart.Set(value);
            if (ok)
            {
                _settings.AutoStart = value;
                if (sync && _settingsWin != null) _settingsWin.SyncBehavior();
                if (_tray != null) _tray.SyncChecks(_settings.AutoHide, _ignoreMouse, _settings.AutoStart);
                SaveSoon();
            }
            return ok;
        }

        private void SetIgnoreMouse(bool value, bool sync)
        {
            if (_snapshotMode || _closing) return;
            if (_autoIgnoreActive)
            {
                _autoIgnoreActive = false;
                if (!value)
                {
                    IntPtr fgNow;
                    if (Native.IsForegroundFullscreen(out fgNow)) _suppressedAutoForFg = fgNow;
                }
                _settings.AutoHide = _autoHideBeforeFullscreen;
            }
            if (_ignoreMouse != value)
            {
                _ignoreMouse = value;
                _settings.IgnoreMouse = value;
                if (value)
                {
                    // v2.4: click-through mode cancels auto-hide (the edge handle would be unreachable).
                    _settings.AutoHide = false;
                    if (_collapsed) Expand();
                    if (!IsVisible)
                    {
                        ShowActivated = false;
                        Show();
                        UpdateLayout();
                    }
                    if (!_collapsed) Topmost = true;
                    _lastInside = DateTime.UtcNow;
                }
                SyncToggleVisuals();
                UpdatePointerMode(true);
                if (sync)
                {
                    if (_settingsWin != null) _settingsWin.SyncBehavior();
                    if (_tray != null) _tray.SyncChecks(_settings.AutoHide, _ignoreMouse, _settings.AutoStart);
                }
                SaveSoon();
            }
            else
            {
                UpdatePointerMode(true);
                if (sync)
                {
                    if (_settingsWin != null) _settingsWin.SyncBehavior();
                    if (_tray != null) _tray.SyncChecks(_settings.AutoHide, _ignoreMouse, _settings.AutoStart);
                }
            }
        }

        // v2.4: click-through mode (穿透模式) is pure mouse pass-through: WS_EX_TRANSPARENT + HTTRANSPARENT.
        private void UpdatePointerMode(bool forceStyle)
        {
            if (_snapshotMode || _closing) return;
            try
            {
                IntPtr hwnd = new WindowInteropHelper(this).Handle;
                if (_rootGrid != null)
                    _rootGrid.Background = Palette.Tactical ? ShieldBackground : Brushes.Transparent;
                if (hwnd == IntPtr.Zero) return;
                bool pass = _ignoreMouse;
                int ex = GetWindowLong(hwnd, GWL_EXSTYLE);
                int old = ex;
                if (pass) ex |= WS_EX_TRANSPARENT | WS_EX_NOACTIVATE;
                else ex &= ~(WS_EX_TRANSPARENT | WS_EX_NOACTIVATE);
                if (ex != old || forceStyle)
                {
                    SetWindowLong(hwnd, GWL_EXSTYLE, ex);
                    SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);
                }
                HwndSource src = HwndSource.FromHwnd(hwnd);
                if (src != null)
                {
                    if (_ignoreMouse && !_ignoreHookAdded) { src.AddHook(IgnoreMouseWndProc); _ignoreHookAdded = true; }
                    else if (!_ignoreMouse && _ignoreHookAdded) { src.RemoveHook(IgnoreMouseWndProc); _ignoreHookAdded = false; }
                }
                if (_ignoreMouse && !_collapsed) Topmost = true;
            }
            catch { }
        }

        private IntPtr IgnoreMouseWndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (!_ignoreMouse) return IntPtr.Zero;
            if (msg == 0x0084)
            {
                handled = true;
                return new IntPtr(-1); // HTTRANSPARENT: pure click-through to whatever is below
            }
            return IntPtr.Zero;
        }

        // v2.4: auto click-through while another app (typically a game) is fullscreen on the monitor.
        // The manual click-through preference and the auto-hide state are preserved and restored when fullscreen ends.
        private void UpdateFullscreenAutoIgnore()
        {
            if (_snapshotMode || _closing) return;
            IntPtr fg;
            bool full = Native.IsForegroundFullscreen(out fg);
            if (!full)
            {
                _suppressedAutoForFg = IntPtr.Zero;
                if (!_autoIgnoreActive) return;
                _autoIgnoreActive = false;
                _ignoreMouse = false;
                _settings.AutoHide = _autoHideBeforeFullscreen;
                if (_collapsed) Expand();
                UpdatePointerMode(true);
                SyncToggleVisuals();
                if (_settingsWin != null) _settingsWin.SyncBehavior();
                if (_tray != null) _tray.SyncChecks(_settings.AutoHide, _ignoreMouse, _settings.AutoStart);
                _lastInside = DateTime.UtcNow;
                return;
            }
            if (_autoIgnoreActive || _ignoreMouse) return;
            if (_suppressedAutoForFg != IntPtr.Zero && _suppressedAutoForFg == fg) return;
            _autoIgnoreActive = true;
            _autoHideBeforeFullscreen = _settings.AutoHide;
            _settings.AutoHide = false;
            if (_collapsed) Expand();
            if (!IsVisible)
            {
                ShowActivated = false;
                Show();
                UpdateLayout();
            }
            _ignoreMouse = true;
            UpdatePointerMode(true);
            SyncToggleVisuals();
            if (_settingsWin != null) _settingsWin.SyncBehavior();
            if (_tray != null) _tray.SyncChecks(_settings.AutoHide, _ignoreMouse, _settings.AutoStart);
            _lastInside = DateTime.UtcNow;
        }

        // v2.3: keep the panel above borderless-fullscreen games (they can demote topmost windows when they activate).
        // Re-asserting HWND_TOPMOST with SWP_NOACTIVATE does not steal focus or touch the game's rendering surface.
        private void ReassertTopMost()
        {
            if (_snapshotMode || _closing) return;
            if (_collapsed || !IsVisible)
            {
                if (_handleWin != null && _handleWin.IsVisible) _handleWin.KeepOnTop();
                return;
            }
            // v2.4: PULSE is always topmost, so always re-assert it.
            try
            {
                IntPtr hwnd = new WindowInteropHelper(this).Handle;
                if (hwnd != IntPtr.Zero)
                    SetWindowPos(hwnd, new IntPtr(-1), 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | 0x0200);
            }
            catch { }
        }

        public void SettingsSetAutoHide(bool value) { SetAutoHide(value, true); }
        public bool SettingsSetAutoStart(bool value) { return SetAutoStart(value, true); }
        public void SettingsSetIgnoreMouse(bool value) { SetIgnoreMouse(value, true); }

        // ------------------------------------------------------------------ settings dialog & tray bridge

        private void OpenSettingsWindow()
        {
            OpenSettingsWindowAt(double.NaN, double.NaN);
        }

        private void OpenSettingsWindowAt(double atLeft, double atTop)
        {
            if (_closing) return;
            if (_settingsWin != null)
            {
                _settingsWin.Activate();
                return;
            }
            if (_collapsed) Expand();
            if (!IsVisible)
            {
                ShowActivated = !_ignoreMouse;
                Show();
                UpdateLayout();
                Topmost = true;
                UpdateFpsWanted();
            }

            _lastInside = DateTime.UtcNow;
            SettingsWindow w = new SettingsWindow(this, _settings, false);
            _settingsWin = w;

            Rect wa = GetWorkArea();
            double dw = 348;
            double dh = Math.Min(560, wa.Height - 16);
            double left, top;
            if (!double.IsNaN(atLeft) && !double.IsNaN(atTop))
            {
                left = atLeft;
                top = atTop;
            }
            else
            {
                Rect panel = GetPanelRect();
                left = panel.Right + 10;
                if (left + dw > wa.Right) left = panel.Left - dw - 10;
                if (left < wa.Left) left = wa.Left + (wa.Width - dw) / 2.0;
                top = panel.Top;
                if (top + dh > wa.Bottom) top = wa.Bottom - dh;
            }
            if (left < wa.Left) left = wa.Left;
            if (left + dw > wa.Right) left = wa.Right - dw;
            if (top < wa.Top) top = wa.Top;
            if (top + dh > wa.Bottom) top = wa.Bottom - dh;
            w.WindowStartupLocation = WindowStartupLocation.Manual;
            w.Left = left;
            w.Top = top;
            w.Show();
            w.Activate();
        }

        public void TrayOpenSettings()
        {
            if (_closing) return;
            if (_collapsed) Expand();
            else if (!IsVisible)
            {
                ShowActivated = !_ignoreMouse;
                Show();
                UpdateLayout();
                Topmost = true;
                UpdateFpsWanted();
            }
            OpenSettingsWindow();
        }

        public void NotifySettingsClosed(SettingsWindow window)
        {
            if (_settingsWin == window) _settingsWin = null;
            _lastInside = DateTime.UtcNow;
            Native.TrimWorkingSet();
        }

        public void TrayShow()
        {
            if (_closing) return;
            if (_collapsed)
            {
                Expand();
                return;
            }
            if (!IsVisible)
            {
                ShowActivated = !_ignoreMouse;
                Show();
                UpdateLayout();
                Topmost = true;
                Activate();
                Focus();
                _lastInside = DateTime.UtcNow;
                UpdateFpsWanted();
                return;
            }
            Topmost = true;
            if (!_ignoreMouse) { Activate(); Focus(); }
        }

        public void TrayToggleAutoHide() { SetAutoHide(!_settings.AutoHide, true); }
        public void TrayToggleAutoStart() { SetAutoStart(!_settings.AutoStart, true); }
        public void TrayToggleIgnoreMouse() { SetIgnoreMouse(!_ignoreMouse, true); }

        public void TrayExit() { ExitApp(); }

        public void NotifyTrayMenu(bool open)
        {
            _trayMenuOpen = open;
            if (!open) _lastInside = DateTime.UtcNow;
        }

        // ------------------------------------------------------------------ window actions

        private void MinimizeToTray()
        {
            if (_snapshotMode || _closing) return;
            if (_settingsWin != null)
            {
                try { _settingsWin.Close(); } catch { }
                _settingsWin = null;
            }
            _lastInside = DateTime.UtcNow;
            if (_collapsed)
            {
                _collapsed = false;
                if (_handleWin != null) _handleWin.HideHandle();
            }
            Hide();
            UpdateFpsWanted();
            Native.TrimWorkingSet();
        }

        private void ExitApp()
        {
            if (_closing) return;
            SaveNow();
            _closing = true;
            if (_settingsWin != null)
            {
                try { _settingsWin.Close(); } catch { }
                _settingsWin = null;
            }
            Application.Current.Shutdown();
        }

        // ------------------------------------------------------------------ auto hide

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (_closing || _snapshotMode) return;
            DateTime now = DateTime.UtcNow;

            if (_collapsed)
            {
                if (!_animating && _handleWin != null && _handleWin.IsMouseOver) Expand();
                return;
            }

            if (!IsVisible) return;
            if (_animating) return;
            // v2.2: ignore-mouse mode never tucks into the screen edge.
            if (_ignoreMouse) { _lastInside = now; return; }

            if (_settingsWin != null || _dragging || _trayMenuOpen)
            {
                _lastInside = now;
                return;
            }

            if (IsMouseOver)
            {
                _lastInside = now;
                return;
            }

            if (!_settings.AutoHide) return;
            if ((now - _lastInside).TotalMilliseconds < 820) return;
            if ((now - _loadedAt).TotalMilliseconds < 950) return;
            Collapse();
        }

        // v2.3: auto-hide now slides the real window off-screen (towards the nearest side, or upwards in top-docked mode)
// and leaves a slimmer edge handle behind. No shrinking / fading in place anymore.
        private void Collapse()
        {
            if (_collapsed || _animating || _closing || _dragging || _settingsWin != null || _trayMenuOpen || _ignoreMouse) return;
            Rect wa = GetWorkArea();
            double pad = Pad;
            double panelH = PanelHeight();
            double panelW = PanelWidth;
            _normalLeft = Left + pad;
            _normalTop = Top + pad;
            _collapseCenterY = _normalTop + panelH / 2.0;
            _collapseCenterX = _normalLeft + panelW / 2.0;
            if (_topDocked)
            {
                _collapseSide = "top";
            }
            else
            {
                _dockSide = ((_normalLeft + panelW / 2.0) < (wa.Left + wa.Width / 2.0)) ? "left" : "right";
                _collapseSide = _dockSide;
            }
            _animating = true;

            double target;
            if (_collapseSide == "top") target = wa.Top - ActualHeight;
            else if (_collapseSide == "right") target = wa.Right;
            else target = wa.Left - ActualWidth;

            DoubleAnimation slide;
            if (_collapseSide == "top") slide = new DoubleAnimation(Top, target, TimeSpan.FromMilliseconds(190));
            else slide = new DoubleAnimation(Left, target, TimeSpan.FromMilliseconds(190));
            slide.EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn };
            slide.Completed += delegate { try { FinishCollapse(); } catch { _animating = false; } };
            if (_collapseSide == "top") BeginAnimation(TopProperty, slide);
            else BeginAnimation(LeftProperty, slide);
        }

        private void FinishCollapse()
        {
            BeginAnimation(LeftProperty, null);
            BeginAnimation(TopProperty, null);
            _collapsed = true;
            Hide();
            UpdateFpsWanted();

            Rect wa = GetWorkArea();
            if (_handleWin != null)
            {
                if (_collapseSide == "top")
                {
                    double hw = EdgeHandleWindow.TopW;
                    double hl = _collapseCenterX - hw / 2.0;
                    if (hl < wa.Left) hl = wa.Left;
                    if (hl + hw > wa.Right) hl = wa.Right - hw;
                    _handleWin.ShowAt(false, hl, wa.Top, _accent, true);
                }
                else
                {
                    double hw = EdgeHandleWindow.SideW, hh = EdgeHandleWindow.SideH;
                    double ht = _collapseCenterY - hh / 2.0;
                    if (ht < wa.Top) ht = wa.Top;
                    if (ht + hh > wa.Bottom) ht = wa.Bottom - hh;
                    double hl = _collapseSide == "left" ? wa.Left : wa.Right - hw;
                    _handleWin.ShowAt(_collapseSide == "right", hl, ht, _accent, false);
                }
            }

            _animating = false;
            _lastInside = DateTime.UtcNow;
            Native.TrimWorkingSet();
            if (_handleWin != null && _handleWin.IsMouseOver) Expand();

            _settings.Dock = _dockSide;
            SaveNowInBackground();
        }

        private void Expand()
        {
            if (!_collapsed || _closing) return;
            _animating = true;

            Rect wa = GetWorkArea();
            if (_handleWin != null) _handleWin.HideHandle();
            _collapsed = false;

            double pad = Pad;
            double w = PanelWidth;
            double h = PanelHeight();
            bool fromTop = _collapseSide == "top" || _topDocked;
            double visLeft, visTop;
            if (fromTop)
            {
                visLeft = _collapseCenterX - w / 2.0;
                if (visLeft < wa.Left) visLeft = wa.Left;
                if (visLeft + w > wa.Right) visLeft = wa.Right - w;
                visTop = wa.Top;
            }
            else
            {
                visLeft = _collapseSide == "left" ? wa.Left : wa.Right - w;
                visTop = _collapseCenterY - h / 2.0;
                if (visTop < wa.Top) visTop = wa.Top;
                if (visTop + h > wa.Bottom) visTop = wa.Bottom - h;
                _dockSide = _collapseSide == "left" ? "left" : "right";
            }

            double winW = ActualWidth > 0 ? ActualWidth : w + pad * 2.0;
            double winH = ActualHeight > 0 ? ActualHeight : h + pad * 2.0;
            double visWinLeft = visLeft - pad;
            double visWinTop = visTop - pad;
            double startLeft = visWinLeft, startTop = visWinTop;
            if (fromTop) startTop = wa.Top - winH;
            else if (_collapseSide == "left") startLeft = wa.Left - winW;
            else startLeft = wa.Right;

            Left = startLeft;
            Top = startTop;
            if (!IsVisible)
            {
                ShowActivated = false;
                Show();
            }
            UpdateLayout();

            _normalLeft = visLeft;
            _normalTop = visTop;
            Topmost = true;
            UpdateFpsWanted();
            _lastInside = DateTime.UtcNow;

            DoubleAnimation slide;
            if (fromTop) slide = new DoubleAnimation(startTop, visWinTop, TimeSpan.FromMilliseconds(210));
            else slide = new DoubleAnimation(startLeft, visWinLeft, TimeSpan.FromMilliseconds(210));
            slide.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            slide.Completed += delegate
            {
                BeginAnimation(LeftProperty, null);
                BeginAnimation(TopProperty, null);
                Left = visWinLeft;
                Top = visWinTop;
                _animating = false;
                _lastInside = DateTime.UtcNow;
                Native.TrimWorkingSet();
            };
            if (fromTop) BeginAnimation(TopProperty, slide);
            else BeginAnimation(LeftProperty, slide);
        }

        // ------------------------------------------------------------------ persistence

        private void SaveSoon()
        {
            if (_snapshotMode || _saveTimer == null) return;
            _saveTimer.Stop();
            _saveTimer.Start();
        }

        private void SaveNowInBackground()
        {
            if (_snapshotMode) return;
            if (!_collapsed && IsVisible)
            {
                double pad = Pad;
                _normalLeft = Left + pad;
                _normalTop = Top + pad;
            }
            _settings.Left = _normalLeft;
            _settings.Top = _normalTop;
            _settings.Dock = _dockSide;
            SettingsStore.Save(_settings);
        }

        private void SaveNow()
        {
            if (_snapshotMode) return;
            if (_saveTimer != null) _saveTimer.Stop();
            SaveNowInBackground();
        }

        // ------------------------------------------------------------------ snapshot (development helper)

        private void CaptureSnapshot()
        {
            if (string.IsNullOrEmpty(_snapshotPath)) return;
            _card.UpdateLayout();
            double cw = _card.ActualWidth, ch = _card.ActualHeight;
            const double scale = 2.0;
            int w = (int)Math.Round(cw * scale);
            int h = (int)Math.Round(ch * scale);
            RenderTargetBitmap rtb = new RenderTargetBitmap(w, h, 96.0 * scale, 96.0 * scale, PixelFormats.Pbgra32);
            VisualBrush vb = new VisualBrush(_card);
            vb.ViewboxUnits = BrushMappingMode.Absolute;
            vb.Viewbox = new Rect(Pad, Pad, cw, ch);
            vb.Stretch = Stretch.Fill;
            DrawingVisual dv = new DrawingVisual();
            using (DrawingContext dc = dv.RenderOpen())
            {
                LinearGradientBrush backdrop = new LinearGradientBrush();
                backdrop.StartPoint = new Point(0, 0);
                backdrop.EndPoint = new Point(1, 1);
                backdrop.GradientStops.Add(new GradientStop(Color.FromRgb(0x36, 0x3E, 0x4A), 0));
                backdrop.GradientStops.Add(new GradientStop(Color.FromRgb(0x10, 0x12, 0x17), 1));
                dc.DrawRectangle(backdrop, null, new Rect(0, 0, cw, ch));
                dc.DrawRectangle(vb, null, new Rect(0, 0, cw, ch));
            }
            rtb.Render(dv);
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));
            string dir = System.IO.Path.GetDirectoryName(_snapshotPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            using (FileStream fs = File.Create(_snapshotPath)) encoder.Save(fs);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (!_closing && !_snapshotMode) SaveNow();
            _closing = true;
            base.OnClosing(e);
        }

        private void OnClosed(object sender, EventArgs e)
        {
            _closing = true;
            if (_timer != null) _timer.Stop();
            if (_topTimer != null) _topTimer.Stop();
            if (_saveTimer != null) _saveTimer.Stop();
            if (_settingsWin != null)
            {
                SettingsWindow w = _settingsWin;
                _settingsWin = null;
                try { w.Close(); } catch { }
            }
            if (_engine != null)
            {
                _engine.Sampled -= OnSample;
                _engine.Dispose();
            }
            if (_tray != null)
            {
                _tray.Dispose();
                _tray = null;
            }
            if (_handleWin != null)
            {
                try { _handleWin.Close(); } catch { }
                _handleWin = null;
            }
            Application app = Application.Current;
            if (app != null)
            {
                try { app.Dispatcher.BeginInvoke(new Action(delegate { app.Shutdown(); })); } catch { }
            }
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetCursorPos(out System.Drawing.Point point);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WM_NCHITTEST = 0x0084;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_FRAMECHANGED = 0x0020;

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
    }
}