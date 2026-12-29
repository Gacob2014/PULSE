// PULSE · 轻量系统监控面板
// Copyright © 2026 Gacob2014. All rights reserved.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace PulseMonitor
{
    public static class Palette
    {
        // v2.1: tactical mode repaints the whole panel in shades of a single red, like a field watch.
        // v2.2: pure saturated red (#FF0000) with every derived shade keeping hue 0 / saturation 100%.
        public static bool Tactical = false;
        public static readonly Color TacticalAccentColor = Color.FromRgb(0xFF, 0x00, 0x00);

        private static readonly Color NormTextPrimary = Color.FromRgb(0xEC, 0xF0, 0xF2);
        private static readonly Color NormTextSecondary = Color.FromRgb(0xAF, 0xB9, 0xBE);
        private static readonly Color NormMuted = Color.FromRgb(0x79, 0x85, 0x8B);
        private static readonly Color NormTrack = Color.FromRgb(0x40, 0x4A, 0x4F);
        private static readonly Color NormStroke = Color.FromRgb(0x28, 0x2D, 0x30);
        private static readonly Color TactTextPrimary = Color.FromRgb(0xFF, 0x00, 0x00);
        private static readonly Color TactTextSecondary = Color.FromRgb(0xE6, 0x00, 0x00);
        private static readonly Color TactMuted = Color.FromRgb(0xA8, 0x00, 0x00);
        private static readonly Color TactTrack = Color.FromRgb(0x40, 0x00, 0x00);
        private static readonly Color TactStroke = Color.FromRgb(0x5C, 0x00, 0x00);

        public static Color TextPrimaryColor { get { return Tactical ? TactTextPrimary : NormTextPrimary; } }
        public static Color TextSecondaryColor { get { return Tactical ? TactTextSecondary : NormTextSecondary; } }
        public static Color MutedColor { get { return Tactical ? TactMuted : NormMuted; } }
        public static Color TrackColor { get { return Tactical ? TactTrack : NormTrack; } }
        public static Color StrokeColor { get { return Tactical ? TactStroke : NormStroke; } }

        private static readonly SolidColorBrush NormTextPrimaryBrush = Freeze(NormTextPrimary);
        private static readonly SolidColorBrush NormTextSecondaryBrush = Freeze(NormTextSecondary);
        private static readonly SolidColorBrush NormMutedBrush = Freeze(NormMuted);
        private static readonly SolidColorBrush NormMutedDimBrush = Freeze(Color.FromRgb(0x57, 0x62, 0x67));
        private static readonly SolidColorBrush NormTrackBrush = Freeze(NormTrack);
        private static readonly SolidColorBrush NormCardStrokeBrush = Freeze(Color.FromRgb(0x27, 0x2C, 0x2F));
        private static readonly SolidColorBrush NormIconIdleBrush = Freeze(Color.FromRgb(0x8A, 0x95, 0x9B));
        private static readonly SolidColorBrush NormSilverBrush = Freeze(Color.FromRgb(0xD3, 0xDB, 0xDF));
        private static readonly SolidColorBrush TactTextPrimaryBrush = Freeze(TactTextPrimary);
        private static readonly SolidColorBrush TactTextSecondaryBrush = Freeze(TactTextSecondary);
        private static readonly SolidColorBrush TactMutedBrush = Freeze(TactMuted);
        private static readonly SolidColorBrush TactMutedDimBrush = Freeze(Color.FromRgb(0x7A, 0x00, 0x00));
        private static readonly SolidColorBrush TactTrackBrush = Freeze(TactTrack);
        private static readonly SolidColorBrush TactCardStrokeBrush = Freeze(TactStroke);
        private static readonly SolidColorBrush TactIconIdleBrush = Freeze(Color.FromRgb(0xB8, 0x00, 0x00));
        private static readonly SolidColorBrush TactSilverBrush = Freeze(Color.FromRgb(0xFF, 0x00, 0x00));

        public static SolidColorBrush TextPrimary { get { return Tactical ? TactTextPrimaryBrush : NormTextPrimaryBrush; } }
        public static SolidColorBrush TextSecondary { get { return Tactical ? TactTextSecondaryBrush : NormTextSecondaryBrush; } }
        public static SolidColorBrush Muted { get { return Tactical ? TactMutedBrush : NormMutedBrush; } }
        public static SolidColorBrush MutedDim { get { return Tactical ? TactMutedDimBrush : NormMutedDimBrush; } }
        public static SolidColorBrush Track { get { return Tactical ? TactTrackBrush : NormTrackBrush; } }
        public static SolidColorBrush CardStroke { get { return Tactical ? TactCardStrokeBrush : NormCardStrokeBrush; } }
        public static SolidColorBrush IconIdle { get { return Tactical ? TactIconIdleBrush : NormIconIdleBrush; } }
        public static SolidColorBrush Silver { get { return Tactical ? TactSilverBrush : NormSilverBrush; } }

        /// <summary>Tints neutral greys used inside custom-drawn glyphs to pure red (hue 0, saturation 100%) in tactical mode.</summary>
        public static Color Mute(Color c)
        {
            if (!Tactical) return c;
            double lum = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255.0;
            double r = Math.Min(1.0, 0.22 + 0.86 * lum);
            return Color.FromRgb((byte)Math.Round(r * 255), 0, 0);
        }

        public static SolidColorBrush FreezeMuted(Color c)
        {
            return Freeze(Mute(c));
        }

        /// <summary>v2.3: fixed dial-base brightness; the whole base (ticks, track arc, memory slot wells) follows the module opacity.</summary>
        public static SolidColorBrush FreezeGauge(Color c, double opacity)
        {
            double o = Math.Max(0.0, Math.Min(1.0, opacity));
            Color m = Mute(c);
            byte a = (byte)Math.Round(255.0 * o);
            return Freeze(Color.FromArgb(a, m.R, m.G, m.B));
        }

        public static readonly FontFamily Latin = new FontFamily("Bahnschrift, Segoe UI");
        // v2: Agency FB gives the wordmark a harder, more angular gaming feel than Bahnschrift.
        public static readonly FontFamily BrandFont = new FontFamily("Agency FB, Bahnschrift SemiBold, Segoe UI");
        public static readonly FontFamily TextFont = new FontFamily("Microsoft YaHei UI, Segoe UI");

        public static SolidColorBrush Freeze(Color c)
        {
            SolidColorBrush b = new SolidColorBrush(c);
            b.Freeze();
            return b;
        }

        public static SolidColorBrush Freeze(Color c, byte alpha)
        {
            return Freeze(Color.FromArgb(alpha, c.R, c.G, c.B));
        }

        public static FormattedText Format(string text, double size, Brush brush, FontWeight weight, FontFamily family, double ppd)
        {
            Typeface face = new Typeface(family, FontStyles.Normal, weight, FontStretches.Normal);
            return new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, size, brush, ppd);
        }

        public static double Ppi(Visual v)
        {
            return VisualTreeHelper.GetDpi(v).PixelsPerDip;
        }

        public static Point OnCircle(Point c, double r, double angleDegrees)
        {
            double a = angleDegrees * Math.PI / 180.0;
            return new Point(c.X + r * Math.Cos(a), c.Y + r * Math.Sin(a));
        }

        public static Geometry ArcGeometry(Point center, double radius, double startAngle, double sweepAngle)
        {
            double sweep = sweepAngle;
            if (sweep > 359.9) sweep = 359.9;
            Point start = OnCircle(center, radius, startAngle);
            Point end = OnCircle(center, radius, startAngle + sweep);
            StreamGeometry g = new StreamGeometry();
            using (StreamGeometryContext ctx = g.Open())
            {
                ctx.BeginFigure(start, false, false);
                ctx.ArcTo(end, new Size(radius, radius), 0, sweep > 180.0, SweepDirection.Clockwise, true, false);
            }
            g.Freeze();
            return g;
        }
    }

    public static class Icons
    {
        public static readonly Geometry Pin = Load("M 5.2,1.8 L 10.8,1.8 L 10.1,5.6 L 13.2,7.8 L 13.2,9.2 L 8.7,9.2 L 8.7,14.2 L 7.3,14.2 L 7.3,9.2 L 2.8,9.2 L 2.8,7.8 L 5.9,5.6 Z");
        // v2.1: slim outline thumbtack drawn needle-down; the button rotates it horizontal (off) or 45 degrees (on).
        public static readonly Geometry PinOutline = Load("M 8,1.2 C 5.3,1.2 3.2,3.3 3.2,6.0 C 3.2,7.8 4.2,9.3 5.6,10.1 L 5.6,11.4 L 2.8,11.4 L 2.8,12.6 L 7.4,12.6 L 7.4,14.6 L 8.6,14.6 L 8.6,12.6 L 13.2,12.6 L 13.2,11.4 L 10.4,11.4 L 10.4,10.1 C 11.8,9.3 12.8,7.8 12.8,6.0 C 12.8,3.3 10.7,1.2 8,1.2 Z");
        public static readonly Geometry Eye = Load("M 1.4,8 C 3.3,4.8 5.4,3.4 8,3.4 C 10.6,3.4 12.7,4.8 14.6,8 C 12.7,11.2 10.6,12.6 8,12.6 C 5.4,12.6 3.3,11.2 1.4,8 Z M 5.8,8 A 2.2,2.2 0 1 0 10.2,8 A 2.2,2.2 0 1 0 5.8,8 Z");
        public static readonly Geometry EyeOff = Load("M 1.6,8 C 3.4,4.9 5.5,3.6 8,3.6 C 10.5,3.6 12.6,4.9 14.4,8 C 12.6,11.1 10.5,12.4 8,12.4 C 5.5,12.4 3.4,11.1 1.6,8 Z M 6.1,8 A 1.9,1.9 0 1 0 9.9,8 A 1.9,1.9 0 1 0 6.1,8 Z M 2.6,2.6 L 13.4,13.4");
        public static readonly Geometry Sliders = Load("M 2.8,4.2 L 13.2,4.2 M 2.8,8 L 13.2,8 M 2.8,11.8 L 13.2,11.8 M 5.6,2.4 L 5.6,6 M 10.2,6.2 L 10.2,9.8 M 6.8,10 L 6.8,13.6");
        public static readonly Geometry Thermometer = Load("M 8,1.7 A 2.1,2.1 0 0 1 10.1,3.8 L 10.1,8.9 A 3.1,3.1 0 1 1 5.9,8.9 L 5.9,3.8 A 2.1,2.1 0 0 1 8,1.7 Z M 8,5.4 L 8,11.2 M 8,12.25 A 0.35,0.35 0 1 1 8,11.55 A 0.35,0.35 0 1 1 8,12.25");
        public static readonly Geometry Wind = Load("M 2,5.8 L 8.8,5.8 A 2,2 0 1 0 6.8,3.8 M 2,8.2 L 12.2,8.2 A 2,2 0 1 1 10.2,10.2 M 2,10.6 L 6.4,10.6");
        public static readonly Geometry Minimize = Load("M 3.5,8 L 12.5,8");
        public static readonly Geometry Close = Load("M 4,4 L 12,12 M 12,4 L 4,12");

        private static Geometry Load(string data)
        {
            Geometry g = Geometry.Parse(data);
            g.Freeze();
            return g;
        }
    }

    public class BrandMark : FrameworkElement
    {
        public static readonly DependencyProperty AccentBrushProperty = DependencyProperty.Register(
            "AccentBrush", typeof(Brush), typeof(BrandMark),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush AccentBrush
        {
            get { return (Brush)GetValue(AccentBrushProperty); }
            set { SetValue(AccentBrushProperty, value); }
        }

        public BrandMark()
        {
            Width = 20;
            Height = 20;
            IsHitTestVisible = false;
            SetResourceReference(AccentBrushProperty, "AccentBrush");
        }

        // v2: a compact instrument dial (arc + needle) replaces the old triple-slash mark.
        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;
            SolidColorBrush accentBrush = AccentBrush as SolidColorBrush;
            if (accentBrush == null) accentBrush = Palette.TextPrimary;
            Color accent = accentBrush.Color;

            Point center = new Point(w / 2.0, h / 2.0 + 0.6);
            double radius = Math.Min(w, h) / 2.0 - 2.2;
            const double start = 140.0;
            const double sweep = 260.0;
            const double valueSweep = 168.0;

            Pen track = new Pen(Palette.FreezeMuted(Color.FromRgb(0x42, 0x4C, 0x51)), 1.55);
            track.StartLineCap = PenLineCap.Round; track.EndLineCap = PenLineCap.Round;
            dc.DrawGeometry(null, track, Palette.ArcGeometry(center, radius, start, sweep));

            Pen arc = new Pen(accentBrush, 1.75);
            arc.StartLineCap = PenLineCap.Round; arc.EndLineCap = PenLineCap.Round;
            Geometry valueArc = Palette.ArcGeometry(center, radius, start, valueSweep);
            dc.DrawGeometry(null, new Pen(Palette.Freeze(accent, 0x44), 4.2), valueArc);
            dc.DrawGeometry(null, arc, valueArc);

            double needleAngle = start + valueSweep;
            Point from = Palette.OnCircle(center, radius * 0.18, needleAngle + 180.0);
            Point to = Palette.OnCircle(center, radius * 0.72, needleAngle);
            Pen needle = new Pen(Palette.FreezeMuted(Color.FromRgb(0xF2, 0xF6, 0xF8)), 1.7);
            needle.StartLineCap = PenLineCap.Round; needle.EndLineCap = PenLineCap.Round;
            dc.DrawLine(needle, from, to);
            dc.DrawEllipse(accentBrush, new Pen(Palette.Freeze(Color.FromRgb(0x10, 0x13, 0x15)), 1.0), center, 1.85, 1.85);
        }
    }

    public class RingGauge : FrameworkElement
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value", typeof(double), typeof(RingGauge), new PropertyMetadata(0.0, OnValueChanged));

        private static readonly DependencyProperty DisplayValueProperty = DependencyProperty.Register(
            "DisplayValue", typeof(double), typeof(RingGauge),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty AccentBrushProperty = DependencyProperty.Register(
            "AccentBrush", typeof(Brush), typeof(RingGauge),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(
            "Caption", typeof(string), typeof(RingGauge),
            new FrameworkPropertyMetadata("LOAD", FrameworkPropertyMetadataOptions.AffectsRender));

        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public Brush AccentBrush
        {
            get { return (Brush)GetValue(AccentBrushProperty); }
            set { SetValue(AccentBrushProperty, value); }
        }

        public string Caption
        {
            get { return (string)GetValue(CaptionProperty); }
            set { SetValue(CaptionProperty, value); }
        }

        private double _baseOpacity = 1.0;
        public double BaseOpacity
        {
            get { return _baseOpacity; }
            set
            {
                double v = Math.Max(0.0, Math.Min(1.0, value));
                if (Math.Abs(v - _baseOpacity) < 0.001) return;
                _baseOpacity = v;
                InvalidateVisual();
            }
        }

        public RingGauge()
        {
            Width = 94;
            Height = 94;
            IsHitTestVisible = false;
            SetResourceReference(AccentBrushProperty, "AccentBrush");
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            RingGauge ring = (RingGauge)d;
            double target = (double)e.NewValue;
            if (double.IsNaN(target)) target = 0;
            if (target < 0) target = 0;
            if (target > 100) target = 100;
            double from = (double)ring.GetValue(DisplayValueProperty);
            // Gauges snap to each fresh sample instead of running a 60 fps tween: the panel
// stays at well under 1% of one core while the reading is still only 1 s old.
            if (Math.Abs(from - target) < 0.01) return;
            ring.SetValue(DisplayValueProperty, target);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w < 24 || h < 24) return;

            double ppd = Palette.Ppi(this);
            SolidColorBrush accentBrush = AccentBrush as SolidColorBrush;
            Color accent = accentBrush != null ? accentBrush.Color : Color.FromRgb(0x44, 0xD6, 0x2C);

            Point center = new Point(w / 2.0, h / 2.0 - 1.0);
            double thickness = 5.8;
            double radius = Math.Min(w, h) / 2.0 - 10.0;
            const double start = 135.0, sweep = 270.0;

            // Tick ring (v2.3: fixed brightness, opacity follows the module-card opacity; v2.5: slightly brighter, still dimmer than the grey icons)
            Pen tickPen = new Pen(Palette.FreezeGauge(Color.FromRgb(0x5A, 0x66, 0x6D), _baseOpacity), 1.1);
            tickPen.StartLineCap = PenLineCap.Round; tickPen.EndLineCap = PenLineCap.Round;
            Pen tickMinorPen = new Pen(Palette.FreezeGauge(Color.FromRgb(0x48, 0x53, 0x59), _baseOpacity), 1.0);
            tickMinorPen.StartLineCap = PenLineCap.Round; tickMinorPen.EndLineCap = PenLineCap.Round;
            for (int i = 0; i <= 24; i++)
            {
                double angle = start + sweep * i / 24.0;
                bool major = i % 6 == 0;
                Point a = Palette.OnCircle(center, radius + 6.2, angle);
                Point b = Palette.OnCircle(center, radius + (major ? 9.0 : 8.0), angle);
                dc.DrawLine(major ? tickPen : tickMinorPen, a, b);
            }

            // Track arc
            Pen trackPen = new Pen(Palette.FreezeGauge(Palette.TrackColor, _baseOpacity), thickness);
            trackPen.StartLineCap = PenLineCap.Round; trackPen.EndLineCap = PenLineCap.Round;
            dc.DrawGeometry(null, trackPen, Palette.ArcGeometry(center, radius, start, sweep));

            double shown = (double)GetValue(DisplayValueProperty);
            if (shown < 0) shown = 0;
            if (shown > 100) shown = 100;
            double valueSweep = sweep * shown / 100.0;

            if (valueSweep > 0.4)
            {
                Geometry arc = Palette.ArcGeometry(center, radius, start, valueSweep);
                Pen glow = new Pen(Palette.Freeze(accent, 0x2C), thickness + 5.0);
                glow.StartLineCap = PenLineCap.Round; glow.EndLineCap = PenLineCap.Round;
                dc.DrawGeometry(null, glow, arc);

                Pen main = new Pen(accentBrush ?? Palette.Track, thickness);
                main.StartLineCap = PenLineCap.Round; main.EndLineCap = PenLineCap.Round;
                dc.DrawGeometry(null, main, arc);

                Point tip = Palette.OnCircle(center, radius, start + valueSweep);
                dc.DrawEllipse(Palette.Freeze(Theme.Lighten(accent, 0.45)), null, tip, 2.0, 2.0);
            }

            // Center number
            int rounded = (int)Math.Round(shown);
            if (rounded < 0) rounded = 0;
            if (rounded > 100) rounded = 100;
            FormattedText number = Palette.Format(rounded.ToString(CultureInfo.InvariantCulture), 26.0, Palette.TextPrimary, FontWeights.SemiBold, Palette.Latin, ppd);
            FormattedText unit = Palette.Format("%", 10.5, Palette.TextSecondary, FontWeights.SemiBold, Palette.Latin, ppd);
            double totalWidth = number.Width + 1.5 + unit.Width;
            double startX = center.X - totalWidth / 2.0 - 1.0;
            double numberY = center.Y - number.Height / 2.0 - 4.0;
            dc.DrawText(number, new Point(startX, numberY));
            double unitY = numberY + number.Baseline - unit.Baseline;
            dc.DrawText(unit, new Point(startX + number.Width + 1.5, unitY));

            string caption = (Caption ?? "").Trim();
            if (caption.Length > 0)
            {
                Brush capBrush = Palette.FreezeMuted(Color.FromRgb(0x8C, 0x99, 0x9F));
                double capY = center.Y + 11.6;
                double capSize = 7.45;
                // available width is the ring's inner chord at the caption's height, not the ring diameter.
                double innerR = radius - thickness * 0.5 - 1.5;
                double singleDy = 11.6 + capSize * 0.36;
                double chordSingle = 2.0 * Math.Sqrt(Math.Max(1.0, innerR * innerR - singleDy * singleDy));
                double maxCapWidth = Math.Min(radius * 1.95, chordSingle);
                FormattedText cap = Palette.Format(caption, capSize, capBrush, FontWeights.SemiBold, Palette.Latin, ppd);
                if (cap.Width > maxCapWidth && cap.Width > 0)
                {
                    // v2.1: split long model names onto two lines instead of clipping them,
                    // keeping each line inside the chord width of the ring at that line's height.
                    string line1, line2;
                    SplitCaption(caption, out line1, out line2);
                    double size1 = FitLineSize(line1, capSize, center, capY, radius, capBrush, ppd);
                    double size2 = 0;
                    if (line2.Length > 0)
                        size2 = FitLineSize(line2, capSize, center, capY + 8.9, radius, capBrush, ppd);
                    double both = Math.Min(size1, line2.Length > 0 ? size2 : size1);
                    double useSize = Math.Max(5.0, Math.Min(capSize, both));
                    FormattedText f1 = Palette.Format(line1, useSize, capBrush, FontWeights.SemiBold, Palette.Latin, ppd);
                    dc.DrawText(f1, new Point(center.X - f1.Width / 2.0, capY));
                    if (line2.Length > 0)
                    {
                        FormattedText f2 = Palette.Format(line2, useSize, capBrush, FontWeights.SemiBold, Palette.Latin, ppd);
                        dc.DrawText(f2, new Point(center.X - f2.Width / 2.0, capY + useSize * 1.12 + 1.0));
                    }
                }
                else
                {
                    dc.DrawText(cap, new Point(center.X - cap.Width / 2.0, capY));
                }
            }
        }

        private static void SplitCaption(string caption, out string line1, out string line2)
        {
            line1 = caption;
            line2 = "";
            string[] words = caption.Split(new char[] { ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length >= 2)
            {
                // Split near the middle on a word boundary, preferring a space.
                string flat = string.Join(" ", words);
                int best = -1;
                double bestDiff = double.MaxValue;
                int idx = 0;
                for (int i = 0; i < words.Length - 1; i++)
                {
                    idx += words[i].Length;
                    double diff = Math.Abs(idx - flat.Length / 2.0);
                    if (diff < bestDiff) { bestDiff = diff; best = idx; }
                    idx += 1;
                }
                if (best > 0 && best < flat.Length)
                {
                    line1 = flat.Substring(0, best).Trim();
                    line2 = flat.Substring(best).Trim();
                    if (line1.Length > 0 && line2.Length > 0) return;
                }
            }
            int cut = (caption.Length + 1) / 2;
            line1 = caption.Substring(0, cut).Trim();
            line2 = caption.Substring(cut).Trim();
        }

        private static double FitLineSize(string text, double preferred, Point center, double lineY, double radius, Brush brush, double ppd)
        {
            // text top is lineY, glyphs run ~0.72em tall; make sure the line sits inside the ring's inner circle.
            double innerR = radius - 5.0;
            double dy = (lineY + preferred * 0.36) - center.Y;
            double chord = 2.0 * Math.Sqrt(Math.Max(1.0, innerR * innerR - dy * dy));
            if (chord > radius * 1.9) chord = radius * 1.9;
            FormattedText probe = Palette.Format(text, preferred, brush, FontWeights.SemiBold, Palette.Latin, ppd);
            if (probe.Width <= chord || probe.Width <= 0) return preferred;
            return Math.Max(4.6, preferred * chord / probe.Width);
        }
    }

    public class SegmentedBar : FrameworkElement
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value", typeof(double), typeof(SegmentedBar),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty AccentBrushProperty = DependencyProperty.Register(
            "AccentBrush", typeof(Brush), typeof(SegmentedBar),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        // v2.4: configurable cell geometry so the same bar can render chunky "energy cells" in the top-docked bar.
        public static readonly DependencyProperty SegmentCountProperty = DependencyProperty.Register(
            "SegmentCount", typeof(int), typeof(SegmentedBar),
            new FrameworkPropertyMetadata(24, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty GapProperty = DependencyProperty.Register(
            "Gap", typeof(double), typeof(SegmentedBar),
            new FrameworkPropertyMetadata(2.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty CellHeightProperty = DependencyProperty.Register(
            "CellHeight", typeof(double), typeof(SegmentedBar),
            new FrameworkPropertyMetadata(3.2, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty CellRadiusProperty = DependencyProperty.Register(
            "CellRadius", typeof(double), typeof(SegmentedBar),
            new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public int SegmentCount
        {
            get { return (int)GetValue(SegmentCountProperty); }
            set { SetValue(SegmentCountProperty, value); }
        }

        public double Gap
        {
            get { return (double)GetValue(GapProperty); }
            set { SetValue(GapProperty, value); }
        }

        public double CellHeight
        {
            get { return (double)GetValue(CellHeightProperty); }
            set { SetValue(CellHeightProperty, value); }
        }

        public double CellRadius
        {
            get { return (double)GetValue(CellRadiusProperty); }
            set { SetValue(CellRadiusProperty, value); }
        }

        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public Brush AccentBrush
        {
            get { return (Brush)GetValue(AccentBrushProperty); }
            set { SetValue(AccentBrushProperty, value); }
        }

        private double _baseOpacity = 1.0;
        public double BaseOpacity
        {
            get { return _baseOpacity; }
            set
            {
                double v = Math.Max(0.0, Math.Min(1.0, value));
                if (Math.Abs(v - _baseOpacity) < 0.001) return;
                _baseOpacity = v;
                InvalidateVisual();
            }
        }

        public SegmentedBar()
        {
            Height = 5;
            IsHitTestVisible = false;
            SetResourceReference(AccentBrushProperty, "AccentBrush");
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w < 10 || h <= 0) return;

            int count = Math.Max(1, SegmentCount);
            double gap = Gap;
            double cellH = Math.Max(1.0, Math.Min(h, CellHeight));
            double segW = (w - gap * (count - 1)) / count;
            if (segW <= 0.4) return;

            double value = Value;
            if (double.IsNaN(value)) value = 0;
            if (value < 0) value = 0;
            if (value > 100) value = 100;
            double filled = value / 100.0 * count;
            Brush accent = AccentBrush ?? Palette.TextPrimary;
            // v2.3: fixed brightness; unfilled slots ("wells") follow the module opacity.
            Brush emptySlot = Palette.FreezeGauge(Palette.TrackColor, _baseOpacity);
            double y = (h - cellH) / 2.0;
            double rad = CellRadius;

            for (int i = 0; i < count; i++)
            {
                Rect r = new Rect(i * (segW + gap), y, segW, cellH);
                if (i < (int)Math.Floor(filled))
                {
                    dc.PushOpacity(0.45 + 0.55 * (i + 1.0) / count);
                    dc.DrawRoundedRectangle(accent, null, r, rad, rad);
                    dc.Pop();
                }
                else if (i == (int)Math.Floor(filled) && filled - i > 0.03)
                {
                    dc.PushOpacity(0.45 + 0.55 * (i + 1.0) / count);
                    dc.DrawRoundedRectangle(accent, null, r, rad, rad);
                    dc.Pop();
                    double restX = r.X + r.Width * (filled - i);
                    Rect cover = new Rect(restX, y, r.Right - restX, cellH);
                    dc.DrawRoundedRectangle(emptySlot, null, cover, Math.Max(0.5, rad * 0.6), Math.Max(0.5, rad * 0.6));
                }
                else
                {
                    dc.DrawRoundedRectangle(emptySlot, null, r, rad, rad);
                }
            }
        }
    }

    public class HistoryGraph : FrameworkElement
    {
        private const int Capacity = 60;
        private readonly float[] _cpu = new float[Capacity];
        private readonly float[] _gpu = new float[Capacity];
        private int _count;
        private bool _showCpu = true;
        private bool _showGpu = true;
        private double _baseOpacity = 1.0;

        // v2.6: the three horizontal guide lines are thinner and fade together with the module-card opacity.
        public double BaseOpacity
        {
            get { return _baseOpacity; }
            set
            {
                double v = Math.Max(0.0, Math.Min(1.0, value));
                if (Math.Abs(v - _baseOpacity) < 0.001) return;
                _baseOpacity = v;
                InvalidateVisual();
            }
        }

        public void Configure(bool showCpu, bool showGpu)
        {
            if (_showCpu == showCpu && _showGpu == showGpu) return;
            _showCpu = showCpu;
            _showGpu = showGpu;
            InvalidateVisual();
        }

        public static readonly DependencyProperty AccentBrushProperty = DependencyProperty.Register(
            "AccentBrush", typeof(Brush), typeof(HistoryGraph),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty GpuBrushProperty = DependencyProperty.Register(
            "GpuBrush", typeof(Brush), typeof(HistoryGraph),
            new FrameworkPropertyMetadata(Palette.Silver, FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush AccentBrush
        {
            get { return (Brush)GetValue(AccentBrushProperty); }
            set { SetValue(AccentBrushProperty, value); }
        }

        public HistoryGraph()
        {
            Height = 30;
            ClipToBounds = true;
            IsHitTestVisible = false;
            SetResourceReference(AccentBrushProperty, "AccentBrush");
        }

        public void Push(double cpu, double gpu)
        {
            Array.Copy(_cpu, 1, _cpu, 0, Capacity - 1);
            Array.Copy(_gpu, 1, _gpu, 0, Capacity - 1);
            _cpu[Capacity - 1] = Clamp(cpu);
            _gpu[Capacity - 1] = Clamp(gpu);
            _count = Math.Min(_count + 1, Capacity);
            InvalidateVisual();
        }

        public void Clear()
        {
            Array.Clear(_cpu, 0, Capacity);
            Array.Clear(_gpu, 0, Capacity);
            _count = 0;
            InvalidateVisual();
        }

        private static float Clamp(double v)
        {
            if (double.IsNaN(v)) return 0f;
            if (v < 0) return 0f;
            if (v > 100) return 100f;
            return (float)v;
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w < 10 || h < 6) return;

            // v1.00: guide lines use the same base tone as the dial tracks / memory wells so they stay readable.
            Pen gridPen = new Pen(Palette.FreezeGauge(Palette.TrackColor, _baseOpacity), 0.85);
            dc.DrawLine(gridPen, new Point(0, 1), new Point(w, 1));
            dc.DrawLine(gridPen, new Point(0, h * 0.5), new Point(w, h * 0.5));
            dc.DrawLine(gridPen, new Point(0, h - 1), new Point(w, h - 1));

            double x0 = 2.5;
            double step = (w - 5.0) / (Capacity - 1);
            double top = 2.0;
            double bottom = h - 2.0;
            double span = bottom - top;
            if (span < 2) span = 2;

            SolidColorBrush accentBrush = AccentBrush as SolidColorBrush;
            Color accent = accentBrush != null ? accentBrush.Color : Color.FromRgb(0x44, 0xD6, 0x2C);

            // Only measured samples are drawn; the window fills from the right as data arrives.
            int count = _count;
            if (count < 1) return;
            int start = Capacity - count;
            double lastX = x0 + (Capacity - 1) * step;

            if (count == 1)
            {
                if (_showCpu)
                {
                    double onlyY = bottom - (span * _cpu[Capacity - 1] / 100.0);
                    dc.DrawEllipse(Palette.Freeze(accent), null, new Point(lastX, onlyY), 2.6, 2.6);
                }
                if (_showGpu)
                {
                    double gpuOnlyY = bottom - (span * _gpu[Capacity - 1] / 100.0);
                    dc.DrawEllipse(Palette.Silver, null, new Point(lastX - 5.0, gpuOnlyY), 1.8, 1.8);
                }
                return;
            }

            if (_showCpu)
            {
                // CPU area fill
                StreamGeometry area = new StreamGeometry();
                using (StreamGeometryContext ctx = area.Open())
                {
                    ctx.BeginFigure(new Point(x0 + start * step, bottom), true, true);
                    for (int i = start; i < Capacity; i++)
                        ctx.LineTo(new Point(x0 + i * step, bottom - (span * _cpu[i] / 100.0)), true, false);
                    ctx.LineTo(new Point(lastX, bottom), true, false);
                }
                area.Freeze();

                LinearGradientBrush fill = new LinearGradientBrush();
                fill.StartPoint = new Point(0, 0);
                fill.EndPoint = new Point(0, 1);
                fill.GradientStops.Add(new GradientStop(Color.FromArgb(0x3C, accent.R, accent.G, accent.B), 0.0));
                fill.GradientStops.Add(new GradientStop(Color.FromArgb(0x05, accent.R, accent.G, accent.B), 1.0));
                fill.Freeze();
                dc.DrawGeometry(fill, null, area);
            }

            if (_showGpu)
            {
                // GPU line
                StreamGeometry gpuGeo = BuildLine(x0, step, top, span, _gpu, start);
                Pen gpuPen = new Pen((Brush)GetValue(GpuBrushProperty), 1.15);
                gpuPen.LineJoin = PenLineJoin.Round;
                dc.DrawGeometry(null, gpuPen, gpuGeo);
            }

            if (_showCpu)
            {
                // CPU glow + line
                StreamGeometry cpuGeo = BuildLine(x0, step, top, span, _cpu, start);
                Pen glow = new Pen(Palette.Freeze(accent, 0x2E), 4.5);
                glow.LineJoin = PenLineJoin.Round;
                dc.DrawGeometry(null, glow, cpuGeo);
                Pen cpuPen = new Pen(accentBrush != null ? (Brush)accentBrush : Palette.TextPrimary, 1.45);
                cpuPen.LineJoin = PenLineJoin.Round;
                dc.DrawGeometry(null, cpuPen, cpuGeo);

                double cpuLastY = bottom - (span * _cpu[Capacity - 1] / 100.0);
                dc.DrawEllipse(Palette.FreezeMuted(Color.FromRgb(0x0F, 0x12, 0x13)), null, new Point(lastX, cpuLastY), 3.2, 3.2);
                dc.DrawEllipse(Palette.Freeze(accent), null, new Point(lastX, cpuLastY), 2.0, 2.0);
            }
            if (_showGpu)
            {
                double gpuLastY = bottom - (span * _gpu[Capacity - 1] / 100.0);
                dc.DrawEllipse(Palette.FreezeMuted(Color.FromRgb(0x0F, 0x12, 0x13)), null, new Point(lastX, gpuLastY), 2.6, 2.6);
                dc.DrawEllipse(Palette.Silver, null, new Point(lastX, gpuLastY), 1.6, 1.6);
            }
        }

        private static StreamGeometry BuildLine(double x0, double step, double top, double span, float[] values, int start)
        {
            StreamGeometry geo = new StreamGeometry();
            using (StreamGeometryContext ctx = geo.Open())
            {
                ctx.BeginFigure(new Point(x0 + start * step, top + span - span * values[start] / 100.0), false, false);
                for (int i = start + 1; i < Capacity; i++)
                    ctx.LineTo(new Point(x0 + i * step, top + span - span * values[i] / 100.0), true, false);
            }
            geo.Freeze();
            return geo;
        }
    }

    public class BatteryIcon : FrameworkElement
    {
        public static readonly DependencyProperty LevelProperty = DependencyProperty.Register(
            "Level", typeof(int), typeof(BatteryIcon),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty AcOnlineProperty = DependencyProperty.Register(
            "AcOnline", typeof(bool), typeof(BatteryIcon),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty AccentBrushProperty = DependencyProperty.Register(
            "AccentBrush", typeof(Brush), typeof(BatteryIcon),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public int Level
        {
            get { return (int)GetValue(LevelProperty); }
            set { SetValue(LevelProperty, value); }
        }

        public bool AcOnline
        {
            get { return (bool)GetValue(AcOnlineProperty); }
            set { SetValue(AcOnlineProperty, value); }
        }

        public BatteryIcon()
        {
            Width = 22;
            Height = 11;
            IsHitTestVisible = false;
            SetResourceReference(AccentBrushProperty, "AccentBrush");
        }

        protected override void OnRender(DrawingContext dc)
        {
            Pen outline = new Pen(Palette.IconIdle, 1.15);
            dc.DrawRoundedRectangle(null, outline, new Rect(0.8, 1.4, 17.0, 8.2), 2.2, 2.2);
            dc.DrawRoundedRectangle(Palette.IconIdle, null, new Rect(18.6, 3.8, 2.2, 3.6), 1.0, 1.0);

            int level = Level;
            if (level < 0) level = 0;
            if (level > 100) level = 100;
            double innerW = 14.2 * level / 100.0;
            if (innerW < 0.8 && level > 0) innerW = 0.8;
            if (innerW <= 0) return;

            SolidColorBrush accentBrush = GetValue(AccentBrushProperty) as SolidColorBrush;
            Color accent = accentBrush != null ? accentBrush.Color : Color.FromRgb(0x44, 0xD6, 0x2C);
            Color fillColor = level <= 20 ? Color.FromRgb(0xFF, 0x6A, 0x46) : (AcOnline ? accent : Color.FromRgb(0xC8, 0xD0, 0xD4));
            dc.DrawRoundedRectangle(Palette.Freeze(fillColor), null, new Rect(2.6, 3.2, innerW, 4.6), 1.0, 1.0);
        }
    }

    public class MiniSwitch : FrameworkElement
    {
        public static readonly DependencyProperty OnProperty = DependencyProperty.Register(
            "On", typeof(bool), typeof(MiniSwitch),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty OnBrushProperty = DependencyProperty.Register(
            "OnBrush", typeof(Brush), typeof(MiniSwitch),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public bool On
        {
            get { return (bool)GetValue(OnProperty); }
            set { SetValue(OnProperty, value); }
        }

        public MiniSwitch()
        {
            Width = 24;
            Height = 13;
            IsHitTestVisible = false;
            SetResourceReference(OnBrushProperty, "AccentBrush");
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w < 10 || h < 6) return;
            bool on = On;
            Brush onBrush = GetValue(OnBrushProperty) as Brush;
            Brush track = on ? (onBrush != null ? onBrush : Palette.TextPrimary) : Palette.Freeze(Color.FromRgb(0x30, 0x36, 0x39));
            dc.DrawRoundedRectangle(track, null, new Rect(0, 0, w, h), h / 2.0, h / 2.0);
            double r = h / 2.0 - 2.1;
            double x = on ? w - 2.1 - r : 2.1 + r;
            Brush knob = on ? Palette.Freeze(Color.FromRgb(0x0B, 0x11, 0x0A)) : Palette.Freeze(Color.FromRgb(0xAB, 0xB4, 0xB9));
            dc.DrawEllipse(knob, null, new Point(x, h / 2.0), r, r);
        }
    }

    public class TogglePill : Border
    {
        private readonly MiniSwitch _switch = new MiniSwitch();
        private readonly TextBlock _label;
        private Path _icon;
        private bool _on;
        private bool _hover;

        public event Action<bool> Changed;

        public bool IsOn
        {
            get { return _on; }
            set
            {
                bool next = value;
                if (_on == next) return;
                _on = next;
                _switch.On = _on;
                UpdateVisual();
                Action<bool> handler = Changed;
                if (handler != null) handler(_on);
            }
        }

        public void SetOnSilently(bool value)
        {
            _on = value;
            _switch.On = _on;
            UpdateVisual();
        }

        public TogglePill(string text, Geometry iconData, double width, string tooltip)
        {
            Width = width;
            Height = 30;
            CornerRadius = new CornerRadius(8);
            BorderThickness = new Thickness(1);
            Padding = new Thickness(8, 0, 5, 0);
            Cursor = Cursors.Hand;
            Focusable = false;
            SnapsToDevicePixels = true;
            if (!string.IsNullOrEmpty(tooltip)) ToolTipService.SetToolTip(this, tooltip);

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _icon = new Path();
            _icon.Data = iconData;
            _icon.Width = 13;
            _icon.Height = 13;
            _icon.Stretch = Stretch.Uniform;
            _icon.StrokeThickness = 1.3;
            _icon.StrokeStartLineCap = PenLineCap.Round;
            _icon.StrokeEndLineCap = PenLineCap.Round;
            _icon.StrokeLineJoin = PenLineJoin.Round;
            _icon.Fill = Brushes.Transparent;
            _icon.VerticalAlignment = VerticalAlignment.Center;
            _icon.HorizontalAlignment = HorizontalAlignment.Left;
            _icon.Margin = new Thickness(0, 0, 5, 0);
            _icon.IsHitTestVisible = false;
            Grid.SetColumn(_icon, 0);
            grid.Children.Add(_icon);

            _label = new TextBlock();
            _label.Text = text;
            _label.FontFamily = Palette.TextFont;
            _label.FontSize = 11;
            _label.FontWeight = FontWeights.Medium;
            _label.VerticalAlignment = VerticalAlignment.Center;
            _label.Margin = new Thickness(0, 0, 4, 0);
            _label.IsHitTestVisible = false;
            Grid.SetColumn(_label, 1);
            grid.Children.Add(_label);

            _switch.VerticalAlignment = VerticalAlignment.Center;
            _switch.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(_switch, 2);
            grid.Children.Add(_switch);

            Child = grid;
            MouseEnter += delegate { _hover = true; UpdateVisual(); };
            MouseLeave += delegate { _hover = false; UpdateVisual(); };
            MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton == MouseButton.Left) IsOn = !IsOn;
            };
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            bool on = _on;
            if (on)
            {
                SetResourceReference(BackgroundProperty, "AccentSoftBrush");
                SetResourceReference(BorderBrushProperty, "AccentBorderBrush");
                _icon.SetResourceReference(Shape.StrokeProperty, "AccentBrush");
                _label.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
            }
            else
            {
                Background = Palette.Freeze(_hover ? Color.FromRgb(0x1E, 0x24, 0x27) : Color.FromRgb(0x12, 0x15, 0x17));
                BorderBrush = Palette.Freeze(_hover ? Color.FromRgb(0x3A, 0x44, 0x48) : Color.FromRgb(0x29, 0x30, 0x34));
                _icon.Stroke = _hover ? Palette.Silver : Palette.IconIdle;
                _label.Foreground = _hover ? Palette.TextPrimary : Palette.TextSecondary;
            }
        }
    }

    /// <summary>v2: compact toggle used in the settings dialog's monitor-selection grid.</summary>
    public class ToggleChip : Border
    {
        private readonly MiniSwitch _switch = new MiniSwitch();
        private readonly TextBlock _label;
        private bool _on;
        private bool _hover;

        public event Action<bool> Changed;

        public bool IsOn
        {
            get { return _on; }
            set
            {
                if (_on == value) return;
                _on = value;
                _switch.On = _on;
                UpdateVisual();
                Action<bool> handler = Changed;
                if (handler != null) handler(_on);
            }
        }

        public void SetOnSilently(bool value)
        {
            _on = value;
            _switch.On = _on;
            UpdateVisual();
        }

        public ToggleChip(string text, string tooltip, Action<bool> changed)
        {
            // v2.2: compact chip so four columns fit in the slimmer settings panel.
            Height = 28;
            CornerRadius = new CornerRadius(7);
            BorderThickness = new Thickness(1);
            Padding = new Thickness(8, 0, 5, 0);
            Cursor = Cursors.Hand;
            Focusable = false;
            SnapsToDevicePixels = true;
            if (!string.IsNullOrEmpty(tooltip)) ToolTipService.SetToolTip(this, tooltip);
            if (changed != null) Changed += changed;

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _label = new TextBlock();
            _label.Text = text;
            _label.FontFamily = Palette.TextFont;
            _label.FontSize = 10.0;
            _label.FontWeight = FontWeights.Medium;
            _label.VerticalAlignment = VerticalAlignment.Center;
            _label.IsHitTestVisible = false;
            grid.Children.Add(_label);

            _switch.VerticalAlignment = VerticalAlignment.Center;
            _switch.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(_switch, 1);
            grid.Children.Add(_switch);
            Child = grid;

            MouseEnter += delegate { _hover = true; UpdateVisual(); };
            MouseLeave += delegate { _hover = false; UpdateVisual(); };
            MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton == MouseButton.Left) IsOn = !IsOn;
            };
            UpdateVisual();
        }

        // v2.5: settings chips always use neutral chrome colours, even while the main panel runs in tactical red.
        private static readonly Brush ChipTextIdle = Palette.Freeze(Color.FromRgb(0xAF, 0xB9, 0xBE));
        private static readonly Brush ChipTextHover = Palette.Freeze(Color.FromRgb(0xEC, 0xF0, 0xF2));

        private void UpdateVisual()
        {
            if (_on)
            {
                SetResourceReference(BackgroundProperty, "AccentSoftBrush");
                SetResourceReference(BorderBrushProperty, "AccentBorderBrush");
                _label.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
            }
            else
            {
                Background = Palette.Freeze(_hover ? Color.FromRgb(0x1C, 0x21, 0x24) : Color.FromRgb(0x12, 0x15, 0x17));
                BorderBrush = Palette.Freeze(_hover ? Color.FromRgb(0x38, 0x42, 0x46) : Color.FromRgb(0x25, 0x2B, 0x2E));
                _label.Foreground = _hover ? ChipTextHover : ChipTextIdle;
            }
        }
    }

    public class SettingRow : Border
    {
        private readonly MiniSwitch _switch = new MiniSwitch();
        private bool _on;

        public event Action<bool> Changed;

        public bool IsOn
        {
            get { return _on; }
            set
            {
                bool next = value;
                if (_on == next) return;
                _on = next;
                _switch.On = _on;
                Action<bool> handler = Changed;
                if (handler != null) handler(_on);
            }
        }

        public void SetOnSilently(bool value)
        {
            _on = value;
            _switch.On = _on;
        }

        public SettingRow(string text, string tooltip)
        {
            Height = 38;
            CornerRadius = new CornerRadius(8);
            BorderThickness = new Thickness(1);
            Background = Palette.Freeze(Color.FromRgb(0x12, 0x15, 0x17));
            BorderBrush = Palette.Freeze(Color.FromRgb(0x25, 0x2B, 0x2E));
            Padding = new Thickness(12, 0, 9, 0);
            Cursor = Cursors.Hand;
            Focusable = false;
            SnapsToDevicePixels = true;
            if (!string.IsNullOrEmpty(tooltip)) ToolTipService.SetToolTip(this, tooltip);

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock label = new TextBlock();
            label.Text = text;
            label.FontFamily = Palette.TextFont;
            label.FontSize = 11.5;
            label.Foreground = Palette.TextSecondary;
            label.VerticalAlignment = VerticalAlignment.Center;
            label.IsHitTestVisible = false;
            grid.Children.Add(label);

            _switch.VerticalAlignment = VerticalAlignment.Center;
            _switch.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(_switch, 1);
            grid.Children.Add(_switch);

            Child = grid;
            MouseEnter += delegate
            {
                Background = Palette.Freeze(Color.FromRgb(0x18, 0x1C, 0x1F));
                BorderBrush = Palette.Freeze(Color.FromRgb(0x34, 0x3D, 0x41));
                label.Foreground = Palette.TextPrimary;
            };
            MouseLeave += delegate
            {
                Background = Palette.Freeze(Color.FromRgb(0x12, 0x15, 0x17));
                BorderBrush = Palette.Freeze(Color.FromRgb(0x25, 0x2B, 0x2E));
                label.Foreground = Palette.TextSecondary;
            };
            MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton == MouseButton.Left) IsOn = !IsOn;
            };
        }
    }

    public class IconButton : Border
    {
        private readonly Path _icon;
        private readonly Action _click;
        private readonly bool _danger;
        private bool _hover;

        public IconButton(Geometry iconData, double size, double iconSize, string tooltip, Action click, bool danger)
        {
            _click = click;
            _danger = danger;
            Width = size;
            Height = size;
            CornerRadius = new CornerRadius(7);
            Background = Brushes.Transparent;
            Cursor = Cursors.Hand;
            Focusable = false;
            SnapsToDevicePixels = true;
            if (!string.IsNullOrEmpty(tooltip)) ToolTipService.SetToolTip(this, tooltip);

            _icon = new Path();
            _icon.Data = iconData;
            _icon.Width = iconSize;
            _icon.Height = iconSize;
            _icon.Stretch = Stretch.Uniform;
            _icon.Stroke = Palette.IconIdle;
            _icon.StrokeThickness = 1.35;
            _icon.StrokeStartLineCap = PenLineCap.Round;
            _icon.StrokeEndLineCap = PenLineCap.Round;
            _icon.StrokeLineJoin = PenLineJoin.Round;
            _icon.Fill = Brushes.Transparent;
            _icon.HorizontalAlignment = HorizontalAlignment.Center;
            _icon.VerticalAlignment = VerticalAlignment.Center;
            _icon.IsHitTestVisible = false;
            Child = _icon;

            MouseEnter += delegate { _hover = true; UpdateVisual(); };
            MouseLeave += delegate { _hover = false; UpdateVisual(); };
            MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton == MouseButton.Left && _click != null) _click();
            };
        }

        private void UpdateVisual()
        {
            if (_hover)
            {
                Background = _danger
                    ? Palette.Freeze(Color.FromRgb(0x3B, 0x1D, 0x1D))
                    : Palette.Freeze(Color.FromRgb(0x1F, 0x24, 0x27));
                _icon.Stroke = _danger ? Palette.Freeze(Color.FromRgb(0xFF, 0x80, 0x70)) : Palette.TextPrimary;
            }
            else
            {
                Background = Brushes.Transparent;
                _icon.Stroke = Palette.IconIdle;
            }
        }
    }

    /// <summary>v2.1: bare icon toggle (no button chrome). The pin lies flat when off and tilts when on.</summary>
    public class IconToggleButton : Border
    {
        private readonly Path _icon;
        private readonly RotateTransform _rotate = new RotateTransform(0);
        private readonly bool _fillWhenOn;
        private readonly double _offAngle;
        private readonly double _onAngle;
        private bool _on;
        private bool _hover;

        public event Action<bool> Changed;

        public bool IsOn
        {
            get { return _on; }
            set
            {
                if (_on == value) return;
                _on = value;
                UpdateVisual();
                Action<bool> handler = Changed;
                if (handler != null) handler(_on);
            }
        }

        public void SetOnSilently(bool value)
        {
            _on = value;
            UpdateVisual();
        }

        public IconToggleButton(Geometry iconData, double size, double iconSize, string tooltip, bool fillWhenOn, Action<bool> changed)
            : this(iconData, size, iconSize, tooltip, fillWhenOn, changed, 0, 0)
        {
        }

        public IconToggleButton(Geometry iconData, double size, double iconSize, string tooltip, bool fillWhenOn, Action<bool> changed, double offAngle, double onAngle)
        {
            Width = size;
            Height = size;
            CornerRadius = new CornerRadius(6);
            BorderThickness = new Thickness(0);
            Background = Brushes.Transparent;
            Cursor = Cursors.Hand;
            Focusable = false;
            SnapsToDevicePixels = true;
            if (!string.IsNullOrEmpty(tooltip)) ToolTipService.SetToolTip(this, tooltip);
            if (changed != null) Changed += changed;
            _fillWhenOn = fillWhenOn;
            _offAngle = offAngle;
            _onAngle = onAngle;

            _icon = new Path();
            _icon.Data = iconData;
            _icon.Width = iconSize;
            _icon.Height = iconSize;
            _icon.Stretch = Stretch.Uniform;
            _icon.StrokeThickness = 1.35;
            _icon.StrokeStartLineCap = PenLineCap.Round;
            _icon.StrokeEndLineCap = PenLineCap.Round;
            _icon.StrokeLineJoin = PenLineJoin.Round;
            _icon.Fill = Brushes.Transparent;
            _icon.HorizontalAlignment = HorizontalAlignment.Center;
            _icon.VerticalAlignment = VerticalAlignment.Center;
            _icon.IsHitTestVisible = false;
            _icon.RenderTransformOrigin = new Point(0.5, 0.5);
            _icon.RenderTransform = _rotate;
            Child = _icon;

            MouseEnter += delegate { _hover = true; UpdateVisual(); };
            MouseLeave += delegate { _hover = false; UpdateVisual(); };
            MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton == MouseButton.Left) IsOn = !IsOn;
            };
            UpdateVisual();
        }

        public void SetTooltip(string tip)
        {
            ToolTipService.SetToolTip(this, tip);
        }

        private void UpdateVisual()
        {
            _rotate.Angle = _on ? _onAngle : _offAngle;
            if (_on)
            {
                _icon.SetResourceReference(Shape.StrokeProperty, "AccentBrush");
                if (_fillWhenOn) _icon.SetResourceReference(Shape.FillProperty, "AccentBrush");
                else _icon.Fill = Brushes.Transparent;
                Background = _hover ? Palette.Freeze(Color.FromArgb(0x3A, 0x3A, 0x3A, 0x3A)) : Brushes.Transparent;
            }
            else
            {
                _icon.Fill = Brushes.Transparent;
                _icon.Stroke = _hover ? Palette.TextPrimary : Palette.IconIdle;
                Background = _hover ? Palette.Freeze(Color.FromRgb(0x1C, 0x21, 0x24)) : Brushes.Transparent;
            }
        }
    }

    /// <summary>v2.1: compact text toggle replacing the old eye icon for auto-hide ("AUTO H").</summary>
    public class FooterTextToggle : Border
    {
        private readonly TextBlock _label;
        private bool _on;
        private bool _hover;

        public event Action<bool> Changed;

        public bool IsOn
        {
            get { return _on; }
            set
            {
                if (_on == value) return;
                _on = value;
                UpdateVisual();
                Action<bool> handler = Changed;
                if (handler != null) handler(_on);
            }
        }

        public void SetOnSilently(bool value)
        {
            _on = value;
            UpdateVisual();
        }

        public FooterTextToggle(string text, string tooltip, Action<bool> changed)
        {
            Height = 26;
            Padding = new Thickness(5, 0, 5, 0);
            CornerRadius = new CornerRadius(6);
            Background = Brushes.Transparent;
            Cursor = Cursors.Hand;
            Focusable = false;
            SnapsToDevicePixels = true;
            if (!string.IsNullOrEmpty(tooltip)) ToolTipService.SetToolTip(this, tooltip);
            if (changed != null) Changed += changed;
            _label = new TextBlock();
            _label.Text = text;
            _label.FontFamily = Palette.Latin;
            _label.FontSize = 7.9;
            _label.FontWeight = FontWeights.SemiBold;
            _label.VerticalAlignment = VerticalAlignment.Center;
            _label.HorizontalAlignment = HorizontalAlignment.Center;
            _label.IsHitTestVisible = false;
            Child = _label;
            MouseEnter += delegate { _hover = true; UpdateVisual(); };
            MouseLeave += delegate { _hover = false; UpdateVisual(); };
            MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton == MouseButton.Left) IsOn = !IsOn;
            };
            UpdateVisual();
        }

        public void SetTooltip(string tip)
        {
            ToolTipService.SetToolTip(this, tip);
        }

        public void SetLabel(string text)
        {
            if (_label != null) _label.Text = text ?? "";
        }

        private void UpdateVisual()
        {
            if (_on)
            {
                _label.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
                Background = _hover
                    ? (Palette.Tactical ? Palette.Freeze(Color.FromArgb(0x55, 0xFF, 0x00, 0x00)) : Palette.Freeze(Color.FromArgb(0x3A, 0x3A, 0x3A, 0x3A)))
                    : Brushes.Transparent;
            }
            else
            {
                // v2.5: footer labels share the same primary text colour as section titles (white / tactical red).
                _label.Foreground = Palette.TextPrimary;
                Background = _hover ? Palette.FreezeMuted(Color.FromRgb(0x1C, 0x21, 0x24)) : Brushes.Transparent;
            }
        }
    }

    public class HueSlider : FrameworkElement
    {
        public static readonly DependencyProperty HueProperty = DependencyProperty.Register(
            "Hue", typeof(double), typeof(HueSlider),
            new FrameworkPropertyMetadata(107.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public event Action<double> HueChanged;

        public double Hue
        {
            get { return (double)GetValue(HueProperty); }
            set { SetValue(HueProperty, value); }
        }

        public HueSlider()
        {
            Height = 28;
            Cursor = Cursors.Hand;
            Focusable = false;
            MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                CaptureMouse();
                UpdateFromX(e.GetPosition(this).X);
            };
            MouseMove += delegate(object s, MouseEventArgs e)
            {
                if (IsMouseCaptured && e.LeftButton == MouseButtonState.Pressed)
                    UpdateFromX(e.GetPosition(this).X);
            };
            MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (IsMouseCaptured)
                {
                    UpdateFromX(e.GetPosition(this).X);
                    ReleaseMouseCapture();
                }
            };
        }

        private void UpdateFromX(double x)
        {
            double margin = 8.0;
            double usable = Math.Max(1.0, ActualWidth - margin * 2.0);
            double t = (x - margin) / usable;
            if (t < 0) t = 0;
            if (t > 1) t = 1;
            double next = t * 359.99;
            if (Math.Abs(next - Hue) < 0.02) return;
            Hue = next;
            Action<double> handler = HueChanged;
            if (handler != null) handler(next);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w < 20 || h < 10) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));

            double margin = 8.0;
            double barW = w - margin * 2.0;
            Rect bar = new Rect(margin, h / 2.0 - 3.2, barW, 6.4);

            LinearGradientBrush rainbow = new LinearGradientBrush();
            rainbow.StartPoint = new Point(0, 0);
            rainbow.EndPoint = new Point(1, 0);
            Color[] stops = new Color[]
            {
                Color.FromRgb(255, 46, 46), Color.FromRgb(255, 232, 46), Color.FromRgb(68, 255, 46),
                Color.FromRgb(46, 236, 255), Color.FromRgb(46, 98, 255), Color.FromRgb(198, 46, 255),
                Color.FromRgb(255, 46, 46)
            };
            for (int i = 0; i < stops.Length; i++)
                rainbow.GradientStops.Add(new GradientStop(stops[i], i / (double)(stops.Length - 1)));
            rainbow.Freeze();
            dc.DrawRoundedRectangle(rainbow, new Pen(Palette.Freeze(Color.FromRgb(0x3A, 0x42, 0x46)), 1.0), bar, 3.2, 3.2);

            double norm = ((Hue % 360.0) + 360.0) % 360.0 / 360.0;
            double tx = margin + barW * norm;
            Color hueColor = Theme.FromHue(Hue, 0.78, 0.92);
            dc.DrawEllipse(Palette.Freeze(hueColor, 0x40), null, new Point(tx, h / 2.0), 10.0, 10.0);
            dc.DrawEllipse(Brushes.White, new Pen(Palette.Freeze(Color.FromRgb(0x0C, 0x0E, 0x0F)), 1.8), new Point(tx, h / 2.0), 7.0, 7.0);
            dc.DrawEllipse(Palette.Freeze(hueColor), null, new Point(tx, h / 2.0), 4.0, 4.0);
        }
    }

    /// <summary>v2: compact slider used for the backdrop opacity setting.</summary>
    public class ValueSlider : FrameworkElement
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value", typeof(double), typeof(ValueSlider),
            new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty AccentBrushProperty = DependencyProperty.Register(
            "AccentBrush", typeof(Brush), typeof(ValueSlider),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public double Minimum = 0.0;
        public double Maximum = 1.0;

        public event Action<double> ValueChanged;

        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public ValueSlider()
        {
            Height = 26;
            Cursor = Cursors.Hand;
            Focusable = false;
            SetResourceReference(AccentBrushProperty, "AccentBrush");
            MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                CaptureMouse();
                UpdateFromX(e.GetPosition(this).X);
            };
            MouseMove += delegate(object s, MouseEventArgs e)
            {
                if (IsMouseCaptured && e.LeftButton == MouseButtonState.Pressed)
                    UpdateFromX(e.GetPosition(this).X);
            };
            MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (IsMouseCaptured)
                {
                    UpdateFromX(e.GetPosition(this).X);
                    ReleaseMouseCapture();
                }
            };
            MouseWheel += delegate(object s, MouseWheelEventArgs e)
            {
                double next = Value + (e.Delta > 0 ? 0.02 : -0.02);
                SetValueAndNotify(next);
            };
        }

        private void UpdateFromX(double x)
        {
            const double margin = 8.0;
            double usable = Math.Max(1.0, ActualWidth - margin * 2.0);
            double t = (x - margin) / usable;
            if (t < 0) t = 0;
            if (t > 1) t = 1;
            SetValueAndNotify(Minimum + t * (Maximum - Minimum));
        }

        private void SetValueAndNotify(double raw)
        {
            double next = Math.Round(Math.Max(Minimum, Math.Min(Maximum, raw)), 2);
            if (Math.Abs(next - Value) < 0.001) return;
            Value = next;
            Action<double> handler = ValueChanged;
            if (handler != null) handler(next);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w < 24 || h < 10) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));

            const double margin = 8.0;
            double barW = w - margin * 2.0;
            double cy = h / 2.0;
            Rect bar = new Rect(margin, cy - 2.2, barW, 4.4);
            dc.DrawRoundedRectangle(Palette.Track, null, bar, 2.2, 2.2);

            double norm = (Value - Minimum) / (Maximum - Minimum);
            if (norm < 0) norm = 0;
            if (norm > 1) norm = 1;
            SolidColorBrush accentBrush = GetValue(AccentBrushProperty) as SolidColorBrush;
            Color accent = accentBrush != null ? accentBrush.Color : Color.FromRgb(0x44, 0xD6, 0x2C);
            double filledW = barW * norm;
            if (filledW > 0.5)
            {
                LinearGradientBrush fill = new LinearGradientBrush();
                fill.StartPoint = new Point(0, 0);
                fill.EndPoint = new Point(1, 0);
                fill.GradientStops.Add(new GradientStop(Color.FromArgb(0x88, accent.R, accent.G, accent.B), 0.0));
                fill.GradientStops.Add(new GradientStop(accent, 1.0));
                fill.Freeze();
                dc.DrawRoundedRectangle(fill, null, new Rect(margin, cy - 2.2, filledW, 4.4), 2.2, 2.2);
            }

            double tx = margin + barW * norm;
            dc.DrawEllipse(Palette.Freeze(accent, 0x40), null, new Point(tx, cy), 9.5, 9.5);
            dc.DrawEllipse(Brushes.White, new Pen(Palette.Freeze(Color.FromRgb(0x0C, 0x0E, 0x0F)), 1.6), new Point(tx, cy), 6.3, 6.3);
            dc.DrawEllipse(Palette.Freeze(accent), null, new Point(tx, cy), 3.3, 3.3);
        }
    }

    public class ColorSwatch : Border
    {
        private readonly Color _color;
        private readonly Action<Color> _clicked;
        private bool _selected;
        private bool _hover;

        public ColorSwatch(Color color, string tooltip, Action<Color> clicked)
        {
            _color = color;
            _clicked = clicked;
            // v2.2: 28px swatches so nine accent presets fit on one row.
            Width = 28;
            Height = 28;
            CornerRadius = new CornerRadius(14);
            BorderThickness = new Thickness(2);
            BorderBrush = Brushes.Transparent;
            Background = Brushes.Transparent;
            Padding = new Thickness(3);
            Cursor = Cursors.Hand;
            Focusable = false;
            SnapsToDevicePixels = true;
            ToolTipService.SetToolTip(this, tooltip);

            Ellipse dot = new Ellipse();
            dot.Fill = Palette.Freeze(color);
            dot.Stretch = Stretch.Fill;
            dot.IsHitTestVisible = false;
            Child = dot;

            MouseEnter += delegate { _hover = true; UpdateVisual(); };
            MouseLeave += delegate { _hover = false; UpdateVisual(); };
            MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton == MouseButton.Left && _clicked != null) _clicked(_color);
            };
        }

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; UpdateVisual(); }
        }

        public Color SwatchColor { get { return _color; } }

        private void UpdateVisual()
        {
            if (_selected) BorderBrush = Brushes.White;
            else if (_hover) BorderBrush = Palette.Freeze(Colors.White, 0x50);
            else BorderBrush = Brushes.Transparent;
        }
    }

    /// <summary>v2.1: soft drop shadow drawn as layered rounded rectangles (pure software rendering, no shader).</summary>
    public class ShadowLayer : FrameworkElement
    {
        private double _strength = 1.0;
        private double _cornerRadius = 10.0;
        private bool _squareTop;

        public double PanelInset = 20.0;
        public double CornerRadiusValue { get { return _cornerRadius; } set { _cornerRadius = value; } }

        // v1.01: top-docked bar has square top corners, so its shadow must follow the exact same silhouette.
        public bool SquareTop
        {
            get { return _squareTop; }
            set
            {
                if (_squareTop == value) return;
                _squareTop = value;
                InvalidateVisual();
            }
        }

        public double Strength
        {
            get { return _strength; }
            set
            {
                if (Math.Abs(_strength - value) < 0.001) return;
                _strength = value;
                InvalidateVisual();
            }
        }

        public ShadowLayer()
        {
            IsHitTestVisible = false;
            SnapsToDevicePixels = true;
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w < 40 || h < 40 || _strength <= 0.005) return;
            double pad = PanelInset;
            double pw = w - pad * 2.0, ph = h - pad * 2.0;
            if (pw <= 0 || ph <= 0) return;

            const int layers = 14;
            const double spread = 11.0;
            // v1.01: no downward offset — every halo layer expands symmetrically from the panel outline,
            // so the shadow hugs the card on all four sides with the exact same width and corners.
            for (int i = layers; i >= 1; i--)
            {
                double t = (double)i / layers;
                double e = spread * t;
                double a = _strength * (0.052 * (1.15 - t));
                if (a <= 0.001) continue;
                byte alpha = (byte)Math.Round(Math.Min(255.0, a * 255.0));
                Rect rr = new Rect(pad - e, pad - e, pw + e * 2.0, ph + e * 2.0);
                double r = _cornerRadius + e;
                if (_squareTop)
                    dc.DrawGeometry(Palette.Freeze(Colors.Black, alpha), null, BuildSquareTopRoundedRect(rr, r));
                else
                    dc.DrawRoundedRectangle(Palette.Freeze(Colors.Black, alpha), null, rr, r, r);
            }
        }

        private static Geometry BuildSquareTopRoundedRect(Rect r, double radius)
        {
            double m = Math.Min(radius, Math.Min(r.Width / 2.0, r.Height / 2.0));
            StreamGeometry g = new StreamGeometry();
            using (StreamGeometryContext c = g.Open())
            {
                c.BeginFigure(new Point(r.Left, r.Top), true, true);
                c.LineTo(new Point(r.Right, r.Top), true, false);
                c.LineTo(new Point(r.Right, r.Bottom - m), true, false);
                if (m > 0)
                    c.ArcTo(new Point(r.Right - m, r.Bottom), new Size(m, m), 0, false, SweepDirection.Clockwise, true, false);
                c.LineTo(new Point(r.Left + m, r.Bottom), true, false);
                if (m > 0)
                    c.ArcTo(new Point(r.Left, r.Bottom - m), new Size(m, m), 0, false, SweepDirection.Clockwise, true, false);
                c.LineTo(new Point(r.Left, r.Top), true, false);
            }
            g.Freeze();
            return g;
        }
    }

    public class CollapsedHandle : FrameworkElement
    {
        public static readonly DependencyProperty DockRightProperty = DependencyProperty.Register(
            "DockRight", typeof(bool), typeof(CollapsedHandle),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        // v2.3: top-docked panels leave a slim horizontal handle at the top edge instead of a vertical side handle.
        public static readonly DependencyProperty DockTopProperty = DependencyProperty.Register(
            "DockTop", typeof(bool), typeof(CollapsedHandle),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty AccentBrushProperty = DependencyProperty.Register(
            "AccentBrush", typeof(Brush), typeof(CollapsedHandle),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        private bool _hover;

        public bool DockRight
        {
            get { return (bool)GetValue(DockRightProperty); }
            set { SetValue(DockRightProperty, value); }
        }

        public bool DockTop
        {
            get { return (bool)GetValue(DockTopProperty); }
            set { SetValue(DockTopProperty, value); }
        }

        public CollapsedHandle()
        {
            SetResourceReference(AccentBrushProperty, "AccentBrush");
            MouseEnter += delegate { _hover = true; InvalidateVisual(); };
            MouseLeave += delegate { _hover = false; InvalidateVisual(); };
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w < 10 || h < 10) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));

            SolidColorBrush accentBrush = GetValue(AccentBrushProperty) as SolidColorBrush;
            Color accent = accentBrush != null ? accentBrush.Color : Color.FromRgb(0x44, 0xD6, 0x2C);
            Brush accentFill = accentBrush != null ? (Brush)accentBrush : Palette.TextPrimary;
            bool right = DockRight;
            bool top = DockTop;

            double hw, bodyH, x, y;
            if (top)
            {
                // Slim horizontal pill attached to the top edge.
                hw = 48.0; bodyH = 8.0;
                x = (w - hw) / 2.0;
                y = 0.0;
            }
            else
            {
                // v2.3: slimmer vertical pill (8 DIP body inside a 16 DIP window).
                hw = 8.0; bodyH = 72.0;
                x = right ? w - hw : 0.0;
                y = (h - bodyH) / 2.0;
            }

            if (top)
            {
                // Glow and body are flush with the top edge (square top corners, rounded bottom corners only).
                dc.DrawGeometry(Palette.Freeze(accent, _hover ? (byte)0x26 : (byte)0x16), null,
                    BuildHandleGeometry(new Rect(x - 8.0, 0.0, hw + 16.0, bodyH + 6.0), 0.0, 0.0, 9.0));
                dc.DrawGeometry(Palette.Freeze(accent, _hover ? (byte)0x40 : (byte)0x28), null,
                    BuildHandleGeometry(new Rect(x - 4.0, 0.0, hw + 8.0, bodyH + 3.0), 0.0, 0.0, 6.0));
            }
            else if (right)
            {
                dc.DrawRoundedRectangle(Palette.Freeze(accent, _hover ? (byte)0x26 : (byte)0x16), null, new Rect(x - 6.0, y - 6.0, hw + 6.0, bodyH + 12.0), 9.0, 9.0);
                dc.DrawRoundedRectangle(Palette.Freeze(accent, _hover ? (byte)0x40 : (byte)0x28), null, new Rect(x - 3.0, y - 3.0, hw + 3.0, bodyH + 6.0), 6.0, 6.0);
            }
            else
            {
                dc.DrawRoundedRectangle(Palette.Freeze(accent, _hover ? (byte)0x26 : (byte)0x16), null, new Rect(x, y - 6.0, hw + 6.0, bodyH + 12.0), 9.0, 9.0);
                dc.DrawRoundedRectangle(Palette.Freeze(accent, _hover ? (byte)0x40 : (byte)0x28), null, new Rect(x, y - 3.0, hw + 3.0, bodyH + 6.0), 6.0, 6.0);
            }

            LinearGradientBrush body = new LinearGradientBrush();
            body.StartPoint = new Point(0, 0);
            body.EndPoint = top ? new Point(0, 1) : new Point(0, 1);
            // v2.6: handle backdrop stays fixed at 80% opacity; border and the three dots remain fully opaque.
            Color h1 = Palette.Mute(Color.FromRgb(0x28, 0x2D, 0x30));
            Color h2 = Palette.Mute(Color.FromRgb(0x0C, 0x0E, 0x0F));
            body.GradientStops.Add(new GradientStop(Color.FromArgb(0xCC, h1.R, h1.G, h1.B), 0.0));
            body.GradientStops.Add(new GradientStop(Color.FromArgb(0xCC, h2.R, h2.G, h2.B), 1.0));
            body.Freeze();
            Pen border = new Pen(Palette.Freeze(accent, _hover ? (byte)0xFF : (byte)0xB0), 1.1);
            Geometry handleGeo;
            if (top)
                handleGeo = BuildHandleGeometry(new Rect(x, y, hw, bodyH), 0.0, 0.0, 4.0);
            else
                handleGeo = BuildHandleGeometry(new Rect(x, y, hw, bodyH), right ? 4.5 : 0.0, right ? 0.0 : 4.5, 0.0);
            dc.DrawGeometry(body, border, handleGeo);

            double cx = x + hw / 2.0;
            double cy = y + bodyH / 2.0;
            // v2: three dots instead of three bars.
            for (int i = -1; i <= 1; i++)
            {
                Point p = top ? new Point(cx + i * 8.4, cy) : new Point(cx, cy + i * 8.4);
                double glowR = _hover ? 3.6 : 3.0;
                dc.DrawEllipse(Palette.Freeze(accent, _hover ? (byte)0x55 : (byte)0x38), null, p, glowR, glowR);
                double coreR = _hover ? 1.95 : 1.65;
                dc.DrawEllipse(accentFill, null, p, coreR, coreR);
            }
        }

        private static Geometry BuildHandleGeometry(Rect r, double leftRadius, double rightRadius, double bottomRadius)
        {
            StreamGeometry geo = new StreamGeometry();
            using (StreamGeometryContext ctx = geo.Open())
            {
                ctx.BeginFigure(new Point(r.Left + leftRadius, r.Top), true, true);
                ctx.LineTo(new Point(r.Right - rightRadius, r.Top), true, false);
                if (rightRadius > 0)
                    ctx.ArcTo(new Point(r.Right, r.Top + rightRadius), new Size(rightRadius, rightRadius), 0, false, SweepDirection.Clockwise, true, false);
                if (bottomRadius > 0)
                {
                    // Square top edge (flush with the screen top), rounded bottom corners only.
                    ctx.LineTo(new Point(r.Right, r.Bottom - bottomRadius), true, false);
                    ctx.ArcTo(new Point(r.Right - bottomRadius, r.Bottom), new Size(bottomRadius, bottomRadius), 0, false, SweepDirection.Clockwise, true, false);
                    ctx.LineTo(new Point(r.Left + bottomRadius, r.Bottom), true, false);
                    ctx.ArcTo(new Point(r.Left, r.Bottom - bottomRadius), new Size(bottomRadius, bottomRadius), 0, false, SweepDirection.Clockwise, true, false);
                    ctx.LineTo(new Point(r.Left, r.Top), true, false);
                }
                else
                {
                    ctx.LineTo(new Point(r.Right, r.Bottom - rightRadius), true, false);
                    if (rightRadius > 0)
                        ctx.ArcTo(new Point(r.Right - rightRadius, r.Bottom), new Size(rightRadius, rightRadius), 0, false, SweepDirection.Clockwise, true, false);
                    ctx.LineTo(new Point(r.Left + leftRadius, r.Bottom), true, false);
                    if (leftRadius > 0)
                        ctx.ArcTo(new Point(r.Left, r.Bottom - leftRadius), new Size(leftRadius, leftRadius), 0, false, SweepDirection.Clockwise, true, false);
                    ctx.LineTo(new Point(r.Left, r.Top + leftRadius), true, false);
                    if (leftRadius > 0)
                        ctx.ArcTo(new Point(r.Left + leftRadius, r.Top), new Size(leftRadius, leftRadius), 0, false, SweepDirection.Clockwise, true, false);
                }
            }
            geo.Freeze();
            return geo;
        }
    }

    internal static class UiHelp
    {
        public static TextBlock Text(string text, double size, Brush foreground, FontWeight weight, FontFamily family)
        {
            TextBlock t = new TextBlock();
            t.Text = text;
            t.FontSize = size;
            t.Foreground = foreground;
            t.FontWeight = weight;
            t.FontFamily = family;
            TextOptions.SetTextFormattingMode(t, TextFormattingMode.Display);
            t.SnapsToDevicePixels = true;
            return t;
        }

        public static Border Card(UIElement child, Thickness padding)
        {
            Border b = new Border();
            b.CornerRadius = new CornerRadius(10);
            // v2: card fills follow the window opacity setting; text and symbols stay fully opaque.
            b.SetResourceReference(Border.BackgroundProperty, "CardBgBrush");
            b.SetResourceReference(Border.BorderBrushProperty, "CardStrokeBrush");
            b.BorderThickness = new Thickness(1);
            b.Padding = padding;
            b.SnapsToDevicePixels = true;
            b.Child = child;
            return b;
        }
    }
}