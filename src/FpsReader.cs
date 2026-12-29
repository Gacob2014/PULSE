// PULSE · 轻量系统监控面板
// Copyright © 2026 Gacob2014. All rights reserved.

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace PulseMonitor
{
    /// <summary>
    /// Measures how many frames per second Windows actually presents to the primary desktop.
    /// DXGI Desktop Duplication is available to standard users (no admin, no ETW) and counts the
    /// DWM composites produced by windowed games, video players and other animated apps.
    /// </summary>
    internal sealed class DesktopFpsReader : IDisposable
    {
        private const int DXGI_ERROR_WAIT_TIMEOUT = unchecked((int)0x887A0027);
        private const int DXGI_ERROR_ACCESS_LOST = unchecked((int)0x887A0026);

        private IDXGIFactory1 _factory;
        private IDXGIAdapter1 _adapter;
        private IDXGIOutput1 _output;
        private IDXGIOutputDuplication _duplication;
        private IntPtr _device;
        private IntPtr _context;
        private bool _needsReopen;

        public bool NeedsReopen { get { return _needsReopen; } }

        public bool TryOpen()
        {
            Cleanup();
            _needsReopen = false;
            try
            {
                Guid iid = new Guid("770aae78-f26f-4dba-a829-253c83d1b387");
                if (CreateDXGIFactory1(ref iid, out _factory) != 0 || _factory == null) return false;

                for (uint a = 0; a < 8; a++)
                {
                    IDXGIAdapter1 adapter;
                    if (_factory.EnumAdapters1(a, out adapter) != 0) break;
                    for (uint o = 0; o < 4; o++)
                    {
                        IDXGIOutput1 output;
                        if (adapter.EnumOutputs(o, out output) != 0) break;

                        IntPtr device = IntPtr.Zero, context = IntPtr.Zero;
                        uint level;
                        int hr = D3D11CreateDevice(adapter, 0, IntPtr.Zero, 0, IntPtr.Zero, 0, 7, out device, out level, out context);
                        if (hr == 0 && device != IntPtr.Zero)
                        {
                            IDXGIOutputDuplication dup;
                            if (output.DuplicateOutput(device, out dup) == 0 && dup != null)
                            {
                                _adapter = adapter;
                                _output = output;
                                _device = device;
                                _context = context;
                                _duplication = dup;
                                return true;
                            }
                            if (device != IntPtr.Zero) Marshal.Release(device);
                            if (context != IntPtr.Zero) Marshal.Release(context);
                        }
                        ReleaseCom(output);
                    }
                    ReleaseCom(adapter);
                }
            }
            catch { }
            Cleanup();
            return false;
        }

        /// <summary>Counts presented frames for one second. Returns -1 if interrupted or the desktop was lost.</summary>
        public int MeasureSecond(Func<bool> keepGoing)
        {
            if (_duplication == null) return -1;
            long frames = 0;
            Stopwatch sw = Stopwatch.StartNew();
            while (sw.Elapsed.TotalMilliseconds < 1000.0)
            {
                if (!keepGoing()) return -1;
                FrameInfo info;
                IntPtr resource;
                int hr = _duplication.AcquireNextFrame(250, out info, out resource);
                if (hr == 0)
                {
                    uint count = info.AccumulatedFrames;
                    if (count < 1) count = 1;
                    frames += count;
                    if (resource != IntPtr.Zero) Marshal.Release(resource);
                    _duplication.ReleaseFrame();
                }
                else if (hr == DXGI_ERROR_WAIT_TIMEOUT)
                {
                    // Static desktop: no new frame during this window (0 fps for that second).
                }
                else if (hr == DXGI_ERROR_ACCESS_LOST)
                {
                    _needsReopen = true;
                    return -1;
                }
                else
                {
                    Thread.Sleep(40);
                }
            }
            double seconds = sw.Elapsed.TotalSeconds;
            if (seconds <= 0.2) return -1;
            return (int)Math.Round(frames / seconds);
        }

        private void Cleanup()
        {
            ReleaseCom(_duplication); _duplication = null;
            ReleaseCom(_output); _output = null;
            ReleaseCom(_adapter); _adapter = null;
            ReleaseCom(_factory); _factory = null;
            if (_device != IntPtr.Zero) { try { Marshal.Release(_device); } catch { } _device = IntPtr.Zero; }
            if (_context != IntPtr.Zero) { try { Marshal.Release(_context); } catch { } _context = IntPtr.Zero; }
        }

        private static void ReleaseCom(object o)
        {
            if (o == null) return;
            try { Marshal.ReleaseComObject(o); } catch { }
        }

        public void Dispose()
        {
            Cleanup();
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct FrameInfo
        {
            public long LastPresentTime;
            public long LastMouseUpdateTime;
            public uint AccumulatedFrames;
            public int RectsCoalesced;
            public int ProtectedContentMaskedOut;
            public int PointerX;
            public int PointerY;
            public int PointerVisible;
            public uint TotalMetadataBufferSize;
            public uint PointerShapeBufferSize;
        }

        [ComImport, Guid("770aae78-f26f-4dba-a829-253c83d1b387"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IDXGIFactory1
        {
            [PreserveSig] int SetPrivateData(ref Guid g, uint size, IntPtr data);
            [PreserveSig] int SetPrivateDataInterface(ref Guid g, IntPtr unk);
            [PreserveSig] int GetPrivateData(ref Guid g, out uint size, IntPtr data);
            [PreserveSig] int GetParent(ref Guid g, out IntPtr parent);
            [PreserveSig] int EnumAdapters(uint index, out IDXGIAdapter1 adapter);
            [PreserveSig] int MakeWindowAssociation(IntPtr hwnd, uint flags);
            [PreserveSig] int GetWindowAssociation(out IntPtr hwnd);
            [PreserveSig] int CreateSwapChain(IntPtr device, IntPtr desc, out IntPtr swapChain);
            [PreserveSig] int CreateSoftwareAdapter(IntPtr module, out IntPtr adapter);
            [PreserveSig] int EnumAdapters1(uint index, out IDXGIAdapter1 adapter);
            [PreserveSig] int IsCurrent();
        }

        [ComImport, Guid("29038f61-3839-4626-91fd-086879011a05"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IDXGIAdapter1
        {
            [PreserveSig] int SetPrivateData(ref Guid g, uint size, IntPtr data);
            [PreserveSig] int SetPrivateDataInterface(ref Guid g, IntPtr unk);
            [PreserveSig] int GetPrivateData(ref Guid g, out uint size, IntPtr data);
            [PreserveSig] int GetParent(ref Guid g, out IntPtr parent);
            [PreserveSig] int EnumOutputs(uint index, out IDXGIOutput1 output);
            [PreserveSig] int GetDesc(IntPtr desc);
            [PreserveSig] int CheckInterfaceSupport(ref Guid g, out long umdVersion);
            [PreserveSig] int GetDesc1(IntPtr desc);
        }

        [ComImport, Guid("00cddea8-939b-4b83-a340-a685226666cc"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IDXGIOutput1
        {
            [PreserveSig] int SetPrivateData(ref Guid g, uint size, IntPtr data);
            [PreserveSig] int SetPrivateDataInterface(ref Guid g, IntPtr unk);
            [PreserveSig] int GetPrivateData(ref Guid g, out uint size, IntPtr data);
            [PreserveSig] int GetParent(ref Guid g, out IntPtr parent);
            [PreserveSig] int GetDesc(IntPtr desc);
            [PreserveSig] int GetDisplayModeList(uint fmt, uint flags, ref uint num, IntPtr desc);
            [PreserveSig] int FindClosestMatchingMode(IntPtr mode, IntPtr closest, IntPtr device);
            [PreserveSig] int WaitForVBlank();
            [PreserveSig] int TakeOwnership(IntPtr device, int exclusive);
            [PreserveSig] int ReleaseOwnership();
            [PreserveSig] int GetGammaControlCapabilities(IntPtr caps);
            [PreserveSig] int SetGammaControl(IntPtr ctrl);
            [PreserveSig] int GetGammaControl(IntPtr ctrl);
            [PreserveSig] int SetDisplaySurface(IntPtr surface);
            [PreserveSig] int GetDisplaySurfaceData(IntPtr surface);
            [PreserveSig] int GetFrameStatistics(IntPtr stats);
            [PreserveSig] int GetDisplayModeList1(uint fmt, uint flags, ref uint num, IntPtr desc);
            [PreserveSig] int FindClosestMatchingMode1(IntPtr mode, IntPtr closest, IntPtr device);
            [PreserveSig] int GetDisplaySurfaceData1(IntPtr resource);
            [PreserveSig] int DuplicateOutput(IntPtr device, out IDXGIOutputDuplication dup);
        }

        [ComImport, Guid("191cfac3-a341-470d-b26e-a864f428319c"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IDXGIOutputDuplication
        {
            [PreserveSig] int SetPrivateData(ref Guid g, uint size, IntPtr data);
            [PreserveSig] int SetPrivateDataInterface(ref Guid g, IntPtr unk);
            [PreserveSig] int GetPrivateData(ref Guid g, out uint size, IntPtr data);
            [PreserveSig] int GetParent(ref Guid g, out IntPtr parent);
            [PreserveSig] int GetDesc(IntPtr desc);
            [PreserveSig] int AcquireNextFrame(uint timeout, out FrameInfo info, out IntPtr resource);
            [PreserveSig] int GetFrameDirtyRects(uint bufSize, IntPtr rects, out uint required);
            [PreserveSig] int GetFrameMoveRects(uint bufSize, IntPtr rects, out uint required);
            [PreserveSig] int GetFramePointerShape(uint bufSize, IntPtr shape, out uint required, IntPtr info);
            [PreserveSig] int MapDesktopSurface(IntPtr locked);
            [PreserveSig] int UnMapDesktopSurface();
            [PreserveSig] int ReleaseFrame();
        }

        [DllImport("dxgi.dll")]
        private static extern int CreateDXGIFactory1(ref Guid iid, out IDXGIFactory1 factory);

        [DllImport("d3d11.dll")]
        private static extern int D3D11CreateDevice(
            [MarshalAs(UnmanagedType.Interface)] IDXGIAdapter1 adapter,
            int driverType, IntPtr software, uint flags,
            IntPtr featureLevels, uint featureLevelsCount, uint sdkVersion,
            out IntPtr device, out uint featureLevel, out IntPtr immediateContext);
    }
}