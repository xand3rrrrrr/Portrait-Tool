// Portrait Tool: a real Windows window (own taskbar icon) that hosts portrait-tool.html in WebView2.
using System;
using System.Drawing;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

[assembly: System.Reflection.AssemblyTitle("Portrait Tool")]
[assembly: System.Reflection.AssemblyProduct("Madden 27 Portrait Tool")]

class ToolForm : Form
{
    const string Host = "portrait-tool.local";
    // Updates come from the public GitHub repo. version.json lists each file with its SHA-256.
    const string UpdateBase = "https://raw.githubusercontent.com/xand3rrrrrr/Portrait-Tool/main/";
    readonly string dir = AppDomain.CurrentDomain.BaseDirectory;
    WebView2 web;
    bool exeChanged;
    Label status;

    public ToolForm()
    {
        Text = "Portrait Tool";
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
        Width = 1560; Height = 980; MinimumSize = new Size(1100, 720);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(22, 24, 27);
        status = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(200, 205, 212),
            BackColor = Color.FromArgb(22, 24, 27), Font = new Font("Segoe UI", 13f), Text = "Starting Portrait Tool..." };
        web = new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = Color.FromArgb(22, 24, 27), Visible = false };
        Controls.Add(web); Controls.Add(status); status.BringToFront();
        Shown += async (s, e) => await StartAsync();
    }

    static string Sha(string path)
    {
        using (var h = SHA256.Create()) using (var f = File.OpenRead(path))
            return BitConverter.ToString(h.ComputeHash(f)).Replace("-", "").ToLowerInvariant();
    }
    static string Sha(byte[] b) { using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(b)).Replace("-", "").ToLowerInvariant(); }

    // Checks GitHub for a newer version and replaces changed files. Never stops the tool from opening:
    // no internet, a timeout or a bad download just keeps the current files.
    string CheckForUpdates()
    {
        try { foreach (var old in Directory.GetFiles(dir, "*.old")) File.Delete(old); } catch { }
        // the tool's author keeps this file in their own folder so their unpublished edits are never overwritten
        if (File.Exists(Path.Combine(dir, "NO_AUTO_UPDATE.txt"))) return null;
        try
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2
            string json;
            using (var wc = new TimeoutWebClient(6000)) { wc.Headers["Cache-Control"] = "no-cache"; json = wc.DownloadString(UpdateBase + "version.json?t=" + DateTime.UtcNow.Ticks); }
            var ver = Regex.Match(json, "\"version\"\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
            int changed = 0;
            foreach (Match m in Regex.Matches(json, "\"path\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"sha256\"\\s*:\\s*\"([0-9a-fA-F]{64})\""))
            {
                string rel = m.Groups[1].Value, want = m.Groups[2].Value.ToLowerInvariant();
                if (rel.Contains("..") || Path.IsPathRooted(rel)) continue;
                string local = Path.Combine(dir, rel.Replace('/', '\\'));
                if (File.Exists(local) && Sha(local) == want) continue;
                byte[] data;
                using (var wc = new TimeoutWebClient(60000)) data = wc.DownloadData(UpdateBase + Uri.EscapeUriString(rel) + "?t=" + want);
                if (Sha(data) != want) continue; // incomplete or wrong download: keep the current file
                Directory.CreateDirectory(Path.GetDirectoryName(local));
                // a running exe can be renamed but not overwritten, so move the old file aside first
                if (File.Exists(local)) { var bak = local + ".old"; if (File.Exists(bak)) File.Delete(bak); File.Move(local, bak); }
                File.WriteAllBytes(local, data); changed++;
                if (string.Equals(Path.GetFullPath(local), Path.GetFullPath(Application.ExecutablePath), StringComparison.OrdinalIgnoreCase)) exeChanged = true;
            }
            if (ver.Length > 0) File.WriteAllText(Path.Combine(dir, "version.txt"), ver);
            return changed > 0 ? "Updated to v" + ver : null;
        }
        catch { return null; }
    }

    class TimeoutWebClient : WebClient
    {
        readonly int ms; public TimeoutWebClient(int ms) { this.ms = ms; }
        protected override WebRequest GetWebRequest(Uri a) { var r = base.GetWebRequest(a); r.Timeout = ms; return r; }
    }

    async Task StartAsync()
    {
        status.Text = "Checking for updates...";
        string updated = await Task.Run(() => CheckForUpdates());
        try { var v = File.ReadAllText(Path.Combine(dir, "version.txt")).Trim(); if (v.Length > 0) Text = "Portrait Tool v" + v; } catch { }
        if (updated != null) { status.Text = updated + " - starting..."; await Task.Delay(900); }
        if (exeChanged) { try { System.Diagnostics.Process.Start(Application.ExecutablePath); Close(); return; } catch { } }
        status.Text = "Starting Portrait Tool...";
        string page = Path.Combine(dir, "portrait-tool.html");
        if (!File.Exists(page))
        {
            MessageBox.Show(this, "portrait-tool.html was not found next to this program.\n\nKeep Portrait Tool.exe in the same folder as portrait-tool.html.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close(); return;
        }
        try
        {
            // Keep the browser data (including the downloaded AI model) in AppData, not next to the exe.
            string data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PortraitTool");
            var env = await CoreWebView2Environment.CreateAsync(null, data);
            await web.EnsureCoreWebView2Async(env);
            var cw = web.CoreWebView2;
            cw.SetVirtualHostNameToFolderMapping(Host, dir, CoreWebView2HostResourceAccessKind.Allow);
            cw.Settings.AreDevToolsEnabled = true;
            cw.Settings.IsStatusBarEnabled = false;
            var title = Text; cw.DocumentTitleChanged += (s, e) => { Text = title; };
            // Links to other sites open in the normal browser.
            cw.NewWindowRequested += (s, e) => { e.Handled = true; try { System.Diagnostics.Process.Start(e.Uri); } catch { } };
            // Allow "Save all portraits" (many downloads) and the Paste button without extra prompts.
            cw.PermissionRequested += (s, e) => {
                if (e.PermissionKind == CoreWebView2PermissionKind.MultipleAutomaticDownloads || e.PermissionKind == CoreWebView2PermissionKind.ClipboardRead)
                    e.State = CoreWebView2PermissionState.Allow;
            };
            cw.NavigationCompleted += (s, e) => { status.Visible = false; web.Visible = true; };
            cw.Navigate("https://" + Host + "/portrait-tool.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Portrait Tool needs the Microsoft Edge WebView2 Runtime (built into Windows 10/11).\n\nIf this keeps happening, install it from microsoft.com/edge/webview2 and try again.\n\nDetails: " + ex.Message,
                Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new ToolForm());
    }
}
