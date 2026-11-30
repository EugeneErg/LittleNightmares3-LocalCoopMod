// Little Nightmares III на двух любых мониторах (LN3Couch).
// Игра рисует обе половины в одном окне; здесь каждая половина показывается в
// своём окне на своём мониторе миниатюрой DWM (масштабирует видеокарта).
// Состояние экрана сообщает мод: ue4ss/Mods/LN3Couch/split_state.txt
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

public static class Native {
    [StructLayout(LayoutKind.Sequential)] public struct R { public int l, t, r, b; public int W { get { return r - l; } } public int H { get { return b - t; } } }
    [StructLayout(LayoutKind.Sequential)] public struct MI { public int cb; public R m; public R w; public uint f; }
    [StructLayout(LayoutKind.Sequential)] public struct Props { public uint flags; public R dest; public R src; public byte opacity; [MarshalAs(UnmanagedType.Bool)] public bool visible; [MarshalAs(UnmanagedType.Bool)] public bool clientOnly; }
    public delegate bool MP(IntPtr h, IntPtr dc, ref R r, IntPtr d);
    public delegate bool WP(IntPtr h, IntPtr d);
    [DllImport("user32.dll")] public static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr c, MP p, IntPtr d);
    [DllImport("user32.dll")] public static extern bool GetMonitorInfoW(IntPtr h, ref MI m);
    [DllImport("user32.dll")] public static extern bool EnumWindows(WP p, IntPtr d);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassNameW(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out R r);
    [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out R r);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] public static extern IntPtr GetL(IntPtr h, int i);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] public static extern IntPtr SetL(IntPtr h, int i, IntPtr v);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int hh, uint f);
    [DllImport("user32.dll")] public static extern bool SetLayeredWindowAttributes(IntPtr h, uint key, byte alpha, uint f);
    [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr c);
    [DllImport("user32.dll")] public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
    [DllImport("dwmapi.dll")] public static extern int DwmRegisterThumbnail(IntPtr dest, IntPtr src, out IntPtr id);
    [DllImport("dwmapi.dll")] public static extern int DwmUnregisterThumbnail(IntPtr id);
    [DllImport("dwmapi.dll")] public static extern int DwmUpdateThumbnailProperties(IntPtr id, ref Props p);

    public static List<MI> Monitors() {
        var l = new List<MI>();
        EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, delegate(IntPtr h, IntPtr dc, ref R r, IntPtr d) {
            var m = new MI(); m.cb = Marshal.SizeOf(typeof(MI)); if (GetMonitorInfoW(h, ref m)) l.Add(m); return true;
        }, IntPtr.Zero);
        return l;
    }
    public static IntPtr FindUnreal(uint pid) {
        IntPtr f = IntPtr.Zero;
        EnumWindows(delegate(IntPtr h, IntPtr d) {
            uint p; GetWindowThreadProcessId(h, out p);
            if (p == pid && IsWindowVisible(h)) { var s = new StringBuilder(64); GetClassNameW(h, s, 64); if (s.ToString() == "UnrealWindow") { f = h; return false; } }
            return true;
        }, IntPtr.Zero);
        return f;
    }
}

public class Overlay : Form {
    readonly bool clickThrough; readonly Native.R area; IntPtr thumb = IntPtr.Zero; IntPtr source = IntPtr.Zero; string last = "";
    public Overlay(Native.R a, bool through) {
        area = a; clickThrough = through;
        FormBorderStyle = FormBorderStyle.None; BackColor = Color.Black; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; AutoScaleMode = AutoScaleMode.None; Text = "LN3Screens";
    }
    protected override bool ShowWithoutActivation { get { return true; } }
    protected override CreateParams CreateParams { get { var c = base.CreateParams; c.ExStyle |= 0x08000000 | 0x80 | 0x8; if (clickThrough) c.ExStyle |= 0x80000 | 0x20; return c; } }
    protected override void WndProc(ref Message m) { if (m.Msg == 0x21) { m.Result = (IntPtr)3; return; } base.WndProc(ref m); }
    public void Up() {
        if (!Visible) { Show(); if (clickThrough) Native.SetLayeredWindowAttributes(Handle, 0, 255, 2); }
        Native.SetWindowPos(Handle, (IntPtr)(-1), area.l, area.t, area.W, area.H, 0x0010 | 0x0040);
    }
    public void Down() { if (Visible) Hide(); }
    public Native.R Area { get { return area; } }
    // надпись посередине, пока показывать нечего
    string text = null;
    public void Message(string t) { if (text == t) return; Drop(); text = t; Invalidate(); }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        if (string.IsNullOrEmpty(text)) return;
        using (var f = new Font("Segoe UI", Math.Max(12f, area.H / 24f), FontStyle.Regular, GraphicsUnit.Pixel))
            TextRenderer.DrawText(e.Graphics, text, f, new Rectangle(0, 0, area.W, area.H), Color.FromArgb(210, 210, 210), Color.Black,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
    }
    // показать часть src (в точках окна-источника) с сохранением пропорций
    // cover: без полей — лишнее по краям обрезается (середина остаётся)
    public int View(IntPtr src, Native.R part, bool cover) {
        if (text != null) { text = null; Invalidate(); }
        if (cover) {
            double c = Math.Max((double)area.W / part.W, (double)area.H / part.H);
            int sw = Math.Min(part.W, (int)Math.Round(area.W / c)), sh = Math.Min(part.H, (int)Math.Round(area.H / c));
            int x = part.l + (part.W - sw) / 2, y = part.t + (part.H - sh) / 2;
            part = new Native.R { l = x, t = y, r = x + sw, b = y + sh };
        }
        if (src != source || thumb == IntPtr.Zero) { Drop(); int hr = Native.DwmRegisterThumbnail(Handle, src, out thumb); if (hr != 0) { thumb = IntPtr.Zero; return hr; } source = src; last = ""; }
        string sig = part.l + "," + part.t + "," + part.r + "," + part.b;
        if (sig == last) return 0;
        double k = Math.Min((double)area.W / part.W, (double)area.H / part.H);
        int w = (int)Math.Round(part.W * k), h = (int)Math.Round(part.H * k);
        var p = new Native.Props(); p.flags = 1 | 2 | 4 | 8 | 16;
        p.dest.l = (area.W - w) / 2; p.dest.t = (area.H - h) / 2; p.dest.r = p.dest.l + w; p.dest.b = p.dest.t + h;
        p.src = part; p.opacity = 255; p.visible = true; p.clientOnly = true;
        int r = Native.DwmUpdateThumbnailProperties(thumb, ref p);
        if (r == 0) last = sig;
        return r;
    }
    public void Drop() { if (thumb != IntPtr.Zero) { Native.DwmUnregisterThumbnail(thumb); thumb = IntPtr.Zero; source = IntPtr.Zero; last = ""; } }
    protected override void OnHandleDestroyed(EventArgs e) { Drop(); base.OnHandleDestroyed(e); }
}

public class Screens : ApplicationContext {
    readonly Action<string> say; readonly string stateFile; readonly Native.R home; readonly int w, h; readonly bool fill;
    readonly Overlay o1, o2; readonly Timer timer = new Timer(); readonly DateTime start = DateTime.Now;
    Process game; IntPtr hwnd; string state = "off", raw = "off"; DateTime rawAt = DateTime.Now; int fixes; string target = ""; int errs; bool wasUp;
    DateTime nextPlace = DateTime.MinValue, calmUntil = DateTime.MinValue; bool wasIcon, wasFg = true, everFg;
    public static readonly string WaitText = Wait4(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
    static string Wait4(string lang) {
        switch (lang) {
            case "ru": return "Ожидание начала игры";
            case "uk": return "Очікування початку гри";
            case "de": return "Warten auf den Spielbeginn";
            case "fr": return "En attente du début de la partie";
            case "es": return "Esperando el inicio del juego";
            case "it": return "In attesa dell'inizio del gioco";
            case "pl": return "Oczekiwanie na rozpoczęcie gry";
            case "pt": return "Aguardando o início do jogo";
            case "tr": return "Oyunun başlaması bekleniyor";
            default: return "Waiting for the game to start";
        }
    }
    public Screens(Native.R a1, Native.R a2, Native.R homeRect, int halfW, int halfH, bool noBars, string file, Action<string> log) {
        home = homeRect; w = halfW; h = halfH; fill = noBars; stateFile = file; say = log;
        o1 = new Overlay(a1, true); o2 = new Overlay(a2, false);
        timer.Interval = 50; timer.Tick += delegate { try { Step(); } catch (Exception e) { if (errs++ < 5) say("error: " + e.Message); } };
        timer.Start();
        Wait();   // второе окно — сразу
    }
    // окно игры обычное, на своём мониторе (мышь точная): меню, загрузка, ролик, до кооператива
    bool Normal() { return state == "off" || state == "mirror" || state == "menu"; }
    Overlay Far() { return o1.Area.l == home.l && o1.Area.t == home.t ? o2 : o1; }
    void Wait() {
        var f = Far(); (f == o1 ? o2 : o1).Down();
        f.Message(WaitText); if (!f.Visible) f.Up();
        wasUp = true;
    }
    string ReadState() {
        try { using (var f = new FileStream(stateFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) using (var r = new StreamReader(f)) { string s = r.ReadToEnd().Trim(); return s == "" ? raw : s; } }
        catch (FileNotFoundException) { return "off"; } catch (IOException) { return raw; }
    }
    // части окна для первого и второго монитора
    public static void Parts(string st, int cw, int ch, out Native.R p1, out Native.R p2) {
        var top = new Native.R { l = 0, t = 0, r = cw, b = ch / 2 }; var bot = new Native.R { l = 0, t = ch / 2, r = cw, b = ch / 2 * 2 };
        if (st == "split p2first") { p1 = bot; p2 = top; return; }
        if (st.StartsWith("split")) { p1 = top; p2 = bot; return; }
        if (st == "shared" || st == "menu") { int ph = Math.Min(ch, cw * 9 / 16), y = (ch - ph) / 2; p1 = p2 = new Native.R { l = 0, t = y, r = cw, b = y + ph }; return; }
        p1 = p2 = new Native.R { l = 0, t = 0, r = cw, b = ch };
    }
    void Place(int x, int y, int ww, int hh, string name) {
        if (target != name) { target = name; fixes = 0; }
        if (fixes >= 30) return;
        long st = Native.GetL(hwnd, -16).ToInt64(), ns = st & ~0x00CF0000L; Native.R r; Native.GetWindowRect(hwnd, out r);
        if (st == ns && r.l == x && r.t == y && r.W == ww && r.H == hh) return;
        if (st != ns) Native.SetL(hwnd, -16, (IntPtr)ns);
        Native.SetWindowPos(hwnd, IntPtr.Zero, x, y, ww, hh, 0x0020 | 0x0010 | 0x0004 | 0x0400);
        fixes++; Native.R n; Native.GetWindowRect(hwnd, out n);
        say(string.Format("game window ({0}, {1}): was {2}x{3}, now {4},{5} {6}x{7}", name, fixes, r.W, r.H, n.l, n.t, n.W, n.H));
        if (fixes == 30) say("the game keeps restoring its window; choose Windowed in the game settings");
    }
    // отметка для мода: помощник работает (мод делит экран сверху и снизу)
    DateTime nextBeat = DateTime.MinValue;
    string BeatFile() { return Path.Combine(Path.GetDirectoryName(Path.GetFullPath(stateFile)), "two_monitors.txt"); }
    void Beat() {
        if (DateTime.Now < nextBeat) return;
        nextBeat = DateTime.Now.AddSeconds(2);
        try { File.WriteAllText(BeatFile(), ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds).ToString()); } catch (Exception) { }
    }
    void Step() {
        Beat();
        if (game == null) {
            Wait();
            foreach (var p in Process.GetProcessesByName("LittleNightmaresIII")) { var q = Native.FindUnreal((uint)p.Id); if (q != IntPtr.Zero) { game = p; hwnd = q; say("game window found, process " + p.Id); } }
            if (game == null) { if ((DateTime.Now - start).TotalSeconds > 120) { say("the game window did not appear within 2 minutes"); ExitThread(); } return; }
        }
        if (game.HasExited || !Native.IsWindow(hwnd)) { say("game closed"); ExitThread(); return; }
        string s = ReadState();
        if (s != raw) { raw = s; rawAt = DateTime.Now; }
        // off — обычное окно; mirror — загрузка или ролик в кооперативе: окно обычное, второй
        // монитор повторяет его. В обычное окно возвращаемся через 3 с, до этого — общая картинка
        double age = (DateTime.Now - rawAt).TotalSeconds;
        if (raw != state) {
            bool leaving = raw == "off" || raw == "mirror", big = !Normal();
            string next = leaving && big && age <= 3 ? "shared" : raw;
            if (next != state) { say("screen: " + state + " -> " + next); state = next; nextPlace = DateTime.MinValue; }
        }
        // свёрнута: ничего не трогаем, миниатюры отпускаем; после разворачивания 3 с ждём
        if (Native.IsIconic(hwnd)) {
            if (!wasIcon) { wasIcon = true; say("game minimized"); Hide2(); o1.Drop(); o2.Drop(); }
            return;
        }
        if (wasIcon) { wasIcon = false; calmUntil = DateTime.Now.AddSeconds(3); say("game restored, waiting 3 s"); }
        bool fg = Native.GetForegroundWindow() == hwnd;
        if (fg) everFg = true;
        if (fg != wasFg) { wasFg = fg; say(fg ? "game active again" : "game not active, active window: " + Who(Native.GetForegroundWindow())); }
        if (DateTime.Now < calmUntil) { Hide2(); return; }
        if (DateTime.Now >= nextPlace) {
            nextPlace = DateTime.Now.AddSeconds(1);
            if (Normal()) Place(home.l, home.t, home.W, home.H, "normal"); else Place(home.l, home.t, w, 2 * h, "two halves");
        }
        // поверх всего — только пока игра активна
        // до кооператива на втором мониторе надпись; переключились на другую программу — убираем
        if (state == "off") { if (fg || !everFg) Wait(); else Hide2(); return; }
        if (!fg) { Hide2(); return; }
        Native.R c; Native.GetClientRect(hwnd, out c); if (c.W < 64 || c.H < 64) return;
        Native.R a, b; Parts(state, c.W, c.H, out a, out b);
        if (state == "mirror" || state == "menu") {
            var far = Far(); var same = far == o1 ? o2 : o1;
            same.Down(); if (!far.Visible) far.Up(); wasUp = true;
            int em = far.View(hwnd, new Native.R { l = 0, t = 0, r = c.W, b = c.H }, false);
            if (em != 0 && errs++ < 5) say(string.Format("DWM: 0x{0:X8}", em));
            return;
        }
        if (!o1.Visible) o1.Up();
        if (!o2.Visible) o2.Up();
        wasUp = true;
        bool cover = fill && state.StartsWith("split");
        int e1 = o1.View(hwnd, a, cover), e2 = o2.View(hwnd, b, cover);
        if ((e1 != 0 || e2 != 0) && errs++ < 5) say(string.Format("DWM: 0x{0:X8} 0x{1:X8}", e1, e2));
    }
    string Who(IntPtr h) {
        if (h == IntPtr.Zero) return "nothing";
        if (o1.IsHandleCreated && h == o1.Handle) return "view window 1";
        if (o2.IsHandleCreated && h == o2.Handle) return "view window 2";
        uint p; Native.GetWindowThreadProcessId(h, out p);
        try { return Process.GetProcessById((int)p).ProcessName; } catch { return "process " + p; }
    }
    void Hide2() { if (wasUp) { o1.Down(); o2.Down(); wasUp = false; } }
    protected override void ExitThreadCore() { timer.Stop(); try { File.Delete(BeatFile()); } catch (Exception) { } o1.Close(); o2.Close(); base.ExitThreadCore(); }
}
