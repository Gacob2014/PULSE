// PULSE · 轻量系统监控面板
// Copyright © 2026 Gacob2014. All rights reserved.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Media;
using Microsoft.Win32;

namespace PulseMonitor
{
    public sealed class ThemePreset
    {
        public string Name;
        public Color Color;
        public string Hex;
        public ThemePreset(string name, string hex)
        {
            Name = name; Hex = hex; Color = Theme.ParseHex(hex, Colors.LimeGreen);
        }
    }

    public static class Theme
    {
        public static readonly ThemePreset[] Presets = new ThemePreset[]
        {
            new ThemePreset("Razer Green", "#44D62C"),
            new ThemePreset("Synapse Cyan", "#16D9FF"),
            new ThemePreset("Blade Blue", "#3D7BFF"),
            new ThemePreset("Hyper Magenta", "#FF2E88"),
            new ThemePreset("Chroma Violet", "#9B5CFF"),
            new ThemePreset("Forge Orange", "#FF6B2C"),
            new ThemePreset("Solar Amber", "#FFB020"),
            new ThemePreset("Acid Yellow", "#D8F02A"),
            new ThemePreset("Frost White", "#E8EFF2")
        };

        public static Color ParseHex(string text, Color fallback)
        {
            if (string.IsNullOrEmpty(text)) return fallback;
            string s = text.Trim();
            if (s.StartsWith("#")) s = s.Substring(1);
            if (s.Length == 3) s = new string(new char[] { s[0], s[0], s[1], s[1], s[2], s[2] });
            if (s.Length != 6) return fallback;
            int value;
            if (!int.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)) return fallback;
            return Color.FromRgb((byte)((value >> 16) & 0xFF), (byte)((value >> 8) & 0xFF), (byte)(value & 0xFF));
        }

        public static string ToHex(Color c)
        {
            return string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
        }

        public static Color WithAlpha(Color c, byte alpha)
        {
            return Color.FromArgb(alpha, c.R, c.G, c.B);
        }

        public static Color Lighten(Color c, double amount)
        {
            if (amount < 0) amount = 0;
            if (amount > 1) amount = 1;
            return Color.FromRgb(
                (byte)Math.Round(c.R + (255 - c.R) * amount),
                (byte)Math.Round(c.G + (255 - c.G) * amount),
                (byte)Math.Round(c.B + (255 - c.B) * amount));
        }

        public static Color FromHue(double hue, double saturation, double value)
        {
            hue = ((hue % 360.0) + 360.0) % 360.0;
            double c = value * saturation;
            double x = c * (1.0 - Math.Abs(((hue / 60.0) % 2.0) - 1.0));
            double m = value - c;
            double r = 0, g = 0, b = 0;
            if (hue < 60) { r = c; g = x; }
            else if (hue < 120) { r = x; g = c; }
            else if (hue < 180) { g = c; b = x; }
            else if (hue < 240) { g = x; b = c; }
            else if (hue < 300) { r = x; b = c; }
            else { r = c; b = x; }
            return Color.FromRgb(
                (byte)Math.Round((r + m) * 255.0),
                (byte)Math.Round((g + m) * 255.0),
                (byte)Math.Round((b + m) * 255.0));
        }

        public static double HueOf(Color c)
        {
            double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;
            if (delta <= 0.0001) return 0;
            double h;
            if (max == r) h = 60.0 * (((g - b) / delta) % 6.0);
            else if (max == g) h = 60.0 * (((b - r) / delta) + 2.0);
            else h = 60.0 * (((r - g) / delta) + 4.0);
            if (h < 0) h += 360.0;
            return h;
        }
    }

    public sealed class AppSettings
    {
        public Color Accent = Theme.ParseHex("#44D62C", Colors.LimeGreen);
        public double Hue = 107;
        public bool TopMost = true;
        public bool AutoHide = false;
        public bool AutoStart = false;
        public double Left = double.NaN;
        public double Top = double.NaN;
        public string Dock = "right";

        // v2.1: backdrop opacity (0.0 - 1.0); 0 hides the plate entirely. Symbols and readings always stay opaque.
        public double UiOpacity = 0.94;
        // v2.1: opacity of the inner module cards, independent from the backdrop.
        public double CardOpacity = 0.94;
        public bool TacticalMode = false;
        public bool English = false;
        // v2.2: click-through "ignore mouse" mode (always on top, mouse passes through to windows below).
        public bool IgnoreMouse = false;
        // v2.3: top-docked horizontal bar mode, activated by dragging the panel to the top edge (away from the corners).
        public bool TopDocked = false;

        // v2: which system information is monitored and shown.
        public bool ShowCpu = true;
        public bool ShowGpu = true;
        public bool ShowTemp = true;
        public bool ShowFan = true;
        public bool ShowRam = true;
        public bool ShowVram = true;
        public bool ShowFps = true;
        public bool ShowBattery = true;

        public bool GetMonitor(MonitorKind kind)
        {
            switch (kind)
            {
                case MonitorKind.Cpu: return ShowCpu;
                case MonitorKind.Gpu: return ShowGpu;
                case MonitorKind.Temp: return ShowTemp;
                case MonitorKind.Fan: return ShowFan;
                case MonitorKind.Ram: return ShowRam;
                case MonitorKind.Vram: return ShowVram;
                case MonitorKind.Fps: return ShowFps;
                default: return ShowBattery;
            }
        }

        public void SetMonitor(MonitorKind kind, bool value)
        {
            switch (kind)
            {
                case MonitorKind.Cpu: ShowCpu = value; break;
                case MonitorKind.Gpu: ShowGpu = value; break;
                case MonitorKind.Temp: ShowTemp = value; break;
                case MonitorKind.Fan: ShowFan = value; break;
                case MonitorKind.Ram: ShowRam = value; break;
                case MonitorKind.Vram: ShowVram = value; break;
                case MonitorKind.Fps: ShowFps = value; break;
                default: ShowBattery = value; break;
            }
        }
    }

    public enum MonitorKind
    {
        Cpu,
        Gpu,
        Temp,
        Fan,
        Ram,
        Vram,
        Fps,
        Battery
    }

    public static class SettingsStore
    {
        private const string ExeConfigName = "PulseMonitor.cfg";
        private static string _path;

        public static string ConfigPath
        {
            get
            {
                if (_path == null) _path = ResolveInitialPath();
                return _path;
            }
        }

        private static string ExeDirConfig()
        {
            string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            return Path.Combine(dir, ExeConfigName);
        }

        private static string RoamingConfig()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PulseMonitor");
            return Path.Combine(dir, ExeConfigName);
        }

        private static string ResolveInitialPath()
        {
            string exePath = ExeDirConfig();
            if (File.Exists(exePath)) return exePath;
            string roaming = RoamingConfig();
            if (File.Exists(roaming)) return roaming;
            return exePath;
        }

        private static bool IsTrue(string val)
        {
            return val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase) || val.Equals("yes", StringComparison.OrdinalIgnoreCase);
        }

        public static AppSettings Load()
        {
            AppSettings s = new AppSettings();
            try
            {
                string path = ConfigPath;
                if (!File.Exists(path)) return s;

                bool hasHue = false;
                foreach (string raw in File.ReadAllLines(path))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string val = line.Substring(eq + 1).Trim();

                    if (key == "accent") s.Accent = Theme.ParseHex(val, s.Accent);
                    else if (key == "hue")
                    {
                        double h;
                        if (double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out h)) { s.Hue = h; hasHue = true; }
                    }
                    // v2.4: PULSE is always on top; the old "topmost" key is ignored for compatibility.
                    else if (key == "topmost") { }
                    else if (key == "autohide") s.AutoHide = val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (key == "autostart") s.AutoStart = val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (key == "left")
                    {
                        double v;
                        if (double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out v)) s.Left = v;
                    }
                    else if (key == "top")
                    {
                        double v;
                        if (double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out v)) s.Top = v;
                    }
                    else if (key == "dock") s.Dock = val.Equals("left", StringComparison.OrdinalIgnoreCase) ? "left" : "right";
                    else if (key == "opacity")
                    {
                        double v;
                        if (double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                            s.UiOpacity = Math.Max(0.0, Math.Min(1.0, v));
                    }
                    else if (key == "cardopacity")
                    {
                        double v;
                        if (double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                            s.CardOpacity = Math.Max(0.0, Math.Min(1.0, v));
                    }
                    else if (key == "tactical") s.TacticalMode = IsTrue(val);
                    else if (key == "english") s.English = IsTrue(val);
                    else if (key == "ignoremouse") s.IgnoreMouse = IsTrue(val);
                    else if (key == "topdock") s.TopDocked = IsTrue(val);
                    // v2.2 "dialbrightness" is intentionally ignored since v2.3: gauge base brightness is fixed again.
                    else if (key == "showcpu") s.ShowCpu = IsTrue(val);
                    else if (key == "showgpu") s.ShowGpu = IsTrue(val);
                    else if (key == "showtemp") s.ShowTemp = IsTrue(val);
                    else if (key == "showfan") s.ShowFan = IsTrue(val);
                    else if (key == "showram") s.ShowRam = IsTrue(val);
                    else if (key == "showvram") s.ShowVram = IsTrue(val);
                    else if (key == "showfps") s.ShowFps = IsTrue(val);
                    else if (key == "showbattery") s.ShowBattery = IsTrue(val);
                }

                if (!hasHue) s.Hue = Theme.HueOf(s.Accent);
            }
            catch { }
            return s;
        }

        public static void Save(AppSettings s)
        {
            string[] lines = new string[]
            {
                "accent=" + Theme.ToHex(s.Accent),
                "hue=" + s.Hue.ToString("0.#", CultureInfo.InvariantCulture),
                "topmost=1",
                "autohide=" + (s.AutoHide ? "1" : "0"),
                "autostart=" + (s.AutoStart ? "1" : "0"),
                "left=" + (double.IsNaN(s.Left) ? "" : s.Left.ToString("0.##", CultureInfo.InvariantCulture)),
                "top=" + (double.IsNaN(s.Top) ? "" : s.Top.ToString("0.##", CultureInfo.InvariantCulture)),
                "dock=" + (s.Dock == "left" ? "left" : "right"),
                "opacity=" + Math.Max(0.0, Math.Min(1.0, s.UiOpacity)).ToString("0.###", CultureInfo.InvariantCulture),
                "cardopacity=" + Math.Max(0.0, Math.Min(1.0, s.CardOpacity)).ToString("0.###", CultureInfo.InvariantCulture),
                "tactical=" + (s.TacticalMode ? "1" : "0"),
                "english=" + (s.English ? "1" : "0"),
                "ignoremouse=" + (s.IgnoreMouse ? "1" : "0"),
                "topdock=" + (s.TopDocked ? "1" : "0"),
                "showcpu=" + (s.ShowCpu ? "1" : "0"),
                "showgpu=" + (s.ShowGpu ? "1" : "0"),
                "showtemp=" + (s.ShowTemp ? "1" : "0"),
                "showfan=" + (s.ShowFan ? "1" : "0"),
                "showram=" + (s.ShowRam ? "1" : "0"),
                "showvram=" + (s.ShowVram ? "1" : "0"),
                "showfps=" + (s.ShowFps ? "1" : "0"),
                "showbattery=" + (s.ShowBattery ? "1" : "0")
            };

            string target = ConfigPath;
            try
            {
                File.WriteAllLines(target, lines);
                return;
            }
            catch
            {
                // The exe folder can be read-only (for example under Program Files). Fall back to the user profile.
            }

            try
            {
                string roaming = RoamingConfig();
                Directory.CreateDirectory(Path.GetDirectoryName(roaming));
                File.WriteAllLines(roaming, lines);
                _path = roaming;
            }
            catch { }
        }
    }

    public static class AutoStart
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "PulseMonitor";

        public static bool IsEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    if (key == null) return false;
                    return key.GetValue(ValueName) as string != null;
                }
            }
            catch { return false; }
        }

        public static bool Set(bool enabled)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key == null) return !enabled;
                    if (enabled)
                    {
                        string exe = Assembly.GetExecutingAssembly().Location;
                        key.SetValue(ValueName, "\"" + exe + "\" --autostart", RegistryValueKind.String);
                    }
                    else
                    {
                        if (key.GetValue(ValueName) != null) key.DeleteValue(ValueName, false);
                    }
                }
                return true;
            }
            catch { return false; }
        }
    }
}