// PULSE · 轻量系统监控面板
// Copyright © 2026 Gacob2014. All rights reserved.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace PulseMonitor
{
    public sealed class Sample
    {
        public double CpuLoad = double.NaN;
        public double CpuPower = double.NaN;
        public double CpuTemp = double.NaN;
        public double CpuFan = double.NaN;
        public bool CpuFanPercent;

        public double GpuLoad = double.NaN;
        public double GpuTemp = double.NaN;
        public double GpuFan = double.NaN;
        public bool GpuFanPercent;
        public double GpuPower = double.NaN;
        public double VramUsedGB = double.NaN;
        public double VramTotalGB = double.NaN;

        public double RamPct = double.NaN;
        public double RamUsedGB = double.NaN;
        public double RamTotalGB = double.NaN;

        public double Fps = double.NaN;

        public int BatteryPct = -1;
        public bool AcOnline;

        public string CpuModel = "";
        public string GpuModel = "";
    }

    internal sealed class CpuLoadReader
    {
        private bool _primed;
        private ulong _lastIdle, _lastKernel, _lastUser;
        private double _last;

        public void Prime()
        {
            Native.FILETIME i, k, u;
            if (!Native.GetSystemTimes(out i, out k, out u)) return;
            _lastIdle = i.ToUInt64();
            _lastKernel = k.ToUInt64();
            _lastUser = u.ToUInt64();
            _primed = true;
        }

        public double Read()
        {
            Native.FILETIME i, k, u;
            if (!Native.GetSystemTimes(out i, out k, out u)) return _last;

            ulong idle = i.ToUInt64();
            ulong kernel = k.ToUInt64();
            ulong user = u.ToUInt64();

            if (!_primed)
            {
                _lastIdle = idle; _lastKernel = kernel; _lastUser = user; _primed = true;
                return 0.0;
            }

            ulong di = idle >= _lastIdle ? idle - _lastIdle : 0;
            ulong dk = kernel >= _lastKernel ? kernel - _lastKernel : 0;
            ulong du = user >= _lastUser ? user - _lastUser : 0;
            _lastIdle = idle; _lastKernel = kernel; _lastUser = user;

            ulong total = dk + du;
            if (total == 0) return _last;

            double busy = (double)(total > di ? total - di : 0);
            double value = busy * 100.0 / total;
            if (value < 0) value = 0;
            if (value > 100) value = 100;
            _last = value;
            return value;
        }
    }

    /// <summary>
    /// Intel RAPL package power through the "Energy Meter" performance counter set that ships with Windows.
    /// The package counter reports milliwatts and is readable without administrator rights.
    /// </summary>
    internal sealed class RaplPowerReader : IDisposable
    {
        private PerformanceCounter _counter;
        private bool _probed;
        private DateTime _nextProbe = DateTime.MinValue;

        public double ReadWatts()
        {
            if (!_probed && DateTime.UtcNow >= _nextProbe) Probe();
            if (_counter == null) return double.NaN;
            try
            {
                double value = _counter.NextValue();
                if (double.IsNaN(value) || value <= 50.0) return double.NaN;
                return value / 1000.0;
            }
            catch
            {
                Dispose();
                _nextProbe = DateTime.UtcNow.AddSeconds(15);
                return double.NaN;
            }
        }

        private void Probe()
        {
            _probed = true;
            try
            {
                PerformanceCounterCategory category = new PerformanceCounterCategory("Energy Meter");
                string[] instances = category.GetInstanceNames();
                string pick = null;
                for (int i = 0; i < instances.Length; i++)
                {
                    string name = instances[i];
                    string lower = name.ToLowerInvariant();
                    if (lower.Contains("pkg") || lower.Contains("package"))
                    {
                        pick = name;
                        break;
                    }
                }
                if (pick == null)
                {
                    _probed = false;
                    _nextProbe = DateTime.UtcNow.AddSeconds(20);
                    return;
                }
                _counter = new PerformanceCounter("Energy Meter", "Power", pick, true);
                _counter.NextValue();
            }
            catch
            {
                _counter = null;
                _probed = false;
                _nextProbe = DateTime.UtcNow.AddSeconds(15);
            }
        }

        public void Dispose()
        {
            if (_counter != null)
            {
                try { _counter.Dispose(); } catch { }
                _counter = null;
            }
            _probed = false;
        }
    }

    internal static class SystemReaders
    {
        public static void ReadMemory(out double percent, out double usedGB, out double totalGB)
        {
            percent = double.NaN; usedGB = double.NaN; totalGB = double.NaN;
            Native.MEMORYSTATUSEX m = new Native.MEMORYSTATUSEX();
            m.dwLength = (uint)Marshal.SizeOf(typeof(Native.MEMORYSTATUSEX));
            if (!Native.GlobalMemoryStatusEx(ref m) || m.ullTotalPhys == 0) return;

            const double GiB = 1073741824.0;
            double total = m.ullTotalPhys / GiB;
            double used = (double)(m.ullTotalPhys - m.ullAvailPhys) / GiB;
            totalGB = total;
            usedGB = used;
            percent = Math.Max(0, Math.Min(100, used / total * 100.0));
        }

        public static void ReadBattery(out int percent, out bool acOnline, out bool hasBattery)
        {
            percent = -1; acOnline = false; hasBattery = false;
            Native.SYSTEM_POWER_STATUS s;
            if (!Native.GetSystemPowerStatus(out s)) return;
            if (s.BatteryFlag == 128) return;
            if (s.BatteryLifePercent > 100) return;
            hasBattery = true;
            percent = s.BatteryLifePercent;
            acOnline = s.ACLineStatus == 1;
        }

        public static string ReadCpuName()
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0"))
                {
                    if (key != null)
                    {
                        string raw = key.GetValue("ProcessorNameString") as string;
                        if (!string.IsNullOrEmpty(raw)) return CleanCpuName(raw);
                    }
                }
            }
            catch { }
            return "CPU";
        }

        internal static string CleanCpuName(string s)
        {
            if (string.IsNullOrEmpty(s)) return "CPU";
            int cut = s.IndexOf(" with ", StringComparison.OrdinalIgnoreCase);
            if (cut > 0) s = s.Substring(0, cut);
            int at = s.IndexOf('@');
            if (at > 0) s = s.Substring(0, at);
            s = Regex.Replace(s, @"\((R|TM)\)", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\b(Intel|AMD|CPU|Processor)\b", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\s+", " ").Trim();
            if (s.Length > 18) s = s.Substring(0, 18).Trim();
            return s.ToUpperInvariant();
        }

        internal static string CleanGpuName(string s)
        {
            if (string.IsNullOrEmpty(s)) return "GPU";
            s = s.Replace("NVIDIA", "").Replace("GeForce", "");
            s = Regex.Replace(s, @"\bLaptop GPU\b", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\bGPU\b", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\s+", " ").Trim();
            return s.ToUpperInvariant();
        }
    }

    /// <summary>NVIDIA's management library (nvml.dll ships with the display driver). Read-only.</summary>
    internal sealed class NvmlGpu : IDisposable
    {
        private const int Success = 0;
        private bool _libraryReady;
        private IntPtr _device;
        private bool _available;

        [StructLayout(LayoutKind.Sequential)]
        private struct Utilization { public uint Gpu; public uint Memory; }

        [StructLayout(LayoutKind.Sequential)]
        private struct MemoryInfo { public ulong Total; public ulong Free; public ulong Used; }

        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvmlInit_v2();
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvmlShutdown();
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvmlDeviceGetCount_v2(out uint count);
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvmlDeviceGetHandleByIndex_v2(uint index, out IntPtr device);
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        private static extern int nvmlDeviceGetName(IntPtr device, [MarshalAs(UnmanagedType.LPStr)] StringBuilder name, uint length);
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvmlDeviceGetUtilizationRates(IntPtr device, out Utilization utilization);
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvmlDeviceGetTemperature(IntPtr device, uint sensorType, out uint temperature);
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvmlDeviceGetMemoryInfo(IntPtr device, out MemoryInfo memory);
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvmlDeviceGetPowerUsage(IntPtr device, out uint milliwatts);
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvmlDeviceGetFanSpeed(IntPtr device, out uint speed);

        public string Model = "GPU";

        public void Initialize()
        {
            try
            {
                if (nvmlInit_v2() != Success) return;
                _libraryReady = true;

                uint count;
                if (nvmlDeviceGetCount_v2(out count) != Success || count == 0) return;

                IntPtr best = IntPtr.Zero;
                ulong bestMemory = 0;
                StringBuilder nameBuffer = new StringBuilder(128);
                for (uint i = 0; i < count; i++)
                {
                    IntPtr handle;
                    if (nvmlDeviceGetHandleByIndex_v2(i, out handle) != Success || handle == IntPtr.Zero) continue;
                    MemoryInfo mem;
                    ulong total = nvmlDeviceGetMemoryInfo(handle, out mem) == Success ? mem.Total : 0;
                    if (best == IntPtr.Zero || total > bestMemory)
                    {
                        best = handle;
                        bestMemory = total;
                        nameBuffer.Length = 0;
                        if (nvmlDeviceGetName(handle, nameBuffer, 128) == Success)
                            Model = SystemReaders.CleanGpuName(nameBuffer.ToString());
                    }
                }
                _device = best;
                _available = _device != IntPtr.Zero;
            }
            catch (DllNotFoundException) { _available = false; }
            catch (EntryPointNotFoundException) { _available = false; }
            catch (BadImageFormatException) { _available = false; }
        }

        public bool Available { get { return _available; } }

        public void Read(out double load, out double tempC, out double fanPercent, out double powerW, out double vramUsedGB, out double vramTotalGB)
        {
            load = double.NaN; tempC = double.NaN; fanPercent = double.NaN; powerW = double.NaN;
            vramUsedGB = double.NaN; vramTotalGB = double.NaN;
            if (!_available) return;

            try
            {
                Utilization util;
                if (nvmlDeviceGetUtilizationRates(_device, out util) == Success)
                {
                    load = Math.Max(0, Math.Min(100, util.Gpu));
                }

                uint temp;
                if (nvmlDeviceGetTemperature(_device, 0, out temp) == Success && temp > 0 && temp < 150)
                    tempC = temp;

                // NVML reports the fan duty cycle in percent; 0 usually means the fan is stopped or not exposed.
                uint fan;
                if (nvmlDeviceGetFanSpeed(_device, out fan) == Success && fan > 0 && fan <= 100)
                    fanPercent = fan;

                uint power;
                if (nvmlDeviceGetPowerUsage(_device, out power) == Success)
                    powerW = power / 1000.0;

                MemoryInfo mem;
                if (nvmlDeviceGetMemoryInfo(_device, out mem) == Success && mem.Total > 0)
                {
                    vramUsedGB = mem.Used / 1073741824.0;
                    vramTotalGB = mem.Total / 1073741824.0;
                }
            }
            catch { }
        }

        public void Dispose()
        {
            if (_libraryReady)
            {
                try { nvmlShutdown(); } catch { }
                _libraryReady = false;
            }
            _device = IntPtr.Zero;
            _available = false;
        }
    }

    /// <summary>
    /// Read-only Razer laptop EC channel, carried over the keyboard's HID feature reports.
    /// No driver and no administrator rights are needed. The command set follows the
    /// community-documented Blade protocol (GetActualFanRpm 0x0D88, GetTemperatures 0x0D85).
    /// </summary>
    internal sealed class RazerHid : IDisposable
    {
        private const int RazerVendorId = 0x1532;
        private const int MinimumReportLength = 91;
        private const int MaximumReportLength = 128;
        private const byte TransactionId = 0x1F;
        private const ushort ProbeCommand = 0x0084;
        private const ushort GetActualFanRpm = 0x0D88;
        private const ushort GetTemperatures = 0x0D85;

        private static readonly int[] KnownBladeProductIds = new int[]
        {
            0x029F, 0x028A, 0x029D, 0x02B7, 0x02C6,
            0x026D, 0x026E, 0x026F, 0x0270, 0x0276, 0x0279, 0x027A,
            0x028B, 0x028C, 0x029E, 0x02A0, 0x02B6, 0x02B8,
            0x02C5, 0x02C7, 0x02E0, 0x02E1, 0x0255
        };

        private SafeFileHandle _handle;
        private int _reportLength;
        private DateTime _nextOpenAttempt = DateTime.MinValue;
        private DateTime _lastTempRead = DateTime.MinValue;
        private double _lastCpuTemp = double.NaN;
        private double _lastGpuTemp = double.NaN;
        private bool _hasTemps;
        private bool _hasFans;
        private double _lastCpuFan = double.NaN;
        private double _lastGpuFan = double.NaN;
        private bool _zeroPending;

        [StructLayout(LayoutKind.Sequential)]
        private struct DeviceInterfaceData
        {
            public int Size;
            public Guid InterfaceClassGuid;
            public int Flags;
            public IntPtr Reserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HidpCaps
        {
            public ushort Usage;
            public ushort UsagePage;
            public ushort InputReportByteLength;
            public ushort OutputReportByteLength;
            public ushort FeatureReportByteLength;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
            public ushort[] Reserved;
            public ushort NumberLinkCollectionNodes;
            public ushort NumberInputButtonCaps;
            public ushort NumberInputValueCaps;
            public ushort NumberInputDataIndices;
            public ushort NumberOutputButtonCaps;
            public ushort NumberOutputValueCaps;
            public ushort NumberOutputDataIndices;
            public ushort NumberFeatureButtonCaps;
            public ushort NumberFeatureValueCaps;
            public ushort NumberFeatureDataIndices;
        }

        [DllImport("hid.dll")]
        private static extern void HidD_GetHidGuid(out Guid hidGuid);
        [DllImport("hid.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool HidD_GetPreparsedData(SafeFileHandle handle, out IntPtr data);
        [DllImport("hid.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool HidD_FreePreparsedData(IntPtr data);
        [DllImport("hid.dll")]
        private static extern int HidP_GetCaps(IntPtr data, out HidpCaps caps);
        [DllImport("hid.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool HidD_SetFeature(SafeFileHandle handle, byte[] buffer, int length);
        [DllImport("hid.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool HidD_GetFeature(SafeFileHandle handle, byte[] buffer, int length);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern IntPtr SetupDiGetClassDevs(ref Guid classGuid, IntPtr enumerator, IntPtr parent, uint flags);
        [DllImport("setupapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiEnumDeviceInterfaces(IntPtr set, IntPtr info, ref Guid classGuid, uint index, ref DeviceInterfaceData data);
        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr set, ref DeviceInterfaceData data, IntPtr detail, uint detailSize, out uint required, IntPtr info);
        [DllImport("setupapi.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(string name, uint access, uint share, IntPtr security, uint disposition, uint flags, IntPtr template);

        public bool TryReadTemperatures(out double cpuC, out double gpuC)
        {
            cpuC = double.NaN; gpuC = double.NaN;
            if (_hasTemps && (DateTime.UtcNow - _lastTempRead).TotalMilliseconds < 1400)
            {
                cpuC = _lastCpuTemp; gpuC = _lastGpuTemp;
                return true;
            }
            if (!EnsureOpen()) return false;

            try
            {
                byte[] response = Exchange(GetTemperatures, new byte[] { 0x00 }, 3);
                _lastCpuTemp = Believable(response[10]);
                _lastGpuTemp = Believable(response[11]);
                _lastTempRead = DateTime.UtcNow;
                _hasTemps = true;
                cpuC = _lastCpuTemp; gpuC = _lastGpuTemp;
                return true;
            }
            catch (NotSupportedException) { Close(); return false; }
            catch (Exception)
            {
                Close();
                if (_hasTemps) { cpuC = _lastCpuTemp; gpuC = _lastGpuTemp; return true; }
                return false;
            }
        }

        public bool TryReadFans(out double cpuRpm, out double gpuRpm)
        {
            cpuRpm = double.NaN; gpuRpm = double.NaN;
            if (!EnsureOpen()) return false;

            try
            {
                int cpu = ReadFanZone(1);
                int gpu = ReadFanZone(2);
                if (cpu < 0 || gpu < 0) throw new InvalidOperationException("Fan zone did not answer.");

                bool oneStopped = (cpu == 0) != (gpu == 0);
                bool bothStopped = cpu == 0 && gpu == 0;

                if (oneStopped && _hasFans)
                {
                    cpuRpm = _lastCpuFan; gpuRpm = _lastGpuFan;
                    return true;
                }
                if (bothStopped && _hasFans && !_zeroPending)
                {
                    // One zero sample while a fan spins down can be a transient; accept it on the next poll.
                    _zeroPending = true;
                    cpuRpm = _lastCpuFan; gpuRpm = _lastGpuFan;
                    return true;
                }

                _zeroPending = false;
                _lastCpuFan = cpu;
                _lastGpuFan = gpu;
                _hasFans = true;
                cpuRpm = cpu; gpuRpm = gpu;
                return true;
            }
            catch (NotSupportedException) { Close(); return false; }
            catch (Exception)
            {
                Close();
                if (_hasFans) { cpuRpm = _lastCpuFan; gpuRpm = _lastGpuFan; return true; }
                return false;
            }
        }

        private static double Believable(byte value)
        {
            return value >= 10 && value <= 125 ? (double)value : double.NaN;
        }

        private int ReadFanZone(byte zone)
        {
            byte[] response = Exchange(GetActualFanRpm, new byte[] { 0x00, zone, 0x00, 0x00 }, 3);
            if (response[10] != zone) return -1;
            return response[11] * 100;
        }

        private bool EnsureOpen()
        {
            if (_handle != null && !_handle.IsInvalid && !_handle.IsClosed) return true;
            if (DateTime.UtcNow < _nextOpenAttempt) return false;

            List<string> paths = FindBladePaths();
            foreach (string path in paths)
            {
                if (path.IndexOf("\\kbd", StringComparison.OrdinalIgnoreCase) >= 0) continue;

                SafeFileHandle handle = CreateFile(path, 0, 3, IntPtr.Zero, 3, 0, IntPtr.Zero);
                if (handle.IsInvalid)
                {
                    handle.Dispose();
                    continue;
                }

                int length = GetFeatureReportLength(handle);
                if (length < MinimumReportLength || length > MaximumReportLength)
                {
                    handle.Dispose();
                    continue;
                }

                _handle = handle;
                _reportLength = length;
                try
                {
                    Exchange(ProbeCommand, new byte[] { 0x00, 0x00 }, 3);
                    _nextOpenAttempt = DateTime.MinValue;
                    return true;
                }
                catch
                {
                    Close();
                }
            }

            _nextOpenAttempt = DateTime.UtcNow.AddSeconds(5);
            return false;
        }

        private void Close()
        {
            if (_handle != null)
            {
                try { _handle.Dispose(); } catch { }
            }
            _handle = null;
            _reportLength = 0;
            _zeroPending = false;
        }

        private byte[] Exchange(ushort command, byte[] arguments, int maximumAttempts)
        {
            SafeFileHandle handle = _handle;
            if (handle == null || handle.IsInvalid) throw new InvalidOperationException("Razer HID not connected.");

            int length = _reportLength;
            byte[] request = new byte[length];
            request[0] = 0x00;
            request[1] = 0x00;
            request[2] = TransactionId;
            request[6] = (byte)arguments.Length;
            request[7] = (byte)(command >> 8);
            request[8] = (byte)command;
            Array.Copy(arguments, 0, request, 9, arguments.Length);
            byte checksum = 0;
            for (int i = 3; i < 89; i++) checksum ^= request[i];
            request[89] = checksum;

            byte high = request[7], low = request[8];
            for (int attempt = 0; attempt < maximumAttempts; attempt++)
            {
                Thread.Sleep(2);
                if (!HidD_SetFeature(handle, request, length))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                Thread.Sleep(3);

                byte[] response = new byte[length];
                if (!HidD_GetFeature(handle, response, length))
                    throw new Win32Exception(Marshal.GetLastWin32Error());

                if (response[1] == 0x02 && response[2] == TransactionId && response[7] == high && response[8] == low)
                    return response;
                if (response[1] == 0x05 && response[7] == high && response[8] == low)
                    throw new NotSupportedException("Razer command not supported.");
                if (attempt < maximumAttempts - 1)
                    Thread.Sleep(response[1] == 0x01 ? 22 : 45);
            }
            throw new InvalidOperationException("Razer HID command did not answer.");
        }

        private static int GetFeatureReportLength(SafeFileHandle handle)
        {
            IntPtr data;
            if (!HidD_GetPreparsedData(handle, out data)) return -1;
            try
            {
                HidpCaps caps;
                return HidP_GetCaps(data, out caps) == 0x00110000 ? caps.FeatureReportByteLength : -1;
            }
            finally { HidD_FreePreparsedData(data); }
        }

        private static List<string> FindBladePaths()
        {
            List<string> matches = new List<string>();
            Guid guid;
            HidD_GetHidGuid(out guid);
            IntPtr set = SetupDiGetClassDevs(ref guid, IntPtr.Zero, IntPtr.Zero, 0x12);
            if (set == new IntPtr(-1)) return matches;

            try
            {
                for (uint index = 0; ; index++)
                {
                    DeviceInterfaceData data = new DeviceInterfaceData();
                    data.Size = Marshal.SizeOf(typeof(DeviceInterfaceData));
                    if (!SetupDiEnumDeviceInterfaces(set, IntPtr.Zero, ref guid, index, ref data)) break;

                    uint required;
                    SetupDiGetDeviceInterfaceDetail(set, ref data, IntPtr.Zero, 0, out required, IntPtr.Zero);
                    if (required == 0) continue;

                    IntPtr buffer = Marshal.AllocHGlobal((int)required);
                    try
                    {
                        Marshal.WriteInt32(buffer, IntPtr.Size == 8 ? 8 : 6);
                        uint got;
                        if (SetupDiGetDeviceInterfaceDetail(set, ref data, buffer, required, out got, IntPtr.Zero))
                        {
                            string path = Marshal.PtrToStringUni(new IntPtr(buffer.ToInt64() + 4));
                            if (path == null) continue;
                            if (ParseHexField(path, "vid_") != RazerVendorId) continue;
                            int pid = ParseHexField(path, "pid_");
                            if (pid < 0 || Array.IndexOf(KnownBladeProductIds, pid) < 0) continue;
                            matches.Add(path);
                        }
                    }
                    finally { Marshal.FreeHGlobal(buffer); }
                }
            }
            finally { SetupDiDestroyDeviceInfoList(set); }
            return matches;
        }

        private static int ParseHexField(string path, string marker)
        {
            int start = path.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (start < 0 || start + marker.Length + 4 > path.Length) return -1;
            int value;
            if (!int.TryParse(path.Substring(start + marker.Length, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out value))
                return -1;
            return value;
        }

        public void Dispose()
        {
            Close();
        }
    }

    /// <summary>One background thread reads all sensors once a second; the UI only formats the result.</summary>
    public sealed class SensorEngine : IDisposable
    {
        private readonly CpuLoadReader _cpu = new CpuLoadReader();
        private Thread _thread;
        private readonly AutoResetEvent _wake = new AutoResetEvent(false);
        private volatile bool _stop;
        private bool _disposed;
        private string _cpuModel = "CPU";

        // v2: each monitored group can be switched off from the settings dialog; disabled sensors are not polled.
        public volatile bool WantCpu = true;
        public volatile bool WantGpu = true;
        public volatile bool WantTemp = true;
        public volatile bool WantFan = true;
        public volatile bool WantRam = true;
        public volatile bool WantBattery = true;

        // v2: desktop present-rate sampling (DXGI Desktop Duplication) runs on its own thread and only while visible.
        private readonly object _fpsLock = new object();
        private Thread _fpsThread;
        private volatile bool _fpsWanted;
        private volatile int _fpsValue = -1;

        public event Action<Sample> Sampled;

        public void SetFpsEnabled(bool enabled)
        {
            if (_disposed) return;
            lock (_fpsLock)
            {
                if (enabled)
                {
                    _fpsWanted = true;
                    if (_fpsThread == null || !_fpsThread.IsAlive)
                    {
                        _fpsValue = -1;
                        _fpsThread = new Thread(FpsLoop);
                        _fpsThread.IsBackground = true;
                        _fpsThread.Name = "PULSE.Fps";
                        _fpsThread.Start();
                    }
                }
                else
                {
                    _fpsWanted = false;
                    _fpsValue = -1;
                }
            }
        }

        private void FpsLoop()
        {
            DesktopFpsReader reader = null;
            try
            {
                while (_fpsWanted && !_stop)
                {
                    if (reader == null)
                    {
                        reader = new DesktopFpsReader();
                        if (!reader.TryOpen())
                        {
                            reader.Dispose();
                            reader = null;
                            _fpsValue = -1;
                            // Desktop Duplication can be briefly unavailable (secure desktop, mode switch).
                            for (int i = 0; i < 20 && _fpsWanted && !_stop; i++) Thread.Sleep(100);
                            continue;
                        }
                    }
                    int fps = reader.MeasureSecond(delegate { return _fpsWanted && !_stop; });
                    if (fps >= 0) _fpsValue = fps;
                    if (reader.NeedsReopen)
                    {
                        reader.Dispose();
                        reader = null;
                    }
                }
            }
            catch { }
            finally
            {
                _fpsValue = -1;
                if (reader != null)
                {
                    try { reader.Dispose(); } catch { }
                }
            }
        }

        public void Start()
        {
            if (_thread != null) return;
            _cpu.Prime();
            _cpuModel = SystemReaders.ReadCpuName();
            _thread = new Thread(Loop);
            _thread.IsBackground = true;
            _thread.Name = "PULSE.Sensors";
            _thread.Start();
        }

        private void Loop()
        {
            NvmlGpu gpu = new NvmlGpu();
            RazerHid razer = new RazerHid();
            RaplPowerReader rapl = new RaplPowerReader();
            try
            {
                gpu.Initialize();
                _wake.WaitOne(240);

                while (!_stop)
                {
                    Stopwatch sw = Stopwatch.StartNew();
                    Sample sample = null;
                    try { sample = ReadSample(gpu, razer, rapl); }
                    catch { }

                    if (sample != null && !_stop)
                    {
                        Action<Sample> handler = Sampled;
                        if (handler != null)
                        {
                            try { handler(sample); }
                            catch { }
                        }
                    }

                    int wait = 1020 - (int)sw.ElapsedMilliseconds;
                    if (wait < 80) wait = 80;
                    _wake.WaitOne(wait);
                }
            }
            finally
            {
                try { gpu.Dispose(); } catch { }
                try { razer.Dispose(); } catch { }
                try { rapl.Dispose(); } catch { }
            }
        }

        private Sample ReadSample(NvmlGpu gpu, RazerHid razer, RaplPowerReader rapl)
        {
            Sample s = new Sample();
            s.CpuModel = _cpuModel;
            s.GpuModel = gpu.Model;

            bool wantCpu = WantCpu;
            bool wantGpu = WantGpu;
            bool wantTemp = WantTemp;
            bool wantFan = WantFan;

            if (wantCpu)
            {
                s.CpuLoad = _cpu.Read();
                s.CpuPower = rapl.ReadWatts();
            }

            if (WantRam)
                SystemReaders.ReadMemory(out s.RamPct, out s.RamUsedGB, out s.RamTotalGB);

            double nvmlTemp = double.NaN;
            double nvmlFan = double.NaN;
            if (wantGpu && gpu.Available)
            {
                double load, temp, fan, power, vramUsed, vramTotal;
                gpu.Read(out load, out temp, out fan, out power, out vramUsed, out vramTotal);
                s.GpuLoad = load;
                s.GpuPower = power;
                s.VramUsedGB = vramUsed;
                s.VramTotalGB = vramTotal;
                nvmlTemp = temp;
                nvmlFan = fan;
            }

            double razerCpuTemp = double.NaN, razerGpuTemp = double.NaN;
            if (wantTemp && (wantCpu || wantGpu) && razer.TryReadTemperatures(out razerCpuTemp, out razerGpuTemp))
            {
                // Razer Blade EC reports both CPU and GPU in one exchange.
            }
            if (wantTemp)
            {
                if (wantCpu) s.CpuTemp = razerCpuTemp;
                s.GpuTemp = wantGpu && !double.IsNaN(razerGpuTemp) ? razerGpuTemp : (wantGpu ? nvmlTemp : double.NaN);
            }

            if (wantFan && (wantCpu || wantGpu))
            {
                double razerCpuFan, razerGpuFan;
                bool razerOk = razer.TryReadFans(out razerCpuFan, out razerGpuFan);
                if (wantCpu && razerOk && !double.IsNaN(razerCpuFan))
                {
                    s.CpuFan = razerCpuFan;
                    s.CpuFanPercent = false;
                }
                if (wantGpu)
                {
                    // On desktops without a Razer EC the NVIDIA driver still exposes the fan duty cycle via NVML.
                    if (!double.IsNaN(nvmlFan))
                    {
                        s.GpuFan = nvmlFan;
                        s.GpuFanPercent = true;
                    }
                    else if (razerOk && !double.IsNaN(razerGpuFan))
                    {
                        s.GpuFan = razerGpuFan;
                        s.GpuFanPercent = false;
                    }
                }
            }

            if (wantCpu || wantGpu)
                s.Fps = _fpsWanted && _fpsValue >= 0 ? _fpsValue : double.NaN;

            if (WantBattery)
            {
                int batteryPct; bool acOnline, hasBattery;
                SystemReaders.ReadBattery(out batteryPct, out acOnline, out hasBattery);
                s.BatteryPct = hasBattery ? batteryPct : -1;
                s.AcOnline = acOnline;
            }

            return s;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _stop = true;
            _fpsWanted = false;
            try { _wake.Set(); } catch { }
            Thread fps;
            lock (_fpsLock) { fps = _fpsThread; _fpsThread = null; }
            if (fps != null && fps.IsAlive) { try { fps.Join(700); } catch { } }
            if (_thread != null && _thread.IsAlive) _thread.Join(1200);
            _wake.Close();
        }
    }
}