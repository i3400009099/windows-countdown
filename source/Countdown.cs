using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.IO;
using System.Media;
using System.Windows.Forms;

[assembly: AssemblyTitle("倒计时")]
[assembly: AssemblyDescription("桌面倒计时、时钟与秒表")]
[assembly: AssemblyProduct("Focus Timer")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.0.0")]

namespace CountdownTool {
    public sealed class Counter {
        private readonly Stopwatch watch = new Stopwatch();
        private TimeSpan remaining;
        public bool Running { get { return watch.IsRunning; } }
        public Counter(TimeSpan duration) { remaining = duration; }
        public TimeSpan Remaining { get { TimeSpan value = remaining - watch.Elapsed; return value > TimeSpan.Zero ? value : TimeSpan.Zero; } }
        public void Start() { if (Remaining > TimeSpan.Zero) watch.Start(); }
        public void Pause() { remaining = Remaining; watch.Reset(); }
        public void Reset(TimeSpan value) { watch.Reset(); remaining = value; }
    }
    internal static class Theme {
        public static readonly Color Background = Color.FromArgb(244, 246, 252);
        public static readonly Color Accent = Color.FromArgb(102, 83, 232);
        public static readonly Color Text = Color.FromArgb(35, 41, 64);
        public static GraphicsPath Rounded(RectangleF r, float radius) {
            float d = radius * 2; var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right-d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right-d, r.Bottom-d, d, d, 0, 90); p.AddArc(r.X, r.Bottom-d, d, d, 90, 90); p.CloseFigure(); return p;
        }
    }
    public sealed class SoftButton : Button {
        private bool hovered;
        public SoftButton() { SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true); }
        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnPaint(PaintEventArgs e) {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Parent == null ? Theme.Background : Parent.BackColor);
            RectangleF bounds = new RectangleF(1, 1, Width-3, Height-3);
            Color fill = !Enabled ? Color.FromArgb(228,230,240) : hovered ? ControlPaint.Light(BackColor, .12f) : BackColor;
            using(var path = Theme.Rounded(bounds, Math.Min(12, Height/3))) {
                using(var brush = new SolidBrush(fill)) e.Graphics.FillPath(brush, path);
                if (BackColor == Color.White) using(var pen = new Pen(Color.FromArgb(228,231,241))) e.Graphics.DrawPath(pen, path);
                if (Focused) using(var pen = new Pen(Color.FromArgb(162,150,247), 2)) e.Graphics.DrawPath(pen, path);
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, Rectangle.Round(bounds), Enabled ? ForeColor : Color.FromArgb(155,158,179), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
    public sealed class Readout : Control {
        public string MainText = "00:00:00", SubText = "选择预设或设置下方时长", Caption = "专注当下，从这一刻开始";
        public Color Ink = Theme.Text;
        public double Progress;
        public bool ShowUnits = true;
        public Readout() { DoubleBuffered = true; BackColor = Theme.Background; }
        private void Center(Graphics g, string text, Font font, Color color, RectangleF rect) {
            using(var brush = new SolidBrush(color)) using(var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }) g.DrawString(text, font, brush, rect, fmt);
        }
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e); var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            float scale = DeviceDpi / 96f;
            var card = new RectangleF(3, 3, Width-7, Height-10);
            if (card.Width < 20 || card.Height < 20) return;
            using(var shadow = Theme.Rounded(new RectangleF(card.X, card.Y+4, card.Width, card.Height), 24*scale)) using(var brush = new SolidBrush(Color.FromArgb(232,235,246))) g.FillPath(brush, shadow);
            using(var path = Theme.Rounded(card, 24*scale)) { using(var brush = new SolidBrush(Color.White)) g.FillPath(brush, path); using(var pen = new Pen(Color.FromArgb(232,235,245))) g.DrawPath(pen, path); }
            using(var font = new Font("Microsoft YaHei UI", 10)) Center(g, Caption, font, Color.FromArgb(133,139,162), new RectangleF(0, card.Height*.07f, Width, card.Height*.12f));
            float size = Math.Max(20, Math.Min(116*scale, card.Height*.37f));
            Font main = new Font("Segoe UI", size, FontStyle.Regular, GraphicsUnit.Pixel);
            while (g.MeasureString(MainText, main).Width > Width-64*scale && size > 16) { main.Dispose(); size-=2; main=new Font("Segoe UI", size, FontStyle.Regular, GraphicsUnit.Pixel); }
            float measured = g.MeasureString(MainText, main).Width;
            using(main) Center(g, MainText, main, Ink, new RectangleF(0, card.Height*.21f, Width, card.Height*.39f));
            if (ShowUnits) using(var units = new Font("Microsoft YaHei UI", 9)) {
                string[] labels = { "小时", "分钟", "秒" };
                for (int i=0; i<3; i++) Center(g, labels[i], units, Color.FromArgb(158,164,185), new RectangleF(Width/2f-measured/2f+measured*i/3f, card.Height*.59f, measured/3f, card.Height*.09f));
            }
            float barWidth = Math.Min(440*scale, Width*.65f), barY = card.Height*.77f;
            using(var path = Theme.Rounded(new RectangleF((Width-barWidth)/2, barY, barWidth, 5*scale), 2.5f*scale)) using(var brush=new SolidBrush(Color.FromArgb(237,238,247))) g.FillPath(brush,path);
            float filled = (float)(barWidth*Math.Max(0, Math.Min(1, Progress)));
            if(filled>=5*scale) using(var path=Theme.Rounded(new RectangleF((Width-barWidth)/2,barY,filled,5*scale),2.5f*scale)) using(var brush=new SolidBrush(Ink==Theme.Text ? Theme.Accent : Ink)) g.FillPath(brush,path);
            using(var font = new Font("Microsoft YaHei UI", 10)) Center(g, SubText, font, Color.FromArgb(123,130,154), new RectangleF(0, card.Height*.83f, Width, card.Height*.11f));
        }
    }
    public sealed class MainWindow : Form {
        private readonly Counter counter = new Counter(TimeSpan.Zero);
        private readonly Stopwatch stopwatch = new Stopwatch();
        private readonly Readout readout = new Readout();
        private readonly NumericUpDown hours = Number(99), minutes = Number(59), seconds = Number(59);
        private readonly Button start = Button("开始", true), reset = Button("重置", false), mute = Button("停止提示音", false);
        private readonly Button[] tabs = new Button[3];
        private readonly CheckBox sound = new CheckBox(), top = new CheckBox();
        private readonly FlowLayoutPanel settings = new FlowLayoutPanel();
        private readonly System.Windows.Forms.Timer ticker = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer alarmTimer = new System.Windows.Forms.Timer();
        private SoundPlayer player;
        private int mode = 1;
        private bool finished, updating, fullscreen;
        private FormBorderStyle oldBorder;
        private Rectangle oldBounds;
        private FormWindowState oldState;
        public MainWindow() {
            Text = "倒计时 · Focus Timer"; Size = new Size(960, 740); MinimumSize = new Size(800, 640);
            AutoScaleDimensions = new SizeF(96,96); AutoScaleMode = AutoScaleMode.Dpi;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            StartPosition = FormStartPosition.CenterScreen; BackColor = Theme.Background; ForeColor = Theme.Text;
            Font = new Font("Microsoft YaHei UI", 10); KeyPreview = true;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(36, 22, 36, 16) };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            Controls.Add(layout);
            var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var title = new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.TopDown, WrapContents=false };
            title.Controls.Add(new Label { Text = "倒计时", Font = new Font(Font.FontFamily, 20, FontStyle.Bold), AutoSize = true, Margin = new Padding(0) });
            title.Controls.Add(new Label { Text = "F O C U S   T I M E R", Font = new Font("Segoe UI", 8), ForeColor = Color.FromArgb(147,151,173), AutoSize = true, Margin = new Padding(2,4,0,0) });
            header.Controls.Add(title,0,0);
            var options = new FlowLayoutPanel { AutoSize=true, WrapContents=false, Anchor=AnchorStyles.Right };
            top.Text = "置顶"; top.AutoSize = true; top.ForeColor=Color.FromArgb(116,122,145); top.Margin = new Padding(0, 12, 14, 0); top.CheckedChanged += delegate { TopMost = top.Checked; }; options.Controls.Add(top);
            sound.Text = "提示音"; sound.Checked = true; sound.AutoSize = true; sound.ForeColor=top.ForeColor; sound.Margin = new Padding(0, 12, 14, 0); sound.CheckedChanged += delegate { if (!sound.Checked) StopAlarm(); }; options.Controls.Add(sound);
            var full = Button("全屏  F11", false); full.Size = new Size(104, 38); full.Click += delegate { ToggleFullscreen(); }; options.Controls.Add(full);
            header.Controls.Add(options,1,0); layout.Controls.Add(header, 0, 0);
            var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Anchor = AnchorStyles.None, AutoSize = true };
            string[] names = { "时钟", "倒计时", "秒表" };
            for (int i = 0; i < 3; i++) { int index = i; tabs[i] = Button(names[i], false); tabs[i].Size = new Size(130, 40); tabs[i].Click += delegate { mode = index; UpdateView(); }; nav.Controls.Add(tabs[i]); }
            layout.Controls.Add(nav, 0, 1);
            readout.Dock = DockStyle.Fill; layout.Controls.Add(readout, 0, 2);
            settings.Dock = DockStyle.Fill; settings.WrapContents = false; settings.Anchor = AnchorStyles.None; settings.AutoSize = true;
            minutes.Value = 0;
            AddNumber(hours, "时"); AddNumber(minutes, "分"); AddNumber(seconds, "秒");
            foreach (int preset in new int[] { 1, 5, 10, 25 }) { int value = preset; var b = Button(value + " 分", false); b.Size = new Size(66, 38); b.Click += delegate { updating = true; hours.Value = 0; minutes.Value = value; seconds.Value = 0; updating = false; SetDuration(); }; settings.Controls.Add(b); }
            hours.ValueChanged += DurationChanged; minutes.ValueChanged += DurationChanged; seconds.ValueChanged += DurationChanged;
            layout.Controls.Add(settings, 0, 3);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Anchor = AnchorStyles.None, AutoSize = true };
            start.Click += delegate { StartPause(); }; reset.Click += delegate { ResetCurrent(); }; mute.Visible = false; mute.Click += delegate { StopAlarm(); UpdateView(); };
            actions.Controls.Add(reset); actions.Controls.Add(start); actions.Controls.Add(mute); layout.Controls.Add(actions, 0, 4);
            layout.Controls.Add(new Label { Text = "SPACE  开始 / 暂停       R  重置       F11  全屏       ESC  退出全屏", AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(155,161,182), Dock = DockStyle.Fill, Font = new Font(Font.FontFamily, 9) }, 0, 5);
            ticker.Interval = 50; ticker.Tick += delegate { Tick(); }; ticker.Start();
            alarmTimer.Interval = 10000; alarmTimer.Tick += delegate { StopAlarm(); UpdateView(); };
            try { player = new SoundPlayer(Assembly.GetExecutingAssembly().GetManifestResourceStream("CountdownTool.alarm.wav")); player.Load(); } catch { player = null; }
            FormClosed += delegate { StopAlarm(); ticker.Dispose(); alarmTimer.Dispose(); if (player != null) player.Dispose(); };
            UpdateView();
        }
        private static NumericUpDown Number(int max) { return new NumericUpDown { Minimum = 0, Maximum = max, Width = 64, BorderStyle = BorderStyle.None, BackColor=Color.White, ForeColor=Theme.Text, Font = new Font("Segoe UI", 18), TextAlign = HorizontalAlignment.Center, Margin = new Padding(3, 8, 0, 0) }; }
        private static Button Button(string text, bool primary) { return new SoftButton { Text = text, Font=new Font("Microsoft YaHei UI", 10, primary ? FontStyle.Bold : FontStyle.Regular), Size = new Size(primary ? 190 : 130, 50), FlatStyle = FlatStyle.Flat, BackColor = primary ? Theme.Accent : Color.White, ForeColor = primary ? Color.White : Color.FromArgb(111,115,144), Cursor = Cursors.Hand, Margin = new Padding(6), UseVisualStyleBackColor = false }; }
        private void AddNumber(NumericUpDown field, string label) { settings.Controls.Add(field); settings.Controls.Add(new Label { Text = label, AutoSize = true, ForeColor=Color.FromArgb(141,147,170), Margin = new Padding(4, 17, 10, 0) }); }
        private TimeSpan Configured { get { return new TimeSpan((int)hours.Value, (int)minutes.Value, (int)seconds.Value); } }
        private void DurationChanged(object sender, EventArgs e) { if (!updating) SetDuration(); }
        private void SetDuration() { StopAlarm(); finished = false; counter.Reset(Configured); UpdateView(); }
        private void StartPause() {
            if (mode == 1) {
                StopAlarm();
                if (counter.Running) counter.Pause();
                else { if (finished) { counter.Reset(Configured); finished = false; } if (counter.Remaining == TimeSpan.Zero) { MessageBox.Show(this, "请先设置大于 0 秒的时长。", "设置时长", MessageBoxButtons.OK, MessageBoxIcon.Information); return; } counter.Start(); }
            } else if (mode == 2) { if (stopwatch.IsRunning) stopwatch.Stop(); else stopwatch.Start(); }
            UpdateView();
        }
        private void ResetCurrent() { if (mode == 1) SetDuration(); else if (mode == 2) { stopwatch.Reset(); UpdateView(); } }
        private void StopAlarm() { alarmTimer.Stop(); if (player != null) player.Stop(); mute.Visible = false; }
        private void Tick() {
            if (counter.Running && counter.Remaining == TimeSpan.Zero) {
                counter.Pause(); finished = true; mode = 1;
                if (sound.Checked) { if (player != null) player.PlayLooping(); else SystemSounds.Exclamation.Play(); alarmTimer.Start(); mute.Visible = true; }
                FlashWindow(Handle, true);
            }
            UpdateView();
        }
        private static string TimeText(TimeSpan span, bool ceil) { long total = ceil ? (long)Math.Ceiling(span.TotalSeconds) : (long)span.TotalSeconds; return (total / 3600).ToString("00") + ":" + (total / 60 % 60).ToString("00") + ":" + (total % 60).ToString("00"); }
        private void UpdateView() {
            for (int i = 0; i < 3; i++) { tabs[i].BackColor = i == mode ? Color.FromArgb(234,230,255) : Theme.Background; tabs[i].ForeColor = i == mode ? Theme.Accent : Color.FromArgb(135,141,164); }
            settings.Visible = mode == 1; settings.Enabled = !counter.Running;
            start.Visible = reset.Visible = mode != 0;
            readout.Ink = Theme.Text;
            readout.ShowUnits = mode != 1 || !finished;
            readout.Caption = mode == 1 ? "专注当下，从这一刻开始" : mode == 0 ? "每一刻，都值得珍惜" : "记录每一份投入";
            readout.Progress = mode == 1 && Configured.TotalSeconds > 0 ? 1 - counter.Remaining.TotalSeconds / Configured.TotalSeconds : 0;
            start.Enabled = mode != 1 || Configured.TotalSeconds > 0;
            if (mode == 0) { readout.MainText = DateTime.Now.ToString("HH:mm:ss"); readout.SubText = DateTime.Now.ToString("yyyy年M月d日  dddd"); }
            else if (mode == 1) {
                readout.MainText = finished ? "计时结束" : TimeText(counter.Remaining, true);
                readout.SubText = finished ? "时间到" : counter.Running ? "倒计时进行中" : counter.Remaining == Configured ? "设置时长，点击开始":"已暂停";
                if (finished || (counter.Running && counter.Remaining.TotalSeconds <= 10)) readout.Ink = Color.FromArgb(220,38,55);
                start.Text = counter.Running ? "暂停" : finished ? "再次开始":"开始 / 继续";
            } else { readout.MainText = TimeText(stopwatch.Elapsed, false); readout.SubText = "秒表  ·  " + (stopwatch.Elapsed.Milliseconds / 10).ToString("00") + " 厘秒"; start.Text = stopwatch.IsRunning ? "暂停计时" : "开始计时"; }
            if (mode != 1) mute.Visible = alarmTimer.Enabled;
            readout.Invalidate();
        }
        private void ToggleFullscreen() {
            if (!fullscreen) { oldBounds = Bounds; oldState = WindowState; oldBorder = FormBorderStyle; WindowState = FormWindowState.Normal; FormBorderStyle = FormBorderStyle.None; Bounds = Screen.FromControl(this).Bounds; fullscreen = true; }
            else { FormBorderStyle = oldBorder; Bounds = oldBounds; WindowState = oldState; fullscreen = false; }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            if (keyData == Keys.F11) { ToggleFullscreen(); return true; }
            if (keyData == Keys.Escape && fullscreen) { ToggleFullscreen(); return true; }
            if (!(ActiveControl is NumericUpDown) && keyData == Keys.Space) { StartPause(); return true; }
            if (!(ActiveControl is NumericUpDown) && keyData == Keys.R) { ResetCurrent(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool FlashWindow(IntPtr window, bool invert);
    }
    internal static class Program {
        [STAThread] private static void Main() { Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new MainWindow()); }
    }
}
