// ChuniFocusHelper.cs (v2) —— 中二节奏前台助手
//   前台(chusanApp) : 覆盖窗口接管鼠标并隐藏光标 + 游戏声音正常
//   切走           : 移除覆盖窗口(光标恢复) + 只静音游戏的音频会话
//
// 安全措施：看门狗(目标进程消失即退出)、Ctrl+Alt+Q 强退、6 小时自毁
// 编译：build.bat（csc，C# 5 语法，勿用元组/解构）
// 用法：ChuniFocusHelper.exe [进程名] [--test] [--mute-device]

using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

static class Native
{
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
    [DllImport("user32.dll")] public static extern IntPtr SetCursor(IntPtr h);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint mods, uint vk);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, System.Text.StringBuilder sb, int max);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, System.Text.StringBuilder sb, int max);

    // ---- Toolhelp32：不依赖 .NET 进程 API 的进程枚举 ----
    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint pid);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    public static extern bool Process32First(IntPtr snap, ref PROCESSENTRY32W pe);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    public static extern bool Process32Next(IntPtr snap, ref PROCESSENTRY32W pe);
    [DllImport("kernel32.dll")]
    public static extern bool CloseHandle(IntPtr h);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct PROCESSENTRY32W
    {
        public uint dwSize;
        public uint cntUsage;
        public uint th32ProcessID;
        public IntPtr th32DefaultHeapID;
        public uint th32ModuleID;
        public uint cntThreads;
        public uint th32ParentProcessID;
        public int pcPriClassBase;
        public uint dwFlags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string szExeFile;
    }

    // 用 Toolhelp32 找目标进程（exe 名大小写不敏感，带不带 .exe 都行）
    public static uint FindPid(string exeName)
    {
        string want = exeName.ToLowerInvariant();
        if (!want.EndsWith(".exe")) want += ".exe";
        IntPtr snap = CreateToolhelp32Snapshot(0x00000002 /*TH32CS_SNAPPROCESS*/, 0);
        if (snap == (IntPtr)(-1)) return 0;
        try
        {
            PROCESSENTRY32W pe = new PROCESSENTRY32W();
            pe.dwSize = (uint)Marshal.SizeOf(typeof(PROCESSENTRY32W));
            if (!Process32First(snap, ref pe)) return 0;
            do
            {
                if (pe.szExeFile != null && pe.szExeFile.ToLowerInvariant() == want)
                    return pe.th32ProcessID;
            } while (Process32Next(snap, ref pe));
            return 0;
        }
        finally { CloseHandle(snap); }
    }

    public static string WindowTitle(IntPtr h)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder(300);
        GetWindowText(h, sb, sb.Capacity);
        return sb.ToString();
    }

    public static string WindowClass(IntPtr h)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder(300);
        GetClassName(h, sb, sb.Capacity);
        return sb.ToString();
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left, Top, Right, Bottom; }

    public const int SW_SHOWNOACTIVATE = 4;
    public const uint SWP_NOACTIVATE = 0x0010;
    public const uint SWP_SHOWWINDOW = 0x0040;
    public const uint MOD_ALT = 0x0001, MOD_CONTROL = 0x0002;
    public const int WM_SETCURSOR = 0x0020;
}

// 覆盖窗口：置顶、不进任务栏/Alt-Tab、不抢焦点，接收鼠标并在 WM_SETCURSOR 里隐藏光标
class Overlay : Form
{
    public Overlay()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.Black;
        Opacity = 0.01;          // 几乎全透明，但仍接收鼠标
    }

    protected override bool ShowWithoutActivation { get { return true; } }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
            cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW
            return cp;
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == Native.WM_SETCURSOR)
        {
            Native.SetCursor(IntPtr.Zero);   // 本线程的光标
            m.Result = (IntPtr)1;            // 已处理
            return;
        }
        if (m.Msg == 0x0312)                 // WM_HOTKEY : Ctrl+Alt+Q 强退
        {
            Program.Log("hotkey Ctrl+Alt+Q -> exit");
            Program.Shutdown();
            return;
        }
        base.WndProc(ref m);
    }
}

static class Program
{
    static string LogPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ChuniFocusHelper.log");
    static string target = "chusanApp";
    static bool muteDevice = false;
    static bool testMode = false;
    static Overlay overlay;
    static Timer timer;
    static bool overlayShown = false;
    static bool muted = false;
    static DateTime startedAt = DateTime.Now;

    public static void Log(string s)
    {
        try { System.IO.File.AppendAllText(LogPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + s + Environment.NewLine); }
        catch { }
    }

    // ---------------- 音频会话静音 ----------------
    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class MMDeviceEnumeratorComObject { }
    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDeviceEnumerator
    {
        int EnumAudioEndpoints(int flow, int mask, out IntPtr devices);
        int GetDefaultAudioEndpoint(int flow, int role, out IMMDevice device);
    }
    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDevice
    {
        int Activate(ref Guid iid, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object iface);
        int OpenPropertyStore(int access, out IntPtr props);
        int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
        int GetState(out int state);
    }
    [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionManager2
    {
        int GetAudioSessionControl(IntPtr g, int f, out IntPtr s);
        int GetSimpleAudioVolume(IntPtr g, int f, out IntPtr v);
        int GetSessionEnumerator(out IAudioSessionEnumerator e);
        int RegisterSessionNotification(IntPtr n);
        int UnregisterSessionNotification(IntPtr n);
        int RegisterDuckNotification(string id, IntPtr n);
        int UnregisterDuckNotification(IntPtr n);
    }
    [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionEnumerator
    {
        int GetCount(out int count);
        int GetSession(int index, out IAudioSessionControl session);
    }
    [ComImport, Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionControl
    {
        int GetState(out int s);
        int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string n);
        int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)] string n, ref Guid ctx);
        int GetIconPath([MarshalAs(UnmanagedType.LPWStr)] out string p);
        int SetIconPath([MarshalAs(UnmanagedType.LPWStr)] string p, ref Guid ctx);
        int GetGroupingParam(out Guid g);
        int SetGroupingParam(ref Guid g, ref Guid ctx);
        int RegisterAudioSessionNotification(IntPtr n);
        int UnregisterAudioSessionNotification(IntPtr n);
    }
    [ComImport, Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionControl2
    {
        int GetState(out int s);
        int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string n);
        int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)] string n, ref Guid ctx);
        int GetIconPath([MarshalAs(UnmanagedType.LPWStr)] out string p);
        int SetIconPath([MarshalAs(UnmanagedType.LPWStr)] string p, ref Guid ctx);
        int GetGroupingParam(out Guid g);
        int SetGroupingParam(ref Guid g, ref Guid ctx);
        int RegisterAudioSessionNotification(IntPtr n);
        int UnregisterAudioSessionNotification(IntPtr n);
        int GetSessionIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string id);
        int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string id);
        int GetProcessId(out uint pid);
        int IsSystemSoundsSession();
        int SetDuckingPreference(bool optOut);
    }
    [ComImport, Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ISimpleAudioVolume
    {
        int SetMasterVolume(float l, ref Guid ctx);
        int GetMasterVolume(out float l);
        int SetMute(bool mute, ref Guid ctx);
        int GetMute(out bool mute);
    }
    [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioEndpointVolume
    {
        int RegisterControlChangeNotify(IntPtr n);
        int UnregisterControlChangeNotify(IntPtr n);
        int GetChannelCount(out int c);
        int SetMasterVolumeLevel(float l, ref Guid ctx);
        int SetMasterVolumeLevelScalar(float l, ref Guid ctx);
        int GetMasterVolumeLevel(out float l);
        int GetMasterVolumeLevelScalar(out float l);
        int SetChannelVolumeLevel(uint ch, float l, ref Guid ctx);
        int SetChannelVolumeLevelScalar(uint ch, float l, ref Guid ctx);
        int GetChannelVolumeLevel(uint ch, out float l);
        int GetChannelVolumeLevelScalar(uint ch, out float l);
        int SetMute(bool mute, ref Guid ctx);
        int GetMute(out bool mute);
    }

    static object Manager()
    {
        var en = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
        IMMDevice dev;
        en.GetDefaultAudioEndpoint(0, 1, out dev);
        Guid iid = typeof(IAudioSessionManager2).GUID;
        object o;
        dev.Activate(ref iid, 0, IntPtr.Zero, out o);
        return o;
    }

    static bool SetGameMute(uint pid, bool mute)
    {
        try
        {
            var mgr = (IAudioSessionManager2)Manager();
            IAudioSessionEnumerator sessions;
            mgr.GetSessionEnumerator(out sessions);
            int count;
            sessions.GetCount(out count);
            bool hit = false;
            for (int i = 0; i < count; i++)
            {
                IAudioSessionControl ctl;
                sessions.GetSession(i, out ctl);
                var c2 = ctl as IAudioSessionControl2;
                if (c2 == null) continue;
                uint sp;
                c2.GetProcessId(out sp);
                if (sp != pid) continue;
                var vol = ctl as ISimpleAudioVolume;
                if (vol == null) continue;
                Guid ctx = Guid.Empty;
                vol.SetMute(mute, ref ctx);
                hit = true;
            }
            if (!hit)
            {
                var pids = new System.Text.StringBuilder();
                for (int i = 0; i < count && i < 20; i++)
                {
                    IAudioSessionControl c2x; sessions.GetSession(i, out c2x);
                    var cx = c2x as IAudioSessionControl2; uint q; if (cx != null && cx.GetProcessId(out q) == 0) pids.Append(q).Append(",");
                }
                Log("mute miss: sessions=" + count + " pids=" + pids.ToString() + " want=" + pid);
            }
            return hit;
        }
        catch (Exception e) { Log("mute error: " + e.Message); return false; }
    }

    static bool SetDeviceMute(bool mute)
    {
        try
        {
            var en = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
            IMMDevice dev;
            en.GetDefaultAudioEndpoint(0, 1, out dev);
            Guid iid = typeof(IAudioEndpointVolume).GUID;
            object o;
            dev.Activate(ref iid, 0, IntPtr.Zero, out o);
            var vol = (IAudioEndpointVolume)o;
            Guid ctx = Guid.Empty;
            vol.SetMute(mute, ref ctx);
            return true;
        }
        catch (Exception e) { Log("device mute error: " + e.Message); return false; }
    }

    // 只解除"目标进程"的音频会话静音（启动时清理残留用）。
    // 绝不碰其它程序：用户自己静音过的软件保持静音。
    static int UnmuteTargetSessions(string targetName)
    {
        int n = 0;
        uint pid = Native.FindPid(targetName);
        if (pid == 0) return 0;
        try
        {
            var mgr = (IAudioSessionManager2)Manager();
            IAudioSessionEnumerator sessions;
            mgr.GetSessionEnumerator(out sessions);
            int count;
            sessions.GetCount(out count);
            for (int i = 0; i < count; i++)
            {
                IAudioSessionControl ctl;
                sessions.GetSession(i, out ctl);
                var c2 = ctl as IAudioSessionControl2;
                if (c2 == null) continue;
                uint sp;
                c2.GetProcessId(out sp);
                if (sp != pid) continue;
                var vol = ctl as ISimpleAudioVolume;
                if (vol == null) continue;
                Guid ctx = Guid.Empty;
                vol.SetMute(false, ref ctx);
                n++;
            }
        }
        catch (Exception e) { Log("unmute error: " + e.Message); }
        return n;
    }

    // 解除默认设备上所有音频会话的静音（仅 --reset 显式调用）
    static int UnmuteAll()
    {
        int n = 0;
        try
        {
            var mgr = (IAudioSessionManager2)Manager();
            IAudioSessionEnumerator sessions;
            mgr.GetSessionEnumerator(out sessions);
            int count;
            sessions.GetCount(out count);
            for (int i = 0; i < count; i++)
            {
                IAudioSessionControl ctl;
                sessions.GetSession(i, out ctl);
                var vol = ctl as ISimpleAudioVolume;
                if (vol == null) continue;
                Guid ctx = Guid.Empty;
                vol.SetMute(false, ref ctx);
                n++;
            }
        }
        catch (Exception e) { Log("unmute error: " + e.Message); }
        return n;
    }

    // ---------------- 覆盖窗口 ----------------
    static void ShowOverlay(Rectangle r)
    {
        if (overlay == null) overlay = new Overlay();
        if (!overlay.IsHandleCreated) { IntPtr dummy = overlay.Handle; }
        Native.SetWindowPos(overlay.Handle, (IntPtr)(-1), r.X, r.Y, r.Width, r.Height,
            Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
        Native.ShowWindow(overlay.Handle, Native.SW_SHOWNOACTIVATE);
        overlayShown = true;
    }

    static void HideOverlay()
    {
        if (overlayShown && overlay != null && overlay.IsHandleCreated)
        {
            Native.ShowWindow(overlay.Handle, 0);
        }
        overlayShown = false;
    }

    // ---------------- 主循环 ----------------
    static int tickCount = 0;
    static uint gamePid = 0;
    const string GameWindowClass = "teaGfx DirectX Release";

    static void Tick(object sender, EventArgs e)
    {
        try { TickInner(); }
        catch (Exception ex) { Log("TICK ERROR: " + ex.GetType().Name + ": " + ex.Message); }
    }

    static void TickInner()
    {
        if (testMode) return;
        tickCount++;

        if ((DateTime.Now - startedAt).TotalHours > 6)
        {
            Log("6h TTL reached, exiting");
            Cleanup();
            Application.Exit();
            return;
        }

        // 判定"游戏在前台"：优先看窗口类名（中二窗口类 = "teaGfx DirectX Release"），
        // 拿不到进程名也不影响；其次再比对 Toolhelp 找到的 pid。
        IntPtr fg = Native.GetForegroundWindow();
        uint fgPid;
        Native.GetWindowThreadProcessId(fg, out fgPid);

        uint pid = Native.FindPid(target);
        string cls = Native.WindowClass(fg);
        string title = Native.WindowTitle(fg);

        bool byClass = cls.Equals(GameWindowClass, StringComparison.OrdinalIgnoreCase)
                    || cls.IndexOf("teaGfx", StringComparison.OrdinalIgnoreCase) >= 0
                    || title.IndexOf("teaGfx", StringComparison.OrdinalIgnoreCase) >= 0;
        bool byPid = (pid != 0 && fgPid == pid);

        bool focused = fgPid != 0 && (byClass || byPid);
        if (focused) gamePid = fgPid;

        if (tickCount % 20 == 0)
        {
            Log("hb: targetPid=" + pid + " fgPid=" + fgPid + " byClass=" + byClass + " byPid=" + byPid
                + " focused=" + focused + " overlay=" + overlayShown + " cls='" + cls + "' title='" + title + "'");
        }

        if (focused && !overlayShown)
        {
            Rectangle r = Rectangle.Empty;
            try
            {
                Native.RECT rc;
                if (Native.GetWindowRect(fg, out rc))
                    r = new Rectangle(rc.Left, rc.Top, rc.Right - rc.Left, rc.Bottom - rc.Top);
            }
            catch { }
            if (r.Width <= 0 || r.Height <= 0)
                r = new Rectangle(0, 0, Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);

            ShowOverlay(r);
            if (muted) { SetGameMute(gamePid, false); if (muteDevice) SetDeviceMute(false); muted = false; }
            Log("focused -> overlay shown " + r.Width + "x" + r.Height);
        }
        else if (!focused && overlayShown)
        {
            HideOverlay();
            bool hit = gamePid != 0 && SetGameMute(gamePid, true);
            if (!hit && muteDevice) hit = SetDeviceMute(true);
            muted = hit;
            Log("unfocused -> overlay hidden, mute=" + hit);
        }
    }

    static void Cleanup()
    {
        HideOverlay();
        try { if (gamePid != 0) SetGameMute(gamePid, false); if (muteDevice) SetDeviceMute(false); } catch { }
        try { if (overlay != null && overlay.IsHandleCreated) overlay.Dispose(); } catch { }
    }

    // 供覆盖窗口热键调用
    public static void Shutdown()
    {
        Cleanup();
        Application.Exit();
    }

    [STAThread]
    static void Main(string[] args)
    {
        foreach (string a in args)
        {
            if (a == "--test") testMode = true;
            else if (a == "--mute-device") muteDevice = true;
            else if (!a.StartsWith("--")) target = a;
        }

        Native.SetProcessDPIAware();   // 关闭 DPI 虚拟化，保证覆盖窗口能盖满 1920x1080
        int cleared = UnmuteTargetSessions(target);   // 只清理目标进程自己的残留静音，不碰其它程序
        if (cleared > 0) Log("startup: cleared mute on " + cleared + " target session(s)");
        Log("start: watching '" + target + "' test=" + testMode + " muteDevice=" + muteDevice);
        AppDomain.CurrentDomain.ProcessExit += delegate { Cleanup(); };

        overlay = new Overlay();
        try
        {
            IntPtr handle = overlay.Handle;
            Native.RegisterHotKey(handle, 1, Native.MOD_CONTROL | Native.MOD_ALT, 0x51);
            Log("overlay handle ok (hwnd=" + handle + ")");
        }
        catch (Exception ex)
        {
            Log("OVERLAY INIT FAILED: " + ex.GetType().Name + ": " + ex.Message);
            overlay = null;
        }

        // 用最简单的消息泵 + 轮询循环（WinForms Timer 在某些环境下不触发，已弃用）
        if (Array.IndexOf(args, "--reset") >= 0)
        {
            int n = UnmuteAll();
            Log("reset: unmuted " + n + " sessions");
            return;
        }

        if (testMode)
        {
            DateTime showAt = DateTime.Now.AddSeconds(1);
            DateTime hideAt = DateTime.MaxValue;
            bool shown = false;
            Log("TEST armed, will show overlay in 1s");
            while (true)
            {
                Application.DoEvents();
                if (!shown && DateTime.Now >= showAt)
                {
                    ShowOverlay(new Rectangle(0, 0, 360, 360));
                    shown = true;
                    hideAt = DateTime.Now.AddSeconds(6);
                    Log("TEST overlay shown at 0,0 360x360");
                }
                if (shown && DateTime.Now >= hideAt)
                {
                    HideOverlay();
                    Log("TEST overlay hidden, exiting");
                    break;
                }
                System.Threading.Thread.Sleep(50);
            }
            return;
        }

        Log("entering main loop");
        while (true)
        {
            Application.DoEvents();
            TickInner();
            System.Threading.Thread.Sleep(120);
        }
    }
}
