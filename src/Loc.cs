// PULSE · 轻量系统监控面板
// Copyright © 2026 Gacob2014. All rights reserved.

namespace PulseMonitor
{
    /// <summary>v2.1: one-click Chinese / English switch for every user-facing label.</summary>
    public static class Loc
    {
        public static bool English = false;

        public static string T(string zh, string en)
        {
            return English ? en : zh;
        }
    }
}