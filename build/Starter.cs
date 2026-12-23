// The one-file starter: unpacks the app that is inside this program into the user's own folder (once per version, and again
// when files went missing), starts its engine with the Python that comes along, opens the page in the default browser and
// stops the engine again when this window is closed. Built with the C# compiler that is part of Windows (C# 5, .NET Framework 4.x), so nothing has to be
// installed to build it or to run it. GNU GPL v3, like the app it starts.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle(Build.Name)]
[assembly: AssemblyProduct(Build.Name)]
[assembly: AssemblyDescription(Build.Name + ": a modified version of Save Garage by NotHGM, not the official app")]
[assembly: AssemblyCopyright("Based on Save Garage by NotHGM (https://github.com/NotHGM/save-garage), GNU GPL v3")]
[assembly: AssemblyVersion(Build.FileVersion)]
[assembly: AssemblyFileVersion(Build.FileVersion)]

internal static class Program
{
    // --folder <path>: keep the app and its data there instead of the user's folder; --no-browser: don't open the page (tests)
    public static string Home;
    public static bool Browser = true;

    [STAThread]
    private static int Main(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--folder" && i + 1 < args.Length) Home = Path.GetFullPath(args[++i]);
            else if (args[i] == "--no-browser") Browser = false;
        }
        if (Home == null)
            Home = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Build.Folder);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if (!Environment.Is64BitOperatingSystem || Environment.OSVersion.Version.Major < 10)
        {
            MessageBox.Show(Build.Name + " needs Windows 10 or 11 (64-bit).", Build.Name);
            return 1;
        }
        // one at a time for each folder: a second double-click opens the page of the one that runs
        string id = Build.Folder + "-" + Hash(Home.ToLowerInvariant());
        bool first;
        using (var one = new Mutex(true, "Local\\" + id, out first))
        using (var show = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\" + id + "-show"))
        {
            if (!first) { show.Set(); return 0; }
            Application.Run(new MainWindow(show));
            GC.KeepAlive(one);
        }
        return 0;
    }

    private static string Hash(string s)
    {
        using (var h = System.Security.Cryptography.SHA256.Create())
            return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(s)), 0, 6).Replace("-", "");
    }
}

/// <summary>Something that stops the start, said in plain words; Details is for the box below it. Fresh: new files may help.</summary>
internal sealed class StartProblem : Exception
{
    public readonly string Details;
    public readonly bool Fresh;
    public StartProblem(string message, string details, bool fresh = false) : base(message) { Details = details ?? ""; Fresh = fresh; }
}

/// <summary>The app's files: inside this program as a zip, in the user's folder once unpacked.</summary>
internal static class Files
{
    public static string App { get { return Path.Combine(Program.Home, "app"); } }
    public static string Data { get { return Path.Combine(Program.Home, "data"); } }
    private static string Mark(string folder) { return Path.Combine(folder, "build-id.txt"); }

    private static ZipArchive Package() { return new ZipArchive(Assembly.GetExecutingAssembly().GetManifestResourceStream("app.zip"), ZipArchiveMode.Read); }

    public static bool SameVersion
    {
        get
        {
            try { return File.ReadAllText(Mark(App)).Trim() == Build.Id; }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }
    }

    /// <summary>Whether every file of the package is there with its full size. A virus scanner or a cleaning tool can take single
    /// files away; the app is unpacked again then.</summary>
    public static bool Ready
    {
        get
        {
            if (!SameVersion) return false;
            try
            {
                using (var zip = Package())
                    foreach (var e in zip.Entries)
                    {
                        var f = new FileInfo(Path.Combine(App, e.FullName));
                        if (!f.Exists || f.Length != e.Length) return false;
                    }
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }
    }

    /// <summary>Unpack into app.new first and swap at the end, so a start cut short never leaves half an app.</summary>
    public static void Unpack(Action<int> percent)
    {
        string fresh = App + ".new", old = App + ".old";
        try
        {
            Directory.CreateDirectory(Program.Home);
            Directory.CreateDirectory(Data);
            Remove(fresh);
            Directory.CreateDirectory(fresh);
            string root = Path.GetFullPath(fresh) + Path.DirectorySeparatorChar;
            using (var zip = Package())
            {
                int n = 0, shown = -1;
                foreach (var e in zip.Entries)
                {
                    string to = Path.GetFullPath(Path.Combine(fresh, e.FullName));
                    if (!to.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new IOException("unexpected name in the package: " + e.FullName);
                    if (e.FullName.EndsWith("/")) { Directory.CreateDirectory(to); continue; }
                    Directory.CreateDirectory(Path.GetDirectoryName(to));
                    using (var from = e.Open())
                    using (var file = new FileStream(to, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16))
                        from.CopyTo(file, 1 << 16);
                    int now = (int)(100L * ++n / zip.Entries.Count);
                    if (now != shown) percent(shown = now);
                }
            }
            File.WriteAllText(Mark(fresh), Build.Id);
            Remove(old);
            if (Directory.Exists(App)) Move(App, old);
            Move(fresh, App);
            try { Remove(old); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
        catch (InvalidDataException e) { throw new StartProblem("This file is damaged. Download it again.", e.Message); }
        catch (UnauthorizedAccessException e) { throw new StartProblem("The app couldn't be put in its folder. An antivirus may be holding it back.", e.Message + "\r\n" + Program.Home); }
        catch (IOException e) { throw new StartProblem("The app couldn't be unpacked. Check that the drive has at least 500 MB free, then try again.", e.Message + "\r\n" + Program.Home); }
    }

    private static void Remove(string folder) { if (Directory.Exists(folder)) Directory.Delete(folder, true); }

    // a virus scanner can hold a fresh folder for a moment
    private static void Move(string from, string to)
    {
        for (int i = 0; ; i++)
        {
            try { Directory.Move(from, to); return; }
            catch (IOException) { if (i >= 20) throw; }
            catch (UnauthorizedAccessException) { if (i >= 20) throw; }
            Thread.Sleep(500);
        }
    }
}

/// <summary>The engine: app\python\python.exe app\engine\main.py on this computer only. It ends with this program, however
/// that ends, because it watches the pipe it gets as its standard input (SAVEGARAGE_LIFELINE).</summary>
internal sealed class Engine
{
    private Process p;
    private readonly Queue<string> tail = new Queue<string>();
    private StreamWriter log;
    public int Port;
    public string Address { get { return "http://127.0.0.1:" + Port.ToString(CultureInfo.InvariantCulture) + "/"; } }
    public bool Running { get { return p != null && !p.HasExited; } }

    // The same port every time when it is free: the browser keeps the page's own settings by address
    private static int PickPort()
    {
        foreach (int want in new[] { 7391, 7392, 7394, 7395, 0 })
        {
            try
            {
                var l = new TcpListener(IPAddress.Loopback, want);
                l.ExclusiveAddressUse = true;
                l.Start();
                int got = ((IPEndPoint)l.LocalEndpoint).Port;
                l.Stop();
                return got;
            }
            catch (SocketException) { }
        }
        throw new StartProblem("No free address was found on this computer. Restart it, then try again.", "");
    }

    public void Start()
    {
        Port = PickPort();
        var i = new ProcessStartInfo(Path.Combine(Files.App, "python", "python.exe"), "\"" + Path.Combine(Files.App, "engine", "main.py") + "\"");
        i.WorkingDirectory = Files.App;
        i.UseShellExecute = false;
        i.CreateNoWindow = true;
        i.RedirectStandardInput = i.RedirectStandardOutput = i.RedirectStandardError = true;
        i.StandardOutputEncoding = i.StandardErrorEncoding = Encoding.UTF8;
        var gone = new List<string>();
        foreach (string k in i.EnvironmentVariables.Keys) if (k.StartsWith("savegarage_", StringComparison.OrdinalIgnoreCase)) gone.Add(k);
        foreach (string k in gone) i.EnvironmentVariables.Remove(k);
        i.EnvironmentVariables["SAVEGARAGE_DESKTOP"] = "1";
        i.EnvironmentVariables["SAVEGARAGE_DATA"] = Files.Data;
        i.EnvironmentVariables["SAVEGARAGE_NO_BROWSER"] = "1";
        i.EnvironmentVariables["SAVEGARAGE_LIFELINE"] = "stdin";
        i.EnvironmentVariables["SAVEGARAGE_PORT"] = Port.ToString(CultureInfo.InvariantCulture);
        try
        {
            Directory.CreateDirectory(Files.Data);
            log = new StreamWriter(new FileStream(Path.Combine(Files.Data, "starter.log"), FileMode.Create, FileAccess.Write, FileShare.ReadWrite), new UTF8Encoding(false));
            log.AutoFlush = true;
        }
        catch (IOException) { log = null; }
        catch (UnauthorizedAccessException) { log = null; }
        p = new Process();
        p.StartInfo = i;
        p.OutputDataReceived += Line;
        p.ErrorDataReceived += Line;
        try { p.Start(); }
        catch (Win32Exception e) { p = null; throw new StartProblem("The app couldn't be started. An antivirus may have blocked it.", e.Message + "\r\n" + i.FileName, true); }
        p.BeginOutputReadLine();
        p.BeginErrorReadLine();
        try { File.WriteAllText(Path.Combine(Files.Data, "address.txt"), Address); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    private void Line(object sender, DataReceivedEventArgs e)
    {
        if (e.Data == null) return;
        lock (tail)
        {
            tail.Enqueue(e.Data);
            while (tail.Count > 40) tail.Dequeue();
            try { if (log != null) log.WriteLine(DateTime.Now.ToString("HH:mm:ss ", CultureInfo.InvariantCulture) + e.Data); } catch (IOException) { } catch (ObjectDisposedException) { }
        }
    }

    private string Tail() { lock (tail) return string.Join("\r\n", tail.ToArray()); }

    public void WaitReady()
    {
        for (var t = Stopwatch.StartNew(); ; )
        {
            if (!Running) { Thread.Sleep(300); throw new StartProblem("The app stopped while it was starting.", Tail(), true); }
            if (Ask("api/state", 4000) != null) return;
            if (t.Elapsed.TotalSeconds > 150) { Stop(); throw new StartProblem("The app didn't answer in time. Restart the computer, then try again.", Tail()); }
            Thread.Sleep(250);
        }
    }

    private string Ask(string what, int ms)
    {
        try
        {
            var r = (HttpWebRequest)WebRequest.Create(Address + what);
            r.Proxy = null;
            r.Timeout = r.ReadWriteTimeout = ms;
            using (var a = r.GetResponse())
            using (var s = new StreamReader(a.GetResponseStream(), Encoding.UTF8))
                return s.ReadToEnd();
        }
        catch (WebException) { return null; }
        catch (IOException) { return null; }
    }

    /// <summary>Whether it talks to a PS5 or works on a save right now.</summary>
    public bool Busy
    {
        get
        {
            string s = Running ? Ask("api/state", 4000) : null;
            int j = s == null ? -1 : s.IndexOf("\"job\"", StringComparison.Ordinal);
            return j >= 0 && s.IndexOf("\"status\": \"running\"", j, Math.Min(400, s.Length - j), StringComparison.Ordinal) >= 0;
        }
    }

    public int Code { get { return p == null || !p.HasExited ? -1 : p.ExitCode; } }

    public void Stop()
    {
        if (p == null) return;
        try { p.StandardInput.Close(); } catch (IOException) { } catch (InvalidOperationException) { }
        try { if (!p.WaitForExit(8000)) p.Kill(); } catch (InvalidOperationException) { } catch (Win32Exception) { }
    }
}

internal sealed class MainWindow : Form
{
    private static readonly Color Back = Color.FromArgb(18, 18, 24), Fore = Color.FromArgb(240, 240, 245), Dim = Color.FromArgb(160, 162, 176),
        Accent = Color.FromArgb(255, 138, 61), Card = Color.FromArgb(30, 31, 41);
    private readonly Engine engine = new Engine();
    private readonly EventWaitHandle show;
    private readonly Label title = new Label(), text = new Label(), note = new Label();
    private readonly ProgressBar bar = new ProgressBar();
    private readonly Button open = new Button(), quit = new Button();
    private readonly LinkLabel help = new LinkLabel(), source = new LinkLabel();
    private readonly TextBox details = new TextBox();
    private readonly System.Windows.Forms.Timer watch = new System.Windows.Forms.Timer();
    private bool ready, closing;

    public MainWindow(EventWaitHandle show)
    {
        this.show = show;
        SuspendLayout();
        Text = Build.Name;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch (ArgumentException) { }
        Font = new Font("Segoe UI", 10f);
        BackColor = Back;
        ForeColor = Fore;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        title.SetBounds(24, 20, 412, 34);
        title.Font = new Font("Segoe UI Semibold", 15f);
        text.SetBounds(24, 58, 412, 66);
        text.ForeColor = Dim;
        bar.SetBounds(24, 132, 412, 8);
        bar.Style = ProgressBarStyle.Marquee;
        details.SetBounds(24, 118, 412, 62);
        details.Multiline = details.ReadOnly = true;
        details.ScrollBars = ScrollBars.Vertical;
        details.BackColor = Card;
        details.ForeColor = Dim;
        details.BorderStyle = BorderStyle.FixedSingle;
        details.Font = new Font("Consolas", 8.5f);
        details.Visible = false;
        Style(open, "Open the page", Accent, Color.FromArgb(20, 14, 8));
        Style(quit, "Close " + Build.Name, Card, Fore);
        open.Enabled = false;
        note.SetBounds(24, 212, 412, 20);
        note.Font = new Font("Segoe UI", 8.25f);
        note.ForeColor = Dim;
        note.Text = "Modified version of Save Garage by NotHGM. Not the official app.";
        source.SetBounds(24, 234, 412, 20);
        Link(source, "The original: ", "github.com/NotHGM/save-garage");
        help.SetBounds(24, 256, 412, 20);
        Link(help, "Help and new versions: ", Build.Home);
        open.SetBounds(24, 156, 200, 40);
        quit.SetBounds(236, 156, 200, 40);
        open.Click += delegate { OpenPage(); };
        quit.Click += delegate { Close(); };
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(460, 290);
        Controls.AddRange(new Control[] { title, text, bar, details, open, quit, note, source, help });
        ResumeLayout(false);
        PerformLayout();
        Say("Starting " + Build.Name, "One moment…");
        watch.Interval = 700;
        watch.Tick += delegate { Look(); };
        Shown += delegate { ThreadPool.QueueUserWorkItem(delegate { Run(); }); watch.Start(); };
        FormClosing += Leaving;
    }

    private static void Style(Button b, string label, Color back, Color fore)
    {
        b.Text = label;
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = back;
        b.ForeColor = fore;
        b.Font = new Font("Segoe UI Semibold", 10f);
        b.Cursor = Cursors.Hand;
    }

    private static void Link(LinkLabel l, string before, string address)
    {
        l.Font = new Font("Segoe UI", 8.25f);
        l.ForeColor = Dim;
        l.Text = before + address;
        l.LinkColor = l.ActiveLinkColor = l.VisitedLinkColor = Accent;
        l.LinkArea = new LinkArea(before.Length, address.Length);
        l.LinkClicked += delegate { Go("https://" + address); };
    }

    private void Say(string head, string body) { title.Text = head; text.Text = body; }

    private void Ui(Action a) { try { if (!IsDisposed && IsHandleCreated) BeginInvoke(a); } catch (InvalidOperationException) { } }

    private void Run()
    {
        try
        {
            for (int round = 0; ; round++)
            {
                if (round > 0 || !Files.Ready)
                {
                    string why = round > 0 ? "That didn't work. Trying once more with fresh files." : Files.SameVersion ? "Some files were missing. Putting them back."
                        : Directory.Exists(Files.App) ? "Setting up the new version. Your saves and settings stay." : "Setting itself up. This happens only the first time.";
                    Ui(delegate { Say("Starting " + Build.Name, why); });
                    Files.Unpack(delegate(int n) { Ui(delegate { bar.Style = ProgressBarStyle.Continuous; bar.Value = Math.Min(100, n); }); });
                }
                Ui(delegate { bar.Style = ProgressBarStyle.Marquee; Say("Starting " + Build.Name, "One moment…"); });
                if (closing) return;
                try { engine.Start(); engine.WaitReady(); break; }
                catch (StartProblem e) { if (closing) return; if (round > 0 || !e.Fresh) throw; }
            }
            Ui(delegate
            {
                ready = true;
                bar.Visible = false;
                open.Enabled = true;
                Say(Build.Name + " is running", "The page is open in your browser. Keep this window open while you use it. Closing it stops " + Build.Name + ".");
                if (Program.Browser) OpenPage();
            });
        }
        catch (StartProblem e) { Ui(delegate { Failed(e.Message, e.Details); }); }
        catch (Exception e) { Ui(delegate { Failed("Something unexpected stopped the start.", e.ToString()); }); }
    }

    private void Failed(string message, string more)
    {
        if (closing) return;
        bar.Visible = false;
        open.Visible = false;
        details.Text = more;
        details.Visible = more.Length > 0;
        if (details.Visible) quit.Top = details.Bottom + quit.Height / 3;
        note.Visible = source.Visible = !details.Visible;
        if (details.Visible) help.Top = quit.Bottom + quit.Height / 3;
        Say(Build.Name + " couldn't start", message);
    }

    private void OpenPage() { if (ready) Go(engine.Address); }

    private static void Go(string address)
    {
        try { Process.Start(new ProcessStartInfo(address) { UseShellExecute = true }); }
        catch (Win32Exception) { MessageBox.Show("Open this address in your browser:\r\n\r\n" + address, Build.Name); }
    }

    // a second double-click asks for the page; Quit on the page ends the engine, and this window with it
    private void Look()
    {
        if (show.WaitOne(0))
        {
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Activate();
            if (Program.Browser) OpenPage();
        }
        if (ready && !engine.Running)
        {
            ready = false;
            if (engine.Code == 0) Close();
            else Failed("The app stopped unexpectedly. Close this window and start it again. Your saves are safe.", "");
        }
    }

    private void Leaving(object sender, FormClosingEventArgs e)
    {
        if (ready && e.CloseReason == CloseReason.UserClosing && engine.Busy
            && MessageBox.Show(Build.Name + " is still working, maybe with your PS5. Stop it anyway?", Build.Name, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            e.Cancel = true;
            return;
        }
        closing = true;
        watch.Stop();
        Hide();
        engine.Stop();
    }
}
