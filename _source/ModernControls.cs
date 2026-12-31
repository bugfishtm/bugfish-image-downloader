using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace wib
{
    ////////////////////////////////////////////////////
    /// Colors and drawing helpers of the dark design
    ////////////////////////////////////////////////////
    static class Theme
    {
        public static readonly Color Window = Color.FromArgb(20, 20, 22);
        public static readonly Color Card = Color.FromArgb(30, 30, 34);
        public static readonly Color Border = Color.FromArgb(54, 54, 61);
        public static readonly Color Control = Color.FromArgb(45, 45, 51);
        public static readonly Color ControlHover = Color.FromArgb(58, 58, 66);
        public static readonly Color Text = Color.FromArgb(240, 240, 242);
        public static readonly Color TextMuted = Color.FromArgb(160, 160, 170);
        public static readonly Color TextDisabled = Color.FromArgb(112, 112, 121);
        public static readonly Color Accent = Color.FromArgb(240, 130, 20);
        public static readonly Color AccentHover = Color.FromArgb(255, 152, 51);
        public static readonly Color AccentPressed = Color.FromArgb(209, 108, 8);
        public static readonly Color AccentText = Color.FromArgb(24, 16, 6);
        public static readonly Color Info = Color.FromArgb(160, 160, 170);
        public static readonly Color Success = Color.FromArgb(105, 205, 130);
        public static readonly Color Warning = Color.FromArgb(238, 190, 90);
        public static readonly Color Error = Color.FromArgb(255, 120, 115);

        public static GraphicsPath RoundedPath(RectangleF area, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float size = Math.Min(radius * 2, Math.Min(area.Width, area.Height));
            if (size <= 0) { path.AddRectangle(area); return path; }
            path.AddArc(area.X, area.Y, size, size, 180, 90);
            path.AddArc(area.Right - size, area.Y, size, size, 270, 90);
            path.AddArc(area.Right - size, area.Bottom - size, size, size, 0, 90);
            path.AddArc(area.X, area.Bottom - size, size, size, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRounded(Graphics graphics, RectangleF area, float radius, Color fill)
        {
            if (area.Width <= 0 || area.Height <= 0) { return; }
            using (GraphicsPath path = RoundedPath(area, radius))
            using (SolidBrush brush = new SolidBrush(fill)) { graphics.FillPath(brush, path); }
        }

        public static void DrawRounded(Graphics graphics, RectangleF area, float radius, Color border, float width)
        {
            if (area.Width <= 0 || area.Height <= 0) { return; }
            using (GraphicsPath path = RoundedPath(area, radius))
            using (Pen pen = new Pen(border, width)) { graphics.DrawPath(pen, path); }
        }

        public static float Scale(Control control, float value) { return value * control.DeviceDpi / 96f; }

        /// <summary>Fills the corners around a rounded control.</summary>
        public static void ClearBackground(Control control, Graphics graphics)
        {
            graphics.Clear(control.Parent == null ? Window : control.Parent.BackColor);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        static extern int SetWindowTheme(IntPtr window, string app, string idList);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, string lParam);

        // Older Windows versions do not know these settings, they just keep the light title and scroll bars
        public static void UseDarkTitleBar(Form form)
        {
            int enabled = 1;
            try { DwmSetWindowAttribute(form.Handle, 20, ref enabled, sizeof(int)); }
            catch (DllNotFoundException) { }
        }

        public static void UseDarkScrollBars(Control control) { SetWindowTheme(control.Handle, "DarkMode_Explorer", null); }

        /// <summary>Shows a hint as long as the text box is empty.</summary>
        public static void SetHint(TextBox textBox, string hint) { SendMessage(textBox.Handle, 0x1501, new IntPtr(1), hint); }
    }

    ////////////////////////////////////////////////////
    /// Rounded area which arranges its content in cells
    ////////////////////////////////////////////////////
    class CardPanel : TableLayoutPanel
    {
        Color borderColor = Theme.Border;

        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Card;
        }

        [DefaultValue(typeof(Color), "54, 54, 61")]
        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Theme.ClearBackground(this, e.Graphics);
            float line = Theme.Scale(this, 1);
            RectangleF area = new RectangleF(line / 2, line / 2, Width - line, Height - line);
            Theme.FillRounded(e.Graphics, area, Theme.Scale(this, 8), BackColor);
            Theme.DrawRounded(e.Graphics, area, Theme.Scale(this, 8), borderColor, line);
        }
    }

    ////////////////////////////////////////////////////
    /// Flat rounded button
    ////////////////////////////////////////////////////
    class ModernButton : Button
    {
        bool primary;
        bool hovered;
        bool pressed;

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        /// <summary>The most important button of the window is drawn in the accent color.</summary>
        [DefaultValue(false)]
        public bool Primary
        {
            get { return primary; }
            set { primary = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { hovered = true; base.OnMouseEnter(e); Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; pressed = false; base.OnMouseLeave(e); Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = e.Button == MouseButtons.Left; base.OnMouseDown(e); Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; base.OnMouseUp(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { hovered = false; pressed = false; base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color fill, text;
            if (!Enabled) { fill = Theme.Card; text = Theme.TextDisabled; }
            else if (primary) { fill = pressed ? Theme.AccentPressed : hovered ? Theme.AccentHover : Theme.Accent; text = Theme.AccentText; }
            else { fill = pressed ? Theme.Card : hovered ? Theme.ControlHover : Theme.Control; text = Theme.Text; }

            Theme.ClearBackground(this, e.Graphics);
            float line = Theme.Scale(this, 1);
            float radius = Theme.Scale(this, 8);
            RectangleF area = new RectangleF(line / 2, line / 2, Width - line, Height - line);
            Theme.FillRounded(e.Graphics, area, radius, fill);
            if (!primary || !Enabled) { Theme.DrawRounded(e.Graphics, area, radius, Theme.Border, line); }
            if (Focused && ShowFocusCues)
            {
                float gap = Theme.Scale(this, 3);
                Theme.DrawRounded(e.Graphics, RectangleF.Inflate(area, -gap, -gap), radius - gap, text, line);
            }

            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            if (!ShowKeyboardCues) { flags |= TextFormatFlags.HidePrefix; }
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, text, flags);
        }
    }

    ////////////////////////////////////////////////////
    /// Check box which looks like a switch
    ////////////////////////////////////////////////////
    class ToggleSwitch : CheckBox
    {
        const int TrackWidth = 38;
        const int TrackHeight = 20;
        const int Gap = 10;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size text = TextRenderer.MeasureText(Text, Font);
            return new Size((int)Theme.Scale(this, TrackWidth + Gap) + text.Width, Math.Max((int)Theme.Scale(this, TrackHeight + 6), text.Height + 6));
        }

        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme.ClearBackground(this, e.Graphics);
            float width = Theme.Scale(this, TrackWidth);
            float height = Theme.Scale(this, TrackHeight);
            float inset = Theme.Scale(this, 3);
            RectangleF track = new RectangleF(1, (Height - height) / 2, width, height);

            Color trackColor = Checked ? Theme.Accent : Theme.ControlHover;
            Color knobColor = Checked ? Theme.AccentText : Theme.TextMuted;
            if (!Enabled)
            {
                trackColor = Checked ? Color.FromArgb(120, 72, 22) : Theme.Control;
                knobColor = Checked ? Theme.AccentText : Theme.TextDisabled;
            }
            Theme.FillRounded(e.Graphics, track, height / 2, trackColor);

            float knob = height - inset * 2;
            float left = Checked ? track.Right - inset - knob : track.Left + inset;
            using (SolidBrush brush = new SolidBrush(knobColor)) { e.Graphics.FillEllipse(brush, left, track.Top + inset, knob, knob); }

            int textLeft = (int)Theme.Scale(this, TrackWidth + Gap);
            Rectangle textArea = new Rectangle(textLeft, 0, Width - textLeft, Height);
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            if (!ShowKeyboardCues) { flags |= TextFormatFlags.HidePrefix; }
            TextRenderer.DrawText(e.Graphics, Text, Font, textArea, Enabled ? Theme.Text : Theme.TextDisabled, flags);

            if (Focused && ShowFocusCues)
            {
                RectangleF focus = RectangleF.Inflate(track, 0, Theme.Scale(this, 2));
                Theme.DrawRounded(e.Graphics, focus, focus.Height / 2, Theme.Text, Theme.Scale(this, 1));
            }
        }
    }

    ////////////////////////////////////////////////////
    /// Thin progress bar
    ////////////////////////////////////////////////////
    class SlimProgressBar : Control
    {
        readonly Timer timer = new Timer { Interval = 30 };
        double value;
        bool busy;
        float position;

        public SlimProgressBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            AccessibleRole = AccessibleRole.ProgressBar;
            timer.Tick += (sender, e) => { position = (position + 0.02f) % 1.3f; Invalidate(); };
        }

        /// <summary>Progress from 0 to 1.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Value
        {
            get { return value; }
            set { this.value = Math.Max(0, Math.Min(1, value)); Invalidate(); }
        }

        /// <summary>Shows a moving bar while the amount of work is unknown.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Busy
        {
            get { return busy; }
            set
            {
                if (busy == value) { return; }
                busy = value;
                position = 0;
                timer.Enabled = value;
                Invalidate();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { timer.Dispose(); }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme.ClearBackground(this, e.Graphics);
            RectangleF track = new RectangleF(0, 0, Width, Height);
            Theme.FillRounded(e.Graphics, track, Height / 2f, Theme.Control);

            if (busy)
            {
                float left = Math.Max(0, (position - 0.3f) * Width);
                float right = Math.Min(Width, position * Width);
                Theme.FillRounded(e.Graphics, new RectangleF(left, 0, right - left, Height), Height / 2f, Theme.Accent);
            }
            else if (value > 0)
            {
                float width = Math.Max(Height, (float)(Width * value));
                Theme.FillRounded(e.Graphics, new RectangleF(0, 0, width, Height), Height / 2f, Theme.Accent);
            }
        }
    }

    ////////////////////////////////////////////////////
    /// Picture with rounded corners
    ////////////////////////////////////////////////////
    class RoundedPictureBox : PictureBox
    {
        Bitmap scaled;

        protected override void Dispose(bool disposing)
        {
            if (disposing && scaled != null) { scaled.Dispose(); scaled = null; }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme.ClearBackground(this, e.Graphics);
            if (Image == null || Width <= 0 || Height <= 0) { return; }

            // The logo is very large, so it is only scaled down again if the size changes
            if (scaled == null || scaled.Size != Size)
            {
                if (scaled != null) { scaled.Dispose(); }
                scaled = new Bitmap(Width, Height);
                using (Graphics graphics = Graphics.FromImage(scaled))
                {
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    graphics.DrawImage(Image, new Rectangle(Point.Empty, Size));
                }
            }
            using (TextureBrush brush = new TextureBrush(scaled))
            using (GraphicsPath path = Theme.RoundedPath(new RectangleF(0, 0, Width, Height), Theme.Scale(this, 10))) { e.Graphics.FillPath(brush, path); }
        }
    }
}
