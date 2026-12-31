namespace wib
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.layout_main = new System.Windows.Forms.TableLayoutPanel();
            this.layout_header = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox1 = new wib.RoundedPictureBox();
            this.label_title = new System.Windows.Forms.Label();
            this.layout_version = new System.Windows.Forms.FlowLayoutPanel();
            this.label_version = new System.Windows.Forms.Label();
            this.link_website = new System.Windows.Forms.LinkLabel();
            this.button_openfolder = new wib.ModernButton();
            this.layout_url = new System.Windows.Forms.TableLayoutPanel();
            this.url_card = new wib.CardPanel();
            this.text_url = new System.Windows.Forms.TextBox();
            this.start_button = new wib.ModernButton();
            this.stop_button = new wib.ModernButton();
            this.layout_options = new System.Windows.Forms.FlowLayoutPanel();
            this.toggle_sublinks = new wib.ToggleSwitch();
            this.toggle_hires = new wib.ToggleSwitch();
            this.log_card = new wib.CardPanel();
            this.status_textbox = new System.Windows.Forms.RichTextBox();
            this.layout_status = new System.Windows.Forms.TableLayoutPanel();
            this.label_status = new System.Windows.Forms.Label();
            this.label_counter = new System.Windows.Forms.Label();
            this.progress_bar = new wib.SlimProgressBar();
            this.layout_main.SuspendLayout();
            this.layout_header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.layout_version.SuspendLayout();
            this.layout_url.SuspendLayout();
            this.url_card.SuspendLayout();
            this.layout_options.SuspendLayout();
            this.log_card.SuspendLayout();
            this.layout_status.SuspendLayout();
            this.SuspendLayout();
            // 
            // layout_main
            // 
            this.layout_main.ColumnCount = 1;
            this.layout_main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout_main.Controls.Add(this.layout_header, 0, 0);
            this.layout_main.Controls.Add(this.layout_url, 0, 1);
            this.layout_main.Controls.Add(this.layout_options, 0, 2);
            this.layout_main.Controls.Add(this.log_card, 0, 3);
            this.layout_main.Controls.Add(this.layout_status, 0, 4);
            this.layout_main.Controls.Add(this.progress_bar, 0, 5);
            this.layout_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout_main.Location = new System.Drawing.Point(0, 0);
            this.layout_main.Name = "layout_main";
            this.layout_main.Padding = new System.Windows.Forms.Padding(20, 16, 20, 18);
            this.layout_main.RowCount = 6;
            this.layout_main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.layout_main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.layout_main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.layout_main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout_main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.layout_main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 6F));
            this.layout_main.Size = new System.Drawing.Size(840, 540);
            this.layout_main.TabIndex = 0;
            // 
            // layout_header
            // 
            this.layout_header.ColumnCount = 3;
            this.layout_header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.layout_header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout_header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.layout_header.Controls.Add(this.pictureBox1, 0, 0);
            this.layout_header.Controls.Add(this.label_title, 1, 0);
            this.layout_header.Controls.Add(this.layout_version, 1, 1);
            this.layout_header.Controls.Add(this.button_openfolder, 2, 0);
            this.layout_header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout_header.Location = new System.Drawing.Point(20, 16);
            this.layout_header.Margin = new System.Windows.Forms.Padding(0);
            this.layout_header.Name = "layout_header";
            this.layout_header.RowCount = 2;
            this.layout_header.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.layout_header.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout_header.Size = new System.Drawing.Size(800, 68);
            this.layout_header.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox1.Name = "pictureBox1";
            this.layout_header.SetRowSpan(this.pictureBox1, 2);
            this.pictureBox1.Size = new System.Drawing.Size(52, 52);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label_title
            // 
            this.label_title.AutoSize = true;
            this.label_title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_title.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.label_title.Location = new System.Drawing.Point(66, 0);
            this.label_title.Margin = new System.Windows.Forms.Padding(0);
            this.label_title.Name = "label_title";
            this.label_title.Size = new System.Drawing.Size(564, 31);
            this.label_title.TabIndex = 1;
            this.label_title.Text = "Web Image Downloader";
            // 
            // layout_version
            // 
            this.layout_version.Controls.Add(this.label_version);
            this.layout_version.Controls.Add(this.link_website);
            this.layout_version.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout_version.Location = new System.Drawing.Point(66, 31);
            this.layout_version.Margin = new System.Windows.Forms.Padding(0);
            this.layout_version.Name = "layout_version";
            this.layout_version.Size = new System.Drawing.Size(564, 37);
            this.layout_version.TabIndex = 2;
            this.layout_version.WrapContents = false;
            // 
            // label_version
            // 
            this.label_version.AutoSize = true;
            this.label_version.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(170)))));
            this.label_version.Location = new System.Drawing.Point(2, 0);
            this.label_version.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.label_version.Name = "label_version";
            this.label_version.Size = new System.Drawing.Size(200, 17);
            this.label_version.TabIndex = 0;
            this.label_version.Text = "Version";
            // 
            // link_website
            // 
            this.link_website.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(51)))));
            this.link_website.AutoSize = true;
            this.link_website.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.link_website.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(130)))), ((int)(((byte)(20)))));
            this.link_website.Location = new System.Drawing.Point(202, 0);
            this.link_website.Margin = new System.Windows.Forms.Padding(0);
            this.link_website.Name = "link_website";
            this.link_website.Size = new System.Drawing.Size(51, 17);
            this.link_website.TabIndex = 1;
            this.link_website.TabStop = true;
            this.link_website.Text = "Bugfish";
            this.link_website.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.link_website_LinkClicked);
            // 
            // button_openfolder
            // 
            this.button_openfolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_openfolder.Location = new System.Drawing.Point(630, 8);
            this.button_openfolder.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.button_openfolder.Name = "button_openfolder";
            this.layout_header.SetRowSpan(this.button_openfolder, 2);
            this.button_openfolder.Size = new System.Drawing.Size(170, 36);
            this.button_openfolder.TabIndex = 3;
            this.button_openfolder.Text = "&Open output folder";
            this.button_openfolder.Click += new System.EventHandler(this.button_openfolder_Click);
            // 
            // layout_url
            // 
            this.layout_url.ColumnCount = 3;
            this.layout_url.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout_url.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 122F));
            this.layout_url.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 98F));
            this.layout_url.Controls.Add(this.url_card, 0, 0);
            this.layout_url.Controls.Add(this.start_button, 1, 0);
            this.layout_url.Controls.Add(this.stop_button, 2, 0);
            this.layout_url.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout_url.Location = new System.Drawing.Point(20, 84);
            this.layout_url.Margin = new System.Windows.Forms.Padding(0);
            this.layout_url.Name = "layout_url";
            this.layout_url.RowCount = 1;
            this.layout_url.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout_url.Size = new System.Drawing.Size(800, 44);
            this.layout_url.TabIndex = 0;
            // 
            // url_card
            // 
            this.url_card.ColumnCount = 1;
            this.url_card.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.url_card.Controls.Add(this.text_url, 0, 0);
            this.url_card.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.url_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.url_card.Location = new System.Drawing.Point(0, 0);
            this.url_card.Margin = new System.Windows.Forms.Padding(0);
            this.url_card.Name = "url_card";
            this.url_card.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.url_card.RowCount = 1;
            this.url_card.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.url_card.Size = new System.Drawing.Size(580, 44);
            this.url_card.TabIndex = 0;
            this.url_card.Click += new System.EventHandler(this.url_card_Click);
            // 
            // text_url
            // 
            this.text_url.AccessibleName = "Website address";
            this.text_url.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.text_url.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(34)))));
            this.text_url.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.text_url.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.text_url.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(242)))));
            this.text_url.Location = new System.Drawing.Point(12, 12);
            this.text_url.Margin = new System.Windows.Forms.Padding(0);
            this.text_url.Name = "text_url";
            this.text_url.Size = new System.Drawing.Size(556, 20);
            this.text_url.TabIndex = 0;
            this.text_url.Enter += new System.EventHandler(this.text_url_Enter);
            this.text_url.Leave += new System.EventHandler(this.text_url_Leave);
            // 
            // start_button
            // 
            this.start_button.Dock = System.Windows.Forms.DockStyle.Fill;
            this.start_button.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.start_button.Location = new System.Drawing.Point(590, 0);
            this.start_button.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.start_button.Name = "start_button";
            this.start_button.Primary = true;
            this.start_button.Size = new System.Drawing.Size(112, 44);
            this.start_button.TabIndex = 1;
            this.start_button.Text = "&Start";
            this.start_button.Click += new System.EventHandler(this.start_button_Click);
            // 
            // stop_button
            // 
            this.stop_button.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stop_button.Enabled = false;
            this.stop_button.Location = new System.Drawing.Point(712, 0);
            this.stop_button.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.stop_button.Name = "stop_button";
            this.stop_button.Size = new System.Drawing.Size(88, 44);
            this.stop_button.TabIndex = 2;
            this.stop_button.Text = "S&top";
            this.stop_button.Click += new System.EventHandler(this.stop_button_Click);
            // 
            // layout_options
            // 
            this.layout_options.Controls.Add(this.toggle_sublinks);
            this.layout_options.Controls.Add(this.toggle_hires);
            this.layout_options.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout_options.Location = new System.Drawing.Point(20, 128);
            this.layout_options.Margin = new System.Windows.Forms.Padding(0);
            this.layout_options.Name = "layout_options";
            this.layout_options.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.layout_options.Size = new System.Drawing.Size(800, 50);
            this.layout_options.TabIndex = 1;
            this.layout_options.WrapContents = false;
            // 
            // toggle_sublinks
            // 
            this.toggle_sublinks.AutoSize = true;
            this.toggle_sublinks.Checked = true;
            this.toggle_sublinks.CheckState = System.Windows.Forms.CheckState.Checked;
            this.toggle_sublinks.Location = new System.Drawing.Point(2, 12);
            this.toggle_sublinks.Margin = new System.Windows.Forms.Padding(2, 0, 28, 0);
            this.toggle_sublinks.Name = "toggle_sublinks";
            this.toggle_sublinks.Size = new System.Drawing.Size(160, 26);
            this.toggle_sublinks.TabIndex = 0;
            this.toggle_sublinks.Text = "Search sub&links";
            // 
            // toggle_hires
            // 
            this.toggle_hires.AutoSize = true;
            this.toggle_hires.Location = new System.Drawing.Point(190, 12);
            this.toggle_hires.Margin = new System.Windows.Forms.Padding(0);
            this.toggle_hires.Name = "toggle_hires";
            this.toggle_hires.Size = new System.Drawing.Size(270, 26);
            this.toggle_hires.TabIndex = 1;
            this.toggle_hires.Text = "HiRes only";
            // 
            // log_card
            // 
            this.log_card.ColumnCount = 1;
            this.log_card.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.log_card.Controls.Add(this.status_textbox, 0, 0);
            this.log_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.log_card.Location = new System.Drawing.Point(20, 178);
            this.log_card.Margin = new System.Windows.Forms.Padding(0);
            this.log_card.Name = "log_card";
            this.log_card.Padding = new System.Windows.Forms.Padding(12, 10, 4, 10);
            this.log_card.RowCount = 1;
            this.log_card.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.log_card.Size = new System.Drawing.Size(800, 300);
            this.log_card.TabIndex = 3;
            // 
            // status_textbox
            // 
            this.status_textbox.AccessibleName = "Log";
            this.status_textbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(34)))));
            this.status_textbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.status_textbox.DetectUrls = false;
            this.status_textbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status_textbox.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.status_textbox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(242)))));
            this.status_textbox.Location = new System.Drawing.Point(12, 10);
            this.status_textbox.Margin = new System.Windows.Forms.Padding(0);
            this.status_textbox.Name = "status_textbox";
            this.status_textbox.ReadOnly = true;
            this.status_textbox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.status_textbox.Size = new System.Drawing.Size(784, 280);
            this.status_textbox.TabIndex = 0;
            this.status_textbox.Text = "";
            // 
            // layout_status
            // 
            this.layout_status.ColumnCount = 2;
            this.layout_status.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout_status.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.layout_status.Controls.Add(this.label_status, 0, 0);
            this.layout_status.Controls.Add(this.label_counter, 1, 0);
            this.layout_status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout_status.Location = new System.Drawing.Point(20, 478);
            this.layout_status.Margin = new System.Windows.Forms.Padding(0);
            this.layout_status.Name = "layout_status";
            this.layout_status.RowCount = 1;
            this.layout_status.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout_status.Size = new System.Drawing.Size(800, 38);
            this.layout_status.TabIndex = 4;
            // 
            // label_status
            // 
            this.label_status.AutoEllipsis = true;
            this.label_status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_status.Location = new System.Drawing.Point(0, 0);
            this.label_status.Margin = new System.Windows.Forms.Padding(0);
            this.label_status.Name = "label_status";
            this.label_status.Size = new System.Drawing.Size(680, 38);
            this.label_status.TabIndex = 0;
            this.label_status.Text = "Ready";
            this.label_status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_counter
            // 
            this.label_counter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_counter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(170)))));
            this.label_counter.Location = new System.Drawing.Point(680, 0);
            this.label_counter.Margin = new System.Windows.Forms.Padding(0);
            this.label_counter.Name = "label_counter";
            this.label_counter.Size = new System.Drawing.Size(120, 38);
            this.label_counter.TabIndex = 1;
            this.label_counter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // progress_bar
            // 
            this.progress_bar.AccessibleName = "Progress";
            this.progress_bar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progress_bar.Location = new System.Drawing.Point(20, 516);
            this.progress_bar.Margin = new System.Windows.Forms.Padding(0);
            this.progress_bar.Name = "progress_bar";
            this.progress_bar.Size = new System.Drawing.Size(800, 6);
            this.progress_bar.TabIndex = 5;
            // 
            // MainForm
            // 
            this.AcceptButton = this.start_button;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(22)))));
            this.ClientSize = new System.Drawing.Size(840, 540);
            this.Controls.Add(this.layout_main);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(242)))));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(640, 420);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WebImageDownloader by Bugfish";
            this.layout_main.ResumeLayout(false);
            this.layout_header.ResumeLayout(false);
            this.layout_header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.layout_version.ResumeLayout(false);
            this.layout_version.PerformLayout();
            this.layout_url.ResumeLayout(false);
            this.url_card.ResumeLayout(false);
            this.url_card.PerformLayout();
            this.layout_options.ResumeLayout(false);
            this.layout_options.PerformLayout();
            this.log_card.ResumeLayout(false);
            this.layout_status.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layout_main;
        private System.Windows.Forms.TableLayoutPanel layout_header;
        private RoundedPictureBox pictureBox1;
        private System.Windows.Forms.Label label_title;
        private System.Windows.Forms.FlowLayoutPanel layout_version;
        private System.Windows.Forms.Label label_version;
        private System.Windows.Forms.LinkLabel link_website;
        private ModernButton button_openfolder;
        private System.Windows.Forms.TableLayoutPanel layout_url;
        private CardPanel url_card;
        private System.Windows.Forms.TextBox text_url;
        private ModernButton start_button;
        private ModernButton stop_button;
        private System.Windows.Forms.FlowLayoutPanel layout_options;
        private ToggleSwitch toggle_sublinks;
        private ToggleSwitch toggle_hires;
        private CardPanel log_card;
        private System.Windows.Forms.RichTextBox status_textbox;
        private System.Windows.Forms.TableLayoutPanel layout_status;
        private System.Windows.Forms.Label label_status;
        private System.Windows.Forms.Label label_counter;
        private SlimProgressBar progress_bar;
    }
}
