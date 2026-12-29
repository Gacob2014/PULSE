// PULSE · 轻量系统监控面板
// Copyright © 2026 Gacob2014. All rights reserved.

using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

[assembly: AssemblyTitle("PULSE 系统监控")]
[assembly: AssemblyDescription("轻量级 Razer 风格桌面系统监控面板")]
[assembly: AssemblyProduct("PULSE System Monitor")]
[assembly: AssemblyCompany("Gacob2014")]
[assembly: AssemblyCopyright("Copyright © 2026 Gacob2014. All rights reserved.")]
[assembly: AssemblyVersion("1.01")]
[assembly: AssemblyFileVersion("1.01")]
[assembly: AssemblyInformationalVersion("1.01")]

namespace PulseMonitor
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            bool snapshot = false;
            bool openSettings = false;
            bool autoStartLaunch = false;
            string snapshotPath = null;
            string accentArg = null;
            double opacityArg = double.NaN;
            double cardOpacityArg = double.NaN;
            bool tacticalArg = false;
            bool englishArg = false;
            bool topDockArg = false;

            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (a == "--tactical")
                {
                    tacticalArg = true;
                }
                else if (a == "--english")
                {
                    englishArg = true;
                }
                else if (a == "--card-opacity" && i + 1 < args.Length)
                {
                    double cop;
                    if (double.TryParse(args[++i], NumberStyles.Float, CultureInfo.InvariantCulture, out cop))
                        cardOpacityArg = Math.Max(0.0, Math.Min(1.0, cop));
                }
                else if (a == "--topdock")
                {
                    topDockArg = true;
                }
                if (a == "--snapshot" && i + 1 < args.Length)
                {
                    snapshotPath = args[++i];
                    snapshot = true;
                }
                else if (a == "--snapshot-dialog" && i + 1 < args.Length)
                {
                    MainWindow.SnapshotDialogPath = args[++i];
                }
                else if (a == "--open-settings")
                {
                    openSettings = true;
                }
                else if (a == "--accent" && i + 1 < args.Length)
                {
                    accentArg = args[++i];
                }
                else if (a == "--opacity" && i + 1 < args.Length)
                {
                    double op;
                    if (double.TryParse(args[++i], NumberStyles.Float, CultureInfo.InvariantCulture, out op))
                        opacityArg = Math.Max(0.0, Math.Min(1.0, op));
                }
                else if (a == "--autostart")
                {
                    autoStartLaunch = true;
                }
                else if (a == "--snapshot-delay" && i + 1 < args.Length)
                {
                    int delay;
                    if (int.TryParse(args[++i], out delay) && delay >= 500 && delay <= 120000)
                        MainWindow.SnapshotDelayMs = delay;
                }
            }

            string mutexName = snapshot
                ? "Local\\PulseMonitor.Snapshot." + Process.GetCurrentProcess().Id
                : "Local\\PulseMonitor.Single";
            bool createdNew;
            Mutex mutex = new Mutex(true, mutexName, out createdNew);

            if (!createdNew && !snapshot)
            {
                try
                {
                    using (EventWaitHandle existing = EventWaitHandle.OpenExisting("Local\\PulseMonitor.Show"))
                        existing.Set();
                }
                catch { }
                mutex.Dispose();
                return;
            }

            EventWaitHandle showEvent = null;
            try
            {
                Application app = new Application();
                // The panel is a small, mostly static vector UI: software rasterisation keeps the process
                // ~50 MB smaller and avoids loading a full 3D render thread, while CPU stays under 1%.
                System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
                app.ShutdownMode = ShutdownMode.OnExplicitShutdown;

                AppSettings settings = SettingsStore.Load();
                if (!double.IsNaN(opacityArg)) settings.UiOpacity = opacityArg;
                if (!double.IsNaN(cardOpacityArg)) settings.CardOpacity = cardOpacityArg;
                if (topDockArg) settings.TopDocked = true;
                if (snapshot)
                {
                    settings.AutoHide = false;
                    settings.AutoStart = false;
                    if (tacticalArg) settings.TacticalMode = true;
                    if (englishArg) settings.English = true;
                    // snapshots must never inherit click-through mode from the user's config
                    settings.IgnoreMouse = false;
                    if (!string.IsNullOrEmpty(accentArg))
                    {
                        settings.Accent = Theme.ParseHex(accentArg, settings.Accent);
                        settings.Hue = Theme.HueOf(settings.Accent);
                    }
                }
                else
                {
                    settings.AutoStart = AutoStart.IsEnabled();
                }

                SensorEngine engine = new SensorEngine();
                MainWindow win = new MainWindow(settings, engine, snapshot, snapshotPath, openSettings);
                app.MainWindow = win;

                if (!snapshot)
                {
                    showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\PulseMonitor.Show");
                    ThreadPool.RegisterWaitForSingleObject(showEvent, delegate
                    {
                        app.Dispatcher.BeginInvoke(new Action(delegate
                        {
                            if (win != null) win.TrayShow();
                        }));
                    }, null, Timeout.Infinite, false);
                }

                win.ShowActivated = !snapshot && !autoStartLaunch;
                win.Show();
                app.Run();
            }
            catch (Exception ex)
            {
                try
                {
                    MessageBox.Show("PULSE 启动失败：\n" + ex.Message, "PULSE 系统监控", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch { }
            }
            finally
            {
                if (showEvent != null)
                {
                    try { showEvent.Close(); } catch { }
                }
                if (createdNew)
                {
                    try { mutex.ReleaseMutex(); } catch { }
                }
                try { mutex.Dispose(); } catch { }
            }
        }
    }
}