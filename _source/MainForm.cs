using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace wib
{
    public partial class MainForm : Form
    {
        // Images are always saved next to the executable, no matter from where it has been started
        readonly string downloadPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "__Output");
        readonly string version = typeof(MainForm).Assembly.GetName().Version.ToString(2);
        CancellationTokenSource cancellation = null;

        ////////////////////////////////////////////////////
        /// Construction of the Main Form
        ////////////////////////////////////////////////////
        public MainForm()
        {
            InitializeComponent();
            label_version.Text = "Version " + version + "  ·  Open source software by";
            toggle_hires.Text = "HiRes only (at least " + ImageDownloader.HiResMinWidth + " px wide)";
            if (!CheckWriteAccess())
            {
                MessageBox.Show("There is no write access to this folder:\n" + AppDomain.CurrentDomain.BaseDirectory
                    + "\n\nPlease move the program to another folder or start it as administrator.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
            }
            AddToLog("Enter the address of a website and press Start.", LogKind.Info);
            AddToLog("Images are saved in: " + downloadPath, LogKind.Info);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.UseDarkTitleBar(this);
            Theme.UseDarkScrollBars(status_textbox);
            Theme.SetHint(text_url, "https://example.com/gallery");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel && cancellation != null) { cancellation.Cancel(); }
        }

        ////////////////////////////////////////////////////
        /// Create the output folder and check if it is writable
        ////////////////////////////////////////////////////
        bool CheckWriteAccess()
        {
            try
            {
                Directory.CreateDirectory(downloadPath);
                string testFile = Path.Combine(downloadPath, Path.GetRandomFileName());
                using (File.Create(testFile, 1, FileOptions.DeleteOnClose)) { }
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { return false; }
        }

        ////////////////////////////////////////////////////
        /// Start the download
        ////////////////////////////////////////////////////
        async void start_button_Click(object sender, EventArgs e)
        {
            Uri url;
            if (!ImageDownloader.TryParseUrl(text_url.Text, out url))
            {
                label_status.Text = "Please enter a valid website address";
                AddToLog(text_url.Text.Trim().Length == 0 ? "Please enter a website address first."
                    : "This is not a valid website address: " + text_url.Text.Trim(), LogKind.Error);
                text_url.Focus();
                text_url.SelectAll();
                return;
            }

            text_url.Text = url.OriginalString;
            AddToLog("", LogKind.Info);
            AddToLog("Searching " + url + (toggle_sublinks.Checked ? " and its sublinks" : ""), LogKind.Info);
            label_status.Text = "Loading website...";
            label_counter.Text = "";

            cancellation = new CancellationTokenSource();
            SetRunning(true);
            try
            {
                // Progress runs ShowProgress in the window thread, in the same order as reported
                ImageDownloader downloader = new ImageDownloader(url, toggle_sublinks.Checked, toggle_hires.Checked,
                    downloadPath, version, new Progress<DownloadProgress>(ShowProgress), cancellation.Token);
                DownloadSummary summary = await Task.Run(() => downloader.Run());
                ShowSummary(summary);
            }
            catch (Exception ex)
            {
                label_status.Text = "Stopped because of an unexpected error";
                AddToLog("Unexpected error: " + ex.Message, LogKind.Error);
            }
            finally
            {
                cancellation.Dispose();
                cancellation = null;
                SetRunning(false);
            }
        }

        ////////////////////////////////////////////////////
        /// Stop the download
        ////////////////////////////////////////////////////
        void stop_button_Click(object sender, EventArgs e)
        {
            if (cancellation == null) { return; }
            stop_button.Enabled = false;
            label_status.Text = "Stopping...";
            cancellation.Cancel();
        }

        void SetRunning(bool running)
        {
            bool hadFocus = start_button.Focused || stop_button.Focused;
            text_url.ReadOnly = running;
            text_url.ForeColor = running ? Theme.TextMuted : Theme.Text;
            toggle_sublinks.Enabled = !running;
            toggle_hires.Enabled = !running;
            start_button.Enabled = !running;
            stop_button.Enabled = running;
            if (running) { progress_bar.Value = 0; }
            progress_bar.Busy = running;
            if (hadFocus) { (running ? stop_button : start_button).Focus(); }
        }

        ////////////////////////////////////////////////////
        /// Display progress and result
        ////////////////////////////////////////////////////
        void ShowProgress(DownloadProgress progress)
        {
            if (IsDisposed) { return; }
            AddToLog(progress.Message, progress.Kind);
            if (cancellation == null || cancellation.IsCancellationRequested) { return; }

            progress_bar.Busy = progress.Total == 0;
            progress_bar.Value = progress.Total == 0 ? 0 : (double)progress.Done / progress.Total;
            label_status.Text = progress.Phase == DownloadPhase.Searching ? "Searching sublinks..." : "Downloading images...";
            label_counter.Text = progress.Total == 0 ? "" : progress.Done + " / " + progress.Total;
        }

        void ShowSummary(DownloadSummary summary)
        {
            if (IsDisposed) { return; }
            string counts = summary.Saved + " saved";
            if (summary.Skipped > 0) { counts += ", " + summary.Skipped + " skipped"; }
            if (summary.Failed > 0) { counts += ", " + summary.Failed + " failed"; }

            string result;
            LogKind kind;
            if (summary.Cancelled) { result = "Stopped: " + counts; kind = LogKind.Warning; }
            else if (!summary.PageLoaded) { result = "The website could not be loaded"; kind = LogKind.Error; }
            else if (summary.Found == 0) { result = "No images found"; kind = LogKind.Warning; }
            else { result = "Finished: " + counts; kind = summary.Saved > 0 ? LogKind.Success : LogKind.Warning; }

            label_status.Text = result;
            label_counter.Text = "";
            AddToLog(result, kind);
        }

        void AddToLog(string text, LogKind kind)
        {
            Color color = Theme.Info;
            if (kind == LogKind.Success) { color = Theme.Success; }
            else if (kind == LogKind.Warning) { color = Theme.Warning; }
            else if (kind == LogKind.Error) { color = Theme.Error; }

            status_textbox.Select(status_textbox.TextLength, 0);
            status_textbox.SelectionColor = color;
            status_textbox.AppendText((status_textbox.TextLength == 0 ? "" : "\n") + text);
            status_textbox.ScrollToCaret();
        }

        ////////////////////////////////////////////////////
        /// Other events of the window
        ////////////////////////////////////////////////////
        void text_url_Enter(object sender, EventArgs e) { url_card.BorderColor = Theme.Accent; }

        void text_url_Leave(object sender, EventArgs e) { url_card.BorderColor = Theme.Border; }

        void url_card_Click(object sender, EventArgs e) { text_url.Focus(); }

        void link_website_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { Open("https://bugfish.eu"); }

        void button_openfolder_Click(object sender, EventArgs e)
        {
            try { Directory.CreateDirectory(downloadPath); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("The folder could not be created:\n" + downloadPath, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Open(downloadPath);
        }

        void Open(string target)
        {
            try { using (Process.Start(target)) { } }
            catch (Exception ex) when (ex is Win32Exception || ex is FileNotFoundException)
            {
                MessageBox.Show("Could not open:\n" + target, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
