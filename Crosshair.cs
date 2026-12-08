// ============================================================================
//  MiniCrosshair 2.0  ——  轻量、免安装、单文件屏幕准星（Windows）
//
//  Copyright (C) 2026 millim-dza and contributors
//
//  This program is free software: you can redistribute it and/or modify
//  it under the terms of the GNU General Public License as published by
//  the Free Software Foundation, either version 3 of the License, or
//  (at your option) any later version.
//
//  This program is distributed in the hope that it will be useful,
//  but WITHOUT ANY WARRANTY; without even the implied warranty of
//  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//  GNU General Public License for more details.
//
//  You should have received a copy of the GNU General Public License
//  along with this program.  If not, see <https://www.gnu.org/licenses/>.
//
//  项目主页：https://github.com/millim-dza/MiniCrosshair
//  编译：见 build.cmd（需要 /codepage:65001，本文件为 UTF-8）
//  零第三方依赖，仅使用 .NET Framework 自带的 WinForms / GDI+
// ============================================================================
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("MiniCrosshair")]
[assembly: AssemblyDescription("轻量、免安装的屏幕准星工具")]
[assembly: AssemblyProduct("MiniCrosshair")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.0.0")]

namespace MiniCrosshair
{
    internal static class VersionInfo
    {
        internal const string Number = "2.0.0";
        internal const string Name = "MiniCrosshair";
        internal const string FullName = "MiniCrosshair " + Number;
    }

    // ------------------------------------------------------------------ 原生
    internal static class Native
    {
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const int LWA_COLORKEY = 0x00000001;
        public const int LWA_ALPHA = 0x00000002;

        public const int WM_HOTKEY = 0x0312;
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool GetLayeredWindowAttributes(IntPtr hwnd, out uint pcrKey, out byte pbAlpha, out uint pdwFlags);
    }

    // ------------------------------------------------------------------ DPI
    internal static class Dpi
    {
        internal static float Scale = 1f;
        internal static int RawDpiX = 96;

        internal static void Init()
        {
            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    RawDpiX = (int)Math.Round(g.DpiX);
                }
            }
            catch
            {
                RawDpiX = 96;
            }
            if (RawDpiX < 96) RawDpiX = 96;
            Scale = RawDpiX / 96f;
            if (Scale > 3f) Scale = 3f;
        }

        internal static int S(int value)
        {
            return (int)Math.Round(value * Scale);
        }

        internal static Size S(int width, int height)
        {
            return new Size(S(width), S(height));
        }
    }

    // ------------------------------------------------------------- 应用图标
    internal static class AppIcon
    {
        private static Icon cached;

        internal static Icon Get(int size)
        {
            if (cached == null)
            {
                try
                {
                    Icon big = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                    if (big != null) cached = new Icon(big, 32, 32);
                }
                catch
                {
                }
                if (cached == null) cached = SystemIcons.Application;
            }
            if (size >= 32) return cached;
            try
            {
                return new Icon(cached, size, size);
            }
            catch
            {
                return cached;
            }
        }
    }

    // ------------------------------------------------------------- UI 小工具
    internal static class Ui
    {
        internal static Label Lbl(string text, int x, int y)
        {
            Label l = new Label();
            l.AutoSize = true;
            l.Text = text;
            l.Location = new Point(Dpi.S(x), Dpi.S(y));
            return l;
        }

        internal static Label Gray(string text, int x, int y, int w, int h)
        {
            Label l = new Label();
            l.AutoSize = false;
            l.Text = text;
            l.ForeColor = SystemColors.GrayText;
            l.SetBounds(Dpi.S(x), Dpi.S(y), Dpi.S(w), Dpi.S(h));
            return l;
        }

        internal static Label Wrap(string text, int x, int y, int w, int h)
        {
            Label l = new Label();
            l.AutoSize = false;
            l.Text = text;
            l.SetBounds(Dpi.S(x), Dpi.S(y), Dpi.S(w), Dpi.S(h));
            return l;
        }

        internal static Label Val(int x, int y, int w)
        {
            Label l = new Label();
            l.AutoSize = false;
            l.TextAlign = ContentAlignment.MiddleRight;
            l.SetBounds(Dpi.S(x), Dpi.S(y), Dpi.S(w), Dpi.S(24));
            return l;
        }

        internal static Button Btn(string text, int x, int y, int w, int h)
        {
            Button b = new Button();
            b.Text = text;
            b.SetBounds(Dpi.S(x), Dpi.S(y), Dpi.S(w), Dpi.S(h));
            return b;
        }

        internal static CheckBox Chk(string text, int x, int y, int w, int h)
        {
            CheckBox c = new CheckBox();
            c.Text = text;
            c.AutoSize = false;
            c.SetBounds(Dpi.S(x), Dpi.S(y), Dpi.S(w), Dpi.S(h));
            return c;
        }

        internal static TrackBar Trk(int x, int y, int w, int min, int max)
        {
            TrackBar t = new TrackBar();
            t.AutoSize = false;
            t.Minimum = min;
            t.Maximum = max;
            t.TickStyle = TickStyle.None;
            t.SmallChange = 1;
            t.LargeChange = 2;
            t.SetBounds(Dpi.S(x), Dpi.S(y), Dpi.S(w), Dpi.S(34));
            return t;
        }

        internal static ComboBox Cmb(int x, int y, int w, int h)
        {
            ComboBox c = new ComboBox();
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.SetBounds(Dpi.S(x), Dpi.S(y), Dpi.S(w), Dpi.S(h));
            return c;
        }

        internal static NumericUpDown Num(int x, int y, int w, int min, int max, int value)
        {
            NumericUpDown n = new NumericUpDown();
            n.Minimum = min;
            n.Maximum = max;
            n.Value = Math.Max(min, Math.Min(max, value));
            n.Increment = 1;
            n.TextAlign = HorizontalAlignment.Right;
            n.SetBounds(Dpi.S(x), Dpi.S(y), Dpi.S(w), Dpi.S(26));
            return n;
        }

        internal static Font Bold(float points)
        {
            return new Font(SystemFonts.MessageBoxFont.FontFamily, points, FontStyle.Bold);
        }
    }

    // ------------------------------------------------------------------ 配置
    internal sealed class Config
    {
        internal static readonly Color[] Palette = new Color[]
        {
            Color.FromArgb(0, 255, 0),       // 绿
            Color.FromArgb(255, 70, 70),    // 红
            Color.FromArgb(0, 255, 255),    // 青
            Color.FromArgb(255, 0, 255),    // 品红
            Color.FromArgb(255, 255, 255),  // 白
            Color.FromArgb(255, 255, 0),    // 黄
            Color.FromArgb(255, 165, 0),    // 橙
            Color.FromArgb(80, 170, 255)    // 蓝
        };

        internal static readonly string[] ColorNames = { "绿", "红", "青", "品红", "白", "黄", "橙", "蓝" };
        internal static readonly string[] StyleNames = { "十字", "圆点", "圆环", "T 形", "叉形" };

        internal int Version = 2;
        internal int Style = 0;
        internal int Length = 12;
        internal int Thickness = 2;
        internal int Gap = 5;
        internal int DotSize = 3;
        internal int ColorIndex = 0;
        internal int ColorArgb = unchecked((int)0xFF00FF00);
        internal bool Dot = true;
        internal bool Outline = true;
        internal bool Visible = true;
        internal int Opacity = 100;
        internal int MonitorIndex = 0;
        internal int OffsetX = 0;
        internal int OffsetY = 0;
        internal bool ShowPanelOnStart = true;
        internal bool RunAtStartup = false;
        internal bool StartupMinimized = false;
        internal bool HotkeysEnabled = true;
        internal int CloseAction = 0;
        internal int PanelX = int.MinValue;
        internal int PanelY = int.MinValue;
        internal int TabIndex = 0;
        internal bool ShowGuide = true;

        internal static string FolderPath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MiniCrosshair");
            }
        }

        internal static string FilePath
        {
            get { return Path.Combine(FolderPath, "settings.ini"); }
        }

        internal Color CoreColor
        {
            get
            {
                if (ColorIndex >= 0 && ColorIndex < Palette.Length) return Palette[ColorIndex];
                return Color.FromArgb(ColorArgb);
            }
        }

        internal string ColorName
        {
            get
            {
                if (ColorIndex >= 0 && ColorIndex < ColorNames.Length) return ColorNames[ColorIndex];
                return "自定义";
            }
        }

        internal void SetColor(Color c)
        {
            int argb = c.ToArgb();
            for (int i = 0; i < Palette.Length; i++)
            {
                if (Palette[i].ToArgb() == argb)
                {
                    ColorIndex = i;
                    ColorArgb = argb;
                    return;
                }
            }
            ColorIndex = -1;
            ColorArgb = argb;
        }

        internal static Config Load()
        {
            Config c = new Config();
            bool hasFile = false;
            bool sawColorArgb = false;
            try
            {
                hasFile = File.Exists(FilePath);
                if (hasFile)
                {
                    foreach (string raw in File.ReadAllLines(FilePath))
                    {
                        string line = raw.Trim();
                        if (line.Length == 0 || line[0] == '#' || line[0] == ';') continue;
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;
                        string key = line.Substring(0, eq).Trim();
                        string val = line.Substring(eq + 1).Trim();
                        int n;
                        bool b;
                        if (key.Equals("Version", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.Version = n;
                        else if (key.Equals("Style", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.Style = n;
                        else if (key.Equals("Length", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.Length = n;
                        else if (key.Equals("Thickness", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.Thickness = n;
                        else if (key.Equals("Gap", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.Gap = n;
                        else if (key.Equals("DotSize", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.DotSize = n;
                        else if (key.Equals("ColorIndex", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.ColorIndex = n;
                        else if (key.Equals("ColorArgb", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) { c.ColorArgb = n; sawColorArgb = true; }
                        else if (key.Equals("Dot", StringComparison.OrdinalIgnoreCase) && bool.TryParse(val, out b)) c.Dot = b;
                        else if (key.Equals("Outline", StringComparison.OrdinalIgnoreCase) && bool.TryParse(val, out b)) c.Outline = b;
                        else if (key.Equals("Visible", StringComparison.OrdinalIgnoreCase) && bool.TryParse(val, out b)) c.Visible = b;
                        else if (key.Equals("Opacity", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.Opacity = n;
                        else if (key.Equals("MonitorIndex", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.MonitorIndex = n;
                        else if (key.Equals("OffsetX", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.OffsetX = n;
                        else if (key.Equals("OffsetY", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.OffsetY = n;
                        else if (key.Equals("ShowPanelOnStart", StringComparison.OrdinalIgnoreCase) && bool.TryParse(val, out b)) c.ShowPanelOnStart = b;
                        else if (key.Equals("RunAtStartup", StringComparison.OrdinalIgnoreCase) && bool.TryParse(val, out b)) c.RunAtStartup = b;
                        else if (key.Equals("StartupMinimized", StringComparison.OrdinalIgnoreCase) && bool.TryParse(val, out b)) c.StartupMinimized = b;
                        else if (key.Equals("HotkeysEnabled", StringComparison.OrdinalIgnoreCase) && bool.TryParse(val, out b)) c.HotkeysEnabled = b;
                        else if (key.Equals("CloseAction", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.CloseAction = n;
                        else if (key.Equals("PanelX", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.PanelX = n;
                        else if (key.Equals("PanelY", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.PanelY = n;
                        else if (key.Equals("TabIndex", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out n)) c.TabIndex = n;
                        else if (key.Equals("ShowGuide", StringComparison.OrdinalIgnoreCase) && bool.TryParse(val, out b)) c.ShowGuide = b;
                    }
                }
            }
            catch
            {
                // 配置损坏：退回默认值
            }

            // 从 v1 升级：旧配置没有 ColorArgb，用调色板颜色补齐
            if (!sawColorArgb)
            {
                if (c.ColorIndex >= 0 && c.ColorIndex < Palette.Length) c.ColorArgb = Palette[c.ColorIndex].ToArgb();
            }

            c.Style = Clamp(c.Style, 0, StyleNames.Length - 1);
            c.Length = Clamp(c.Length, 2, 100);
            c.Thickness = Clamp(c.Thickness, 1, 12);
            c.Gap = Clamp(c.Gap, 0, 40);
            c.DotSize = Clamp(c.DotSize, 2, 40);
            if (c.ColorIndex < -1 || c.ColorIndex >= Palette.Length) c.ColorIndex = 0;
            c.Opacity = Clamp(c.Opacity, 20, 100);
            c.MonitorIndex = Math.Max(0, c.MonitorIndex);
            c.OffsetX = Clamp(c.OffsetX, -3000, 3000);
            c.OffsetY = Clamp(c.OffsetY, -3000, 3000);
            c.CloseAction = Clamp(c.CloseAction, 0, 2);
            c.TabIndex = Clamp(c.TabIndex, 0, 2);
            c.Version = 2;

            // 全新的配置（以前没用过）：显示引导
            if (!hasFile) c.ShowGuide = true;

            return c;
        }

        internal void Save()
        {
            try
            {
                Directory.CreateDirectory(FolderPath);
                string[] lines = new string[]
                {
                    "# MiniCrosshair " + VersionInfo.Number + " 设置",
                    "# 删除本文件可恢复默认设置",
                    "Version=" + Version,
                    "Style=" + Style,
                    "Length=" + Length,
                    "Thickness=" + Thickness,
                    "Gap=" + Gap,
                    "DotSize=" + DotSize,
                    "ColorIndex=" + ColorIndex,
                    "ColorArgb=" + ColorArgb,
                    "Dot=" + (Dot ? "True" : "False"),
                    "Outline=" + (Outline ? "True" : "False"),
                    "Visible=" + (Visible ? "True" : "False"),
                    "Opacity=" + Opacity,
                    "MonitorIndex=" + MonitorIndex,
                    "OffsetX=" + OffsetX,
                    "OffsetY=" + OffsetY,
                    "ShowPanelOnStart=" + (ShowPanelOnStart ? "True" : "False"),
                    "RunAtStartup=" + (RunAtStartup ? "True" : "False"),
                    "StartupMinimized=" + (StartupMinimized ? "True" : "False"),
                    "HotkeysEnabled=" + (HotkeysEnabled ? "True" : "False"),
                    "CloseAction=" + CloseAction,
                    "PanelX=" + PanelX,
                    "PanelY=" + PanelY,
                    "TabIndex=" + TabIndex,
                    "ShowGuide=" + (ShowGuide ? "True" : "False")
                };
                File.WriteAllLines(FilePath, lines, new System.Text.UTF8Encoding(true));
            }
            catch
            {
            }
        }

        internal void ResetAppearance()
        {
            Style = 0;
            Length = 12;
            Thickness = 2;
            Gap = 5;
            DotSize = 3;
            ColorIndex = 0;
            ColorArgb = Palette[0].ToArgb();
            Dot = true;
            Outline = true;
            Opacity = 100;
            OffsetX = 0;
            OffsetY = 0;
        }

        private static int Clamp(int v, int min, int max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }
    }

    // --------------------------------------------------------------- 开机自启
    internal static class Autostart
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "MiniCrosshair";

        internal static void Sync(bool enabled)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key == null) return;
                    if (enabled)
                    {
                        string cmd = "\"" + Application.ExecutablePath + "\" --startup";
                        object cur = key.GetValue(ValueName);
                        if (cur == null || !cur.ToString().Equals(cmd, StringComparison.OrdinalIgnoreCase))
                        {
                            key.SetValue(ValueName, cmd);
                        }
                    }
                    else if (key.GetValue(ValueName) != null)
                    {
                        key.DeleteValue(ValueName, false);
                    }
                }
            }
            catch
            {
                // 注册表不可写时忽略（只影响开机启动）
            }
        }
    }

    // ------------------------------------------------------------- 准星绘制
    internal static class CrosshairRenderer
    {
        internal static int WindowSize(Config c)
        {
            int arm = c.Gap + c.Length;
            int thick = c.Thickness;
            if (c.Dot || c.Style == 1) thick = Math.Max(thick, c.DotSize);
            int ext = arm + thick + (c.Outline ? 4 : 0) + 8;
            int size = ext * 2;
            if (size < 48) size = 48;
            return size;
        }

        internal static void Draw(Graphics g, int cx, int cy, Config c, float scale)
        {
            int t = Math.Max(1, (int)Math.Round(c.Thickness * scale));
            int len = Math.Max(1, (int)Math.Round(c.Length * scale));
            int gap = (int)Math.Round(c.Gap * scale);
            int dot = Math.Max(2, (int)Math.Round(c.DotSize * scale));
            int edge = c.Outline ? Math.Max(1, (int)Math.Round(scale)) : 0;
            Color core = c.CoreColor;

            switch (c.Style)
            {
                case 1: // 圆点
                    break;
                case 2: // 圆环
                    DrawCircle(g, cx, cy, gap + len, t, edge, core);
                    break;
                case 3: // T 形
                    DrawT(g, cx, cy, gap, len, t, edge, core);
                    break;
                case 4: // 叉形
                    DrawX(g, cx, cy, gap, len, t, edge, core, scale);
                    break;
                default: // 十字
                    DrawCross(g, cx, cy, gap, len, t, edge, core);
                    break;
            }

            if (c.Dot || c.Style == 1) DrawDot(g, cx, cy, dot, edge, core);
        }

        private static void FillArms(Graphics g, Rectangle[] arms, int edge, Color core)
        {
            if (edge > 0)
            {
                using (SolidBrush black = new SolidBrush(Color.Black))
                {
                    foreach (Rectangle r in arms)
                    {
                        g.FillRectangle(black, r.X - edge, r.Y - edge, r.Width + edge * 2, r.Height + edge * 2);
                    }
                }
            }
            using (SolidBrush brush = new SolidBrush(core))
            {
                foreach (Rectangle r in arms)
                {
                    g.FillRectangle(brush, r);
                }
            }
        }

        private static void DrawCross(Graphics g, int cx, int cy, int gap, int len, int t, int edge, Color core)
        {
            int half = t / 2;
            Rectangle[] arms = new Rectangle[]
            {
                new Rectangle(cx - gap - len, cy - half, len, t),
                new Rectangle(cx + gap, cy - half, len, t),
                new Rectangle(cx - half, cy - gap - len, t, len),
                new Rectangle(cx - half, cy + gap, t, len)
            };
            FillArms(g, arms, edge, core);
        }

        private static void DrawT(Graphics g, int cx, int cy, int gap, int len, int t, int edge, Color core)
        {
            int half = t / 2;
            Rectangle[] arms = new Rectangle[]
            {
                new Rectangle(cx - half, cy - gap - len, t, len),
                new Rectangle(cx - gap - len, cy - half, len, t),
                new Rectangle(cx + gap, cy - half, len, t)
            };
            FillArms(g, arms, edge, core);
        }

        private static void DrawDot(Graphics g, int cx, int cy, int size, int edge, Color core)
        {
            int x = cx - size / 2;
            int y = cy - size / 2;
            if (edge > 0)
            {
                using (SolidBrush black = new SolidBrush(Color.Black))
                {
                    g.FillRectangle(black, x - edge, y - edge, size + edge * 2, size + edge * 2);
                }
            }
            using (SolidBrush brush = new SolidBrush(core))
            {
                g.FillRectangle(brush, x, y, size, size);
            }
        }

        private static void DrawCircle(Graphics g, int cx, int cy, int radius, int t, int edge, Color core)
        {
            int r = Math.Max(1, radius) + t / 2;
            if (edge > 0)
            {
                using (Pen black = new Pen(Color.Black, t + edge * 2))
                {
                    g.DrawEllipse(black, cx - r, cy - r, r * 2, r * 2);
                }
            }
            using (Pen pen = new Pen(core, t))
            {
                g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
            }
        }

        private static void DrawX(Graphics g, int cx, int cy, int gap, int len, int t, int edge, Color core, float scale)
        {
            double k = 0.7071067811865476;
            int inner = (int)Math.Round(gap * k);
            int outer = (int)Math.Round((gap + len) * k);
            PointF[] starts = new PointF[]
            {
                new PointF(cx - inner, cy - inner),
                new PointF(cx + inner, cy - inner),
                new PointF(cx - inner, cy + inner),
                new PointF(cx + inner, cy + inner)
            };
            PointF[] ends = new PointF[]
            {
                new PointF(cx - outer, cy - outer),
                new PointF(cx + outer, cy - outer),
                new PointF(cx - outer, cy + outer),
                new PointF(cx + outer, cy + outer)
            };
            if (edge > 0)
            {
                using (Pen black = new Pen(Color.Black, t + edge * 2))
                {
                    for (int i = 0; i < 4; i++) g.DrawLine(black, starts[i], ends[i]);
                }
            }
            using (Pen pen = new Pen(core, t))
            {
                for (int i = 0; i < 4; i++) g.DrawLine(pen, starts[i], ends[i]);
            }
        }
    }

    // ------------------------------------------------------------ 预览画布
    internal sealed class PreviewPanel : Panel
    {
        private readonly App app;

        internal PreviewPanel(App app)
        {
            this.app = app;
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.FromArgb(30, 30, 34);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            int w = Width;
            int h = Height;
            using (Pen guide = new Pen(Color.FromArgb(45, 255, 255, 255)))
            {
                g.DrawLine(guide, w / 2, 0, w / 2, h);
                g.DrawLine(guide, 0, h / 2, w, h / 2);
            }
            using (SolidBrush caption = new SolidBrush(Color.FromArgb(110, 200, 200, 200)))
            using (Font font = new Font(SystemFonts.MessageBoxFont.FontFamily, 8f))
            {
                g.DrawString("预览", font, caption, Dpi.S(8), Dpi.S(6));
            }
            CrosshairRenderer.Draw(g, w / 2, h / 2, app.Cfg, Dpi.Scale * 1.6f);
        }
    }

    // ------------------------------------------------------------ 准星窗口
    internal sealed class OverlayForm : Form
    {
        private const int HK_TOGGLE = 1;
        private const int HK_COLOR = 2;
        private const int HK_BIGGER = 3;
        private const int HK_SMALLER = 4;
        private const int HK_DOT = 5;
        private const int HK_QUIT = 6;
        private const int HK_PANEL = 7;
        private const int HK_STYLE = 8;

        private static readonly Color KeyColor = Color.FromArgb(1, 2, 3);

        private readonly App app;
        private bool startupHandled;
        private bool readyNotified;
        private bool hotkeysActive;

        internal int HotkeyFailures;

        internal OverlayForm(App app)
        {
            this.app = app;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            MinimizeBox = false;
            MaximizeBox = false;
            BackColor = KeyColor;
            TransparencyKey = KeyColor;
            Text = VersionInfo.Name;
            Icon = AppIcon.Get(32);
            ApplyConfig();
        }

        protected override void SetVisibleCore(bool value)
        {
            if (!startupHandled)
            {
                startupHandled = true;
                if (!app.Cfg.Visible)
                {
                    base.SetVisibleCore(false);
                    return;
                }
            }
            base.SetVisibleCore(value);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_LAYERED | Native.WS_EX_TRANSPARENT
                            | Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RegisterHotkeys();
            ApplyOpacity();
            if (!readyNotified)
            {
                readyNotified = true;
                BeginInvoke((Action)delegate { app.OnOverlayReady(); });
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            ApplyOpacity();
        }

        internal void ApplyConfig()
        {
            int size = CrosshairRenderer.WindowSize(app.Cfg);
            Size = new Size(size, size);
            Rectangle screen = app.TargetScreenBounds();
            int x = screen.Left + (screen.Width - size) / 2 + app.Cfg.OffsetX;
            int y = screen.Top + (screen.Height - size) / 2 + app.Cfg.OffsetY;
            Location = new Point(x, y);
            ApplyOpacity();
            Invalidate();
        }

        internal void ApplyOpacity()
        {
            if (!IsHandleCreated) return;
            try
            {
                int percent = app.Cfg.Opacity;
                if (percent < 1) percent = 1;
                if (percent > 100) percent = 100;
                byte alpha = (byte)Math.Round(255.0 * percent / 100.0);
                Native.SetLayeredWindowAttributes(Handle, (uint)ColorTranslator.ToWin32(KeyColor), alpha,
                    Native.LWA_COLORKEY | Native.LWA_ALPHA);
            }
            catch
            {
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(KeyColor);
            CrosshairRenderer.Draw(g, ClientSize.Width / 2, ClientSize.Height / 2, app.Cfg, 1f);
            ApplyOpacity();
        }

        internal void RegisterHotkeys()
        {
            UnregisterHotkeys();
            HotkeyFailures = 0;
            if (!app.Cfg.HotkeysEnabled)
            {
                return;
            }
            hotkeysActive = true;
            uint mod = Native.MOD_CONTROL | Native.MOD_ALT;
            if (!Native.RegisterHotKey(Handle, HK_TOGGLE, mod, (uint)Keys.X)) HotkeyFailures++;
            if (!Native.RegisterHotKey(Handle, HK_COLOR, mod, (uint)Keys.C)) HotkeyFailures++;
            if (!Native.RegisterHotKey(Handle, HK_BIGGER, mod, (uint)Keys.Up)) HotkeyFailures++;
            if (!Native.RegisterHotKey(Handle, HK_SMALLER, mod, (uint)Keys.Down)) HotkeyFailures++;
            if (!Native.RegisterHotKey(Handle, HK_DOT, mod, (uint)Keys.D)) HotkeyFailures++;
            if (!Native.RegisterHotKey(Handle, HK_QUIT, mod, (uint)Keys.Q)) HotkeyFailures++;
            if (!Native.RegisterHotKey(Handle, HK_PANEL, mod, (uint)Keys.Z)) HotkeyFailures++;
            if (!Native.RegisterHotKey(Handle, HK_STYLE, mod, (uint)Keys.S)) HotkeyFailures++;
        }

        internal void UnregisterHotkeys()
        {
            hotkeysActive = false;
            for (int id = HK_TOGGLE; id <= HK_STYLE; id++)
            {
                try { Native.UnregisterHotKey(Handle, id); }
                catch { }
            }
        }

        internal bool HotkeysActive
        {
            get { return hotkeysActive; }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_HOTKEY)
            {
                switch (m.WParam.ToInt32())
                {
                    case HK_TOGGLE: app.ToggleVisible(); break;
                    case HK_COLOR: app.NextColor(); break;
                    case HK_BIGGER: app.AdjustLength(2); break;
                    case HK_SMALLER: app.AdjustLength(-2); break;
                    case HK_DOT: app.ToggleDot(); break;
                    case HK_QUIT: app.Exit(); break;
                    case HK_PANEL: app.ShowPanel(); break;
                    case HK_STYLE: app.NextStyle(); break;
                }
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            UnregisterHotkeys();
            base.OnFormClosing(e);
        }
    }

    // ------------------------------------------------------------ 控制面板
    internal sealed class ControlPanel : Form
    {
        private readonly App app;
        private bool syncing;
        private bool forceClose;

        private TabControl tabs;
        private PreviewPanel preview;
        private ComboBox cmbStyle;
        private ComboBox cmbMonitor;
        private readonly List<Button> colorButtons = new List<Button>();
        private Button btnCustomColor;
        private TrackBar tbLen;
        private TrackBar tbThick;
        private TrackBar tbGap;
        private TrackBar tbDotSize;
        private TrackBar tbOpacity;
        private Label lblLenVal;
        private Label lblThickVal;
        private Label lblGapVal;
        private Label lblDotSizeVal;
        private Label lblOpacityVal;
        private CheckBox chkVisible;
        private CheckBox chkDot;
        private CheckBox chkOutline;
        private CheckBox chkShowPanel;
        private CheckBox chkRunAtStartup;
        private CheckBox chkStartupMin;
        private CheckBox chkHotkeys;
        private NumericUpDown nudOffsetX;
        private NumericUpDown nudOffsetY;
        private Label lblStatus;
        private ToolTip tips;

        internal ControlPanel(App app)
        {
            this.app = app;
            AutoScaleMode = AutoScaleMode.None;
            Text = VersionInfo.FullName + " 控制面板";
            ClientSize = new Size(Dpi.S(500), Dpi.S(586));
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = true;
            TopMost = true;
            Font = SystemFonts.MessageBoxFont;
            Icon = AppIcon.Get(32);
            KeyPreview = true;

            tips = new ToolTip();
            tips.AutoPopDelay = 9000;
            tips.InitialDelay = 400;

            BuildHeader();
            BuildTabs();
            BuildBottomBar();
            RestoreGeometry();

            KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) Close();
            };
            FormClosing += PanelFormClosing;
        }

        // -------------------------------------------------------------- 布局
        private void BuildHeader()
        {
            PictureBox pic = new PictureBox();
            pic.Image = AppIcon.Get(32).ToBitmap();
            pic.SizeMode = PictureBoxSizeMode.StretchImage;
            pic.SetBounds(Dpi.S(16), Dpi.S(14), Dpi.S(32), Dpi.S(32));
            Controls.Add(pic);

            Label title = Ui.Lbl(VersionInfo.FullName, 58, 10);
            title.Font = Ui.Bold(12f);
            Controls.Add(title);

            Label sub = Ui.Lbl("轻量 · 免安装 · 单文件屏幕准星", 58, 42);
            sub.ForeColor = SystemColors.GrayText;
            Controls.Add(sub);
        }

        private void BuildTabs()
        {
            tabs = new TabControl();
            tabs.SetBounds(Dpi.S(12), Dpi.S(66), Dpi.S(476), Dpi.S(444));
            Controls.Add(tabs);

            TabPage pageStyle = new TabPage("准星");
            pageStyle.AutoScroll = true;
            tabs.TabPages.Add(pageStyle);
            BuildStylePage(pageStyle);

            TabPage pagePos = new TabPage("位置");
            pagePos.AutoScroll = true;
            tabs.TabPages.Add(pagePos);
            BuildPositionPage(pagePos);

            TabPage pageSettings = new TabPage("设置");
            pageSettings.AutoScroll = true;
            tabs.TabPages.Add(pageSettings);
            BuildSettingsPage(pageSettings);

            tabs.SelectedIndexChanged += delegate
            {
                if (syncing) return;
                if (tabs.SelectedIndex >= 0)
                {
                    app.Cfg.TabIndex = tabs.SelectedIndex;
                    app.Cfg.Save();
                }
            };
        }

        private void BuildStylePage(TabPage page)
        {
            preview = new PreviewPanel(app);
            preview.SetBounds(Dpi.S(10), Dpi.S(8), Dpi.S(448), Dpi.S(96));
            page.Controls.Add(preview);

            page.Controls.Add(Ui.Lbl("样式", 10, 118));
            cmbStyle = Ui.Cmb(70, 114, 180, 28);
            cmbStyle.Items.AddRange(new object[]
            {
                Config.StyleNames[0], Config.StyleNames[1], Config.StyleNames[2],
                Config.StyleNames[3], Config.StyleNames[4]
            });
            cmbStyle.SelectedIndexChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(cmbStyle);

            page.Controls.Add(Ui.Lbl("颜色", 10, 152));
            for (int i = 0; i < Config.Palette.Length; i++)
            {
                Button b = new Button();
                int index = i;
                b.SetBounds(Dpi.S(70 + i * 32), Dpi.S(150), Dpi.S(26), Dpi.S(26));
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = Color.DimGray;
                b.BackColor = Config.Palette[i];
                b.ForeColor = Luminance(Config.Palette[i]) > 140 ? Color.Black : Color.White;
                b.Tag = index;
                b.Click += delegate
                {
                    app.Cfg.SetColor(Config.Palette[index]);
                    OnCfgChanged();
                };
                page.Controls.Add(b);
                colorButtons.Add(b);
                tips.SetToolTip(b, "准星颜色：" + Config.ColorNames[i]);
            }
            btnCustomColor = Ui.Btn("自定义…", 330, 150, 128, 28);
            btnCustomColor.Click += delegate
            {
                using (ColorDialog dlg = new ColorDialog())
                {
                    dlg.FullOpen = true;
                    dlg.AnyColor = true;
                    dlg.Color = app.Cfg.CoreColor;
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        app.Cfg.SetColor(dlg.Color);
                        OnCfgChanged();
                    }
                }
            };
            page.Controls.Add(btnCustomColor);

            BuildSlider(page, "长度", 188, 2, 100, out tbLen, out lblLenVal);
            BuildSlider(page, "粗细", 226, 1, 12, out tbThick, out lblThickVal);
            BuildSlider(page, "间隙", 264, 0, 40, out tbGap, out lblGapVal);
            BuildSlider(page, "点大小", 302, 2, 40, out tbDotSize, out lblDotSizeVal);
            BuildSlider(page, "不透明度", 340, 20, 100, out tbOpacity, out lblOpacityVal);

            chkVisible = Ui.Chk("在屏幕上显示", 10, 378, 120, 26);
            chkVisible.CheckedChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(chkVisible);

            chkDot = Ui.Chk("显示中心点", 140, 378, 110, 26);
            chkDot.CheckedChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(chkDot);

            chkOutline = Ui.Chk("黑色描边", 260, 378, 120, 26);
            chkOutline.CheckedChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(chkOutline);

            tips.SetToolTip(preview, "实时预览。准星在屏幕上的实际大小与这里的样式一致。");
            tips.SetToolTip(cmbStyle, "准星样式：十字 / 圆点 / 圆环 / T 形 / 叉形");
            tips.SetToolTip(btnCustomColor, "选择任意颜色（会替换当前预设颜色）");
            tips.SetToolTip(tbLen, "准星每条臂的长度：2 ~ 100 像素");
            tips.SetToolTip(tbThick, "线条粗细：1 ~ 12 像素");
            tips.SetToolTip(tbGap, "准星中心留空的距离：0 ~ 40 像素");
            tips.SetToolTip(tbDotSize, "中心点大小：2 ~ 40 像素");
            tips.SetToolTip(tbOpacity, "准星整体不透明度：20% ~ 100%");
            tips.SetToolTip(chkVisible, "取消勾选后准星会从屏幕上隐藏，程序继续在后台运行");
            tips.SetToolTip(chkDot, "在准星正中心显示一个小圆点（或方点）");
            tips.SetToolTip(chkOutline, "给准星加一圈黑色描边，在亮色背景上也看得清");
        }

        private void BuildSlider(TabPage page, string text, int y, int min, int max,
            out TrackBar bar, out Label valueLabel)
        {
            page.Controls.Add(Ui.Lbl(text, 10, y + 4));
            bar = Ui.Trk(70, y, 300, min, max);
            bar.ValueChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(bar);
            valueLabel = Ui.Val(374, y + 2, 84);
            page.Controls.Add(valueLabel);
        }

        private void BuildPositionPage(TabPage page)
        {
            page.Controls.Add(Ui.Lbl("显示器", 10, 22));
            cmbMonitor = Ui.Cmb(90, 18, 270, 28);
            cmbMonitor.SelectedIndexChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(cmbMonitor);

            page.Controls.Add(Ui.Gray(
                "准星默认显示在所选显示器的正中央。\r\n如果游戏里的准星不在正中，可以用下面的偏移做微调。",
                10, 58, 448, 52));

            page.Controls.Add(Ui.Lbl("X 偏移", 10, 124));
            nudOffsetX = Ui.Num(90, 120, 110, -3000, 3000, 0);
            nudOffsetX.ValueChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(nudOffsetX);
            page.Controls.Add(Ui.Lbl("像素", 208, 124));

            page.Controls.Add(Ui.Lbl("Y 偏移", 10, 160));
            nudOffsetY = Ui.Num(90, 156, 110, -3000, 3000, 0);
            nudOffsetY.ValueChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(nudOffsetY);
            page.Controls.Add(Ui.Lbl("像素", 208, 160));

            Button btnCenter = Ui.Btn("居中", 240, 116, 120, 34);
            btnCenter.Click += delegate
            {
                app.Cfg.OffsetX = 0;
                app.Cfg.OffsetY = 0;
                nudOffsetX.Value = 0;
                nudOffsetY.Value = 0;
                OnCfgChanged();
            };
            page.Controls.Add(btnCenter);

            page.Controls.Add(Ui.Gray(
                "提示：按 Ctrl+Alt+↑ / ↓ 可快速调整准星大小。\r\n准星始终显示在最上层，鼠标点击会直接穿透它，不影响游戏操作。",
                10, 210, 448, 52));

            tips.SetToolTip(cmbMonitor, "准星显示在哪一块显示器上（多屏时有效）");
            tips.SetToolTip(nudOffsetX, "相对屏幕中心的水平偏移，负值向左");
            tips.SetToolTip(nudOffsetY, "相对屏幕中心的垂直偏移，负值向上");
            tips.SetToolTip(btnCenter, "把 X / Y 偏移清零，准星回到屏幕正中");
        }

        private void BuildSettingsPage(TabPage page)
        {
            chkShowPanel = Ui.Chk("启动软件时自动打开控制面板", 10, 14, 440, 26);
            chkShowPanel.CheckedChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(chkShowPanel);

            chkRunAtStartup = Ui.Chk("开机自动启动（登录 Windows 后自动运行）", 10, 46, 440, 26);
            chkRunAtStartup.CheckedChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(chkRunAtStartup);

            chkStartupMin = Ui.Chk("开机启动时，把控制面板最小化到任务栏", 10, 78, 440, 26);
            chkStartupMin.CheckedChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(chkStartupMin);

            chkHotkeys = Ui.Chk("启用全局快捷键", 10, 110, 440, 26);
            chkHotkeys.CheckedChanged += delegate { OnCfgChanged(); };
            page.Controls.Add(chkHotkeys);

            page.Controls.Add(Ui.Gray("全局快捷键（在所有程序中生效）", 10, 146, 440, 22));
            page.Controls.Add(Ui.Wrap(
                "Ctrl+Alt+X    显示 / 隐藏准星\r\n" +
                "Ctrl+Alt+Z    打开控制面板\r\n" +
                "Ctrl+Alt+C    切换颜色\r\n" +
                "Ctrl+Alt+S    切换样式\r\n" +
                "Ctrl+Alt+↑/↓  放大 / 缩小\r\n" +
                "Ctrl+Alt+D    中心点开关\r\n" +
                "Ctrl+Alt+Q    直接退出",
                10, 174, 448, 152));

            Button btnAbout = Ui.Btn("关于 MiniCrosshair…", 10, 336, 180, 34);
            btnAbout.Click += delegate { app.ShowAbout(); };
            page.Controls.Add(btnAbout);

            Button btnGuide = Ui.Btn("使用说明…", 200, 336, 130, 34);
            btnGuide.Click += delegate { app.ShowGuide(true); };
            page.Controls.Add(btnGuide);

            tips.SetToolTip(chkShowPanel, "程序启动时自动显示这个控制面板");
            tips.SetToolTip(chkRunAtStartup, "把本程序加入当前用户的 Windows 启动项，开机后自动运行");
            tips.SetToolTip(chkStartupMin, "开机启动时不弹出面板，只留在任务栏里，按 Ctrl+Alt+Z 可打开");
            tips.SetToolTip(chkHotkeys, "关闭后 Ctrl+Alt+… 这些全局快捷键不再生效");
            tips.SetToolTip(btnAbout, "版本信息、全部快捷键和注意事项");
            tips.SetToolTip(btnGuide, "重新查看上手提示");
        }

        private void BuildBottomBar()
        {
            lblStatus = Ui.Wrap("", 12, 518, 476, 22);
            lblStatus.ForeColor = SystemColors.GrayText;
            lblStatus.AutoEllipsis = true;
            Controls.Add(lblStatus);

            Button btnReset = Ui.Btn("恢复默认", 112, 548, 120, 32);
            btnReset.Click += delegate
            {
                app.Cfg.ResetAppearance();
                OnCfgChanged();
                SetStatus("已恢复默认外观设置");
            };
            Controls.Add(btnReset);

            Button btnMin = Ui.Btn("最小化", 240, 548, 120, 32);
            btnMin.Click += delegate
            {
                SaveGeometry();
                WindowState = FormWindowState.Minimized;
            };
            Controls.Add(btnMin);

            Button btnExit = Ui.Btn("退出程序", 368, 548, 120, 32);
            btnExit.Click += delegate { app.Exit(); };
            Controls.Add(btnExit);
        }

        private static int Luminance(Color c)
        {
            return (c.R * 299 + c.G * 587 + c.B * 114) / 1000;
        }

        // ------------------------------------------------------------ 同步
        internal void SyncFromConfig()
        {
            syncing = true;
            try
            {
                Config cfg = app.Cfg;
                int tabIndex = cfg.TabIndex;
                if (tabIndex < 0 || tabIndex >= tabs.TabPages.Count) tabIndex = 0;
                tabs.SelectedIndex = tabIndex;
                cmbStyle.SelectedIndex = cfg.Style;
                SetTrack(tbLen, cfg.Length);
                SetTrack(tbThick, cfg.Thickness);
                SetTrack(tbGap, cfg.Gap);
                SetTrack(tbDotSize, cfg.DotSize);
                SetTrack(tbOpacity, cfg.Opacity);
                chkVisible.Checked = cfg.Visible;
                chkDot.Checked = cfg.Dot;
                chkOutline.Checked = cfg.Outline;
                chkShowPanel.Checked = cfg.ShowPanelOnStart;
                chkRunAtStartup.Checked = cfg.RunAtStartup;
                chkStartupMin.Checked = cfg.StartupMinimized;
                chkStartupMin.Enabled = cfg.RunAtStartup;
                chkHotkeys.Checked = cfg.HotkeysEnabled;

                RebuildMonitorList();
                if (cmbMonitor.Items.Count > 0)
                {
                    int index = cfg.MonitorIndex;
                    if (index < 0 || index >= cmbMonitor.Items.Count) index = 0;
                    cmbMonitor.SelectedIndex = index;
                }

                nudOffsetX.Value = Math.Max(nudOffsetX.Minimum, Math.Min(nudOffsetX.Maximum, cfg.OffsetX));
                nudOffsetY.Value = Math.Max(nudOffsetY.Minimum, Math.Min(nudOffsetY.Maximum, cfg.OffsetY));

                UpdateValueLabels();
                UpdateColorButtons();
                preview.Invalidate();
            }
            finally
            {
                syncing = false;
            }
        }

        private static void SetTrack(TrackBar bar, int value)
        {
            if (value < bar.Minimum) value = bar.Minimum;
            if (value > bar.Maximum) value = bar.Maximum;
            bar.Value = value;
        }

        private void RebuildMonitorList()
        {
            Screen[] screens = Screen.AllScreens;
            cmbMonitor.BeginUpdate();
            try
            {
                cmbMonitor.Items.Clear();
                for (int i = 0; i < screens.Length; i++)
                {
                    string name = screens[i].Primary ? "主显示器" : "显示器 " + (i + 1);
                    cmbMonitor.Items.Add(name + "  (" + screens[i].Bounds.Width + " × " + screens[i].Bounds.Height + ")");
                }
            }
            finally
            {
                cmbMonitor.EndUpdate();
            }
        }

        private void UpdateValueLabels()
        {
            lblLenVal.Text = tbLen.Value + " px";
            lblThickVal.Text = tbThick.Value + " px";
            lblGapVal.Text = tbGap.Value + " px";
            lblDotSizeVal.Text = tbDotSize.Value + " px";
            lblOpacityVal.Text = tbOpacity.Value + " %";
        }

        private void UpdateColorButtons()
        {
            Config cfg = app.Cfg;
            for (int i = 0; i < colorButtons.Count; i++)
            {
                Button b = colorButtons[i];
                b.Text = (cfg.ColorIndex == i) ? "✓" : "";
            }
            if (cfg.ColorIndex < 0)
            {
                btnCustomColor.BackColor = cfg.CoreColor;
                btnCustomColor.ForeColor = Luminance(cfg.CoreColor) > 140 ? Color.Black : Color.White;
                btnCustomColor.Text = "自定义 ✓";
            }
            else
            {
                btnCustomColor.BackColor = SystemColors.Control;
                btnCustomColor.ForeColor = SystemColors.ControlText;
                btnCustomColor.Text = "自定义…";
            }
        }

        // ------------------------------------------------------------ 交互
        private void OnCfgChanged()
        {
            if (syncing) return;
            Config cfg = app.Cfg;

            cfg.Style = cmbStyle.SelectedIndex < 0 ? 0 : cmbStyle.SelectedIndex;
            cfg.Length = tbLen.Value;
            cfg.Thickness = tbThick.Value;
            cfg.Gap = tbGap.Value;
            cfg.DotSize = tbDotSize.Value;
            cfg.Opacity = tbOpacity.Value;
            cfg.Dot = chkDot.Checked;
            cfg.Outline = chkOutline.Checked;
            cfg.ShowPanelOnStart = chkShowPanel.Checked;
            cfg.StartupMinimized = chkStartupMin.Checked;
            cfg.OffsetX = (int)nudOffsetX.Value;
            cfg.OffsetY = (int)nudOffsetY.Value;
            if (cmbMonitor.SelectedIndex >= 0) cfg.MonitorIndex = cmbMonitor.SelectedIndex;

            if (chkRunAtStartup.Checked != cfg.RunAtStartup)
            {
                cfg.RunAtStartup = chkRunAtStartup.Checked;
                Autostart.Sync(cfg.RunAtStartup);
                chkStartupMin.Enabled = cfg.RunAtStartup;
            }

            if (chkHotkeys.Checked != cfg.HotkeysEnabled)
            {
                cfg.HotkeysEnabled = chkHotkeys.Checked;
                if (cfg.HotkeysEnabled) app.Overlay.RegisterHotkeys();
                else app.Overlay.UnregisterHotkeys();
            }

            if (chkVisible.Checked != cfg.Visible)
            {
                app.SetCrosshairVisible(chkVisible.Checked);
            }

            UpdateValueLabels();
            preview.Invalidate();
            app.NotifyConfigChanged();
        }

        // ------------------------------------------------------------ 状态栏
        internal void SetStatus(string text)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = SystemColors.GrayText;
        }

        internal void SetWarning(string text)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = Color.Firebrick;
        }

        internal void UpdateStatus()
        {
            UpdateStatus(false);
        }

        internal void UpdateStatus(bool justSaved)
        {
            if (app.Overlay != null && app.Overlay.HotkeyFailures > 0)
            {
                SetWarning("注意：有 " + app.Overlay.HotkeyFailures + " 个全局快捷键被其他程序占用");
            }
            else if (!app.Cfg.HotkeysEnabled)
            {
                SetStatus("全局快捷键已关闭 · 可在「设置」中重新启用");
            }
            else if (justSaved)
            {
                SetStatus("设置已保存 · Ctrl+Alt+Z 可随时打开本面板");
            }
            else
            {
                SetStatus("设置会自动保存 · " + VersionInfo.FullName + " · 配置目录 %APPDATA%\\MiniCrosshair");
            }
        }

        // ------------------------------------------------------------ 几何
        private void RestoreGeometry()
        {
            bool placed = false;
            if (app.Cfg.PanelX != int.MinValue && app.Cfg.PanelY != int.MinValue)
            {
                Point p = new Point(app.Cfg.PanelX, app.Cfg.PanelY);
                Rectangle rect = new Rectangle(p, Size);
                foreach (Screen s in Screen.AllScreens)
                {
                    Rectangle wa = s.WorkingArea;
                    Rectangle inter = Rectangle.Intersect(wa, rect);
                    if (inter.Width >= 120 && inter.Height >= 80)
                    {
                        Location = p;
                        placed = true;
                        break;
                    }
                }
            }
            if (!placed)
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
            }
        }

        internal void SaveGeometry()
        {
            try
            {
                Rectangle r = WindowState == FormWindowState.Minimized ? RestoreBounds : Bounds;
                app.Cfg.PanelX = r.Left;
                app.Cfg.PanelY = r.Top;
                app.Cfg.Save();
            }
            catch
            {
            }
        }

        internal void ForceClose()
        {
            forceClose = true;
            Close();
        }

        private void PanelFormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.WindowsShutDown || e.CloseReason == CloseReason.TaskManagerClosing)
            {
                SaveGeometry();
                return;
            }
            if (forceClose || app.Exiting)
            {
                SaveGeometry();
                return;
            }
            e.Cancel = true;
            BeginInvoke((Action)delegate { app.HandlePanelClose(); });
        }
    }

    // ------------------------------------------------------------ 关闭询问框
    internal sealed class CloseActionDialog : Form
    {
        internal int Result;
        internal bool Remember;

        private CheckBox chkRemember;

        private CloseActionDialog()
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = "关闭控制面板";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            TopMost = true;
            Font = SystemFonts.MessageBoxFont;
            Icon = AppIcon.Get(32);
            ClientSize = new Size(Dpi.S(440), Dpi.S(210));

            Controls.Add(Ui.Wrap("关闭控制面板后，准星还要继续运行吗？", 16, 14, 408, 26));
            Controls.Add(Ui.Gray(
                "最小化：面板收进任务栏，点任务栏按钮或按 Ctrl+Alt+Z 就能再打开，准星继续运行。\r\n" +
                "退出程序：准星和面板一起关掉。",
                16, 44, 408, 52));

            chkRemember = Ui.Chk("记住我的选择，以后不再询问", 16, 108, 300, 26);
            Controls.Add(chkRemember);

            Button bMin = Ui.Btn("最小化", 16, 156, 120, 34);
            Button bExit = Ui.Btn("退出程序", 152, 156, 120, 34);
            Button bCancel = Ui.Btn("取消", 288, 156, 120, 34);

            bMin.Click += delegate { Result = 1; Remember = chkRemember.Checked; Close(); };
            bExit.Click += delegate { Result = 2; Remember = chkRemember.Checked; Close(); };
            bCancel.Click += delegate { Result = 0; Close(); };

            Controls.Add(bMin);
            Controls.Add(bExit);
            Controls.Add(bCancel);
            AcceptButton = bMin;
            CancelButton = bCancel;
        }

        internal static int Ask(IWin32Window owner, out bool remember)
        {
            using (CloseActionDialog dlg = new CloseActionDialog())
            {
                dlg.ShowDialog(owner);
                remember = dlg.Remember;
                return dlg.Result;
            }
        }
    }

    // ---------------------------------------------------------------- 关于
    internal sealed class AboutDialog : Form
    {
        private AboutDialog()
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = "关于 " + VersionInfo.FullName;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            TopMost = true;
            Font = SystemFonts.MessageBoxFont;
            Icon = AppIcon.Get(32);
            ClientSize = new Size(Dpi.S(520), Dpi.S(390));

            Label title = Ui.Lbl(VersionInfo.FullName, 16, 14);
            title.Font = Ui.Bold(13f);
            Controls.Add(title);

            Label sub = Ui.Lbl("轻量、免安装的屏幕准星 · .NET Framework 4.6+", 16, 48);
            sub.ForeColor = SystemColors.GrayText;
            Controls.Add(sub);

            Controls.Add(Ui.Wrap(
                "快捷键：\r\n" +
                "Ctrl+Alt+X        显示 / 隐藏准星\r\n" +
                "Ctrl+Alt+Z        打开控制面板\r\n" +
                "Ctrl+Alt+C        切换颜色\r\n" +
                "Ctrl+Alt+S        切换样式\r\n" +
                "Ctrl+Alt+↑ / ↓    放大 / 缩小\r\n" +
                "Ctrl+Alt+D        中心点开关\r\n" +
                "Ctrl+Alt+Q        直接退出\r\n" +
                "\r\n" +
                "配置文件：%APPDATA%\\MiniCrosshair\\settings.ini\r\n" +
                "运行要求：Windows 7 及以上，.NET Framework 4.6+\r\n" +
                "\r\n" +
                "注意：独占全屏游戏无法显示任何覆盖层，请使用无边框窗口模式；\r\n" +
                "游戏以管理员身份运行时，本程序也需要以管理员身份运行；\r\n" +
                "部分反作弊系统会拦截第三方覆盖层，请先在竞技环境确认规则。",
                16, 78, 484, 258));

            Button btnFolder = Ui.Btn("打开配置文件夹", 16, 342, 160, 34);
            btnFolder.Click += delegate
            {
                try
                {
                    Directory.CreateDirectory(Config.FolderPath);
                    Process.Start("explorer.exe", "\"" + Config.FolderPath + "\"");
                }
                catch
                {
                }
            };
            Controls.Add(btnFolder);

            Button btnOk = Ui.Btn("确定", 408, 342, 96, 34);
            btnOk.Click += delegate { Close(); };
            Controls.Add(btnOk);
            AcceptButton = btnOk;
            CancelButton = btnOk;
        }

        internal static void Run(IWin32Window owner)
        {
            using (AboutDialog dlg = new AboutDialog())
            {
                dlg.ShowDialog(owner);
            }
        }
    }

    // ------------------------------------------------------------ 使用说明
    internal sealed class GuideDialog : Form
    {
        private GuideDialog()
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = "使用说明";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            TopMost = true;
            Font = SystemFonts.MessageBoxFont;
            Icon = AppIcon.Get(32);
            ClientSize = new Size(Dpi.S(520), Dpi.S(296));

            Label title = Ui.Lbl("欢迎使用 " + VersionInfo.FullName, 16, 14);
            title.Font = Ui.Bold(13f);
            Controls.Add(title);

            Controls.Add(Ui.Wrap(
                "这是一个轻量级屏幕准星：免安装、无后台网络，内存占用约 35 MB。\r\n" +
                "\r\n" +
                "· 双击桌面上的「屏幕准星」即可启动；\r\n" +
                "· 启动后会显示本控制面板和屏幕中央的准星；\r\n" +
                "· 点面板右上角的 X，会询问「最小化」还是「退出程序」；\r\n" +
                "· 面板不见了，按 Ctrl+Alt+Z 随时叫回来；\r\n" +
                "· 按 Ctrl+Alt+X 可以快速显示 / 隐藏准星；\r\n" +
                "· 所有设置都会自动保存，下次启动直接生效。",
                16, 52, 488, 186));

            Button btnOk = Ui.Btn("开始使用", 392, 248, 112, 34);
            btnOk.Click += delegate { Close(); };
            Controls.Add(btnOk);
            AcceptButton = btnOk;
            CancelButton = btnOk;
        }

        internal static void Run(IWin32Window owner)
        {
            using (GuideDialog dlg = new GuideDialog())
            {
                dlg.ShowDialog(owner);
            }
        }
    }

    // ------------------------------------------------------------- 应用主体
    internal sealed class App
    {
        internal Config Cfg;
        internal OverlayForm Overlay;
        internal ControlPanel Panel;
        internal NotifyIcon Tray;
        internal bool Exiting;

        private bool launchedByStartup;
        private ToolStripMenuItem miShow;
        private ToolStripMenuItem miDot;

        internal App()
        {
            Cfg = Config.Load();
        }

        internal void Run(bool byStartup)
        {
            launchedByStartup = byStartup;
            BuildTray();
            Overlay = new OverlayForm(this);
            Application.Run(Overlay);
        }

        internal Rectangle TargetScreenBounds()
        {
            Screen[] screens = Screen.AllScreens;
            int index = Cfg.MonitorIndex;
            if (index < 0 || index >= screens.Length) index = 0;
            if (Cfg.MonitorIndex != index) Cfg.MonitorIndex = index;
            return screens[index].Bounds;
        }

        // -------------------------------------------------------------- 托盘
        private void BuildTray()
        {
            Tray = new NotifyIcon();
            Tray.Icon = AppIcon.Get(16);
            Tray.Text = VersionInfo.FullName;
            Tray.DoubleClick += delegate { ShowPanel(); };

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(new ToolStripMenuItem("控制面板…", null, delegate { ShowPanel(); }));
            menu.Items.Add(new ToolStripMenuItem("使用说明…", null, delegate { ShowGuide(true); }));
            menu.Items.Add(new ToolStripSeparator());
            miShow = new ToolStripMenuItem("隐藏准星    Ctrl+Alt+X", null, delegate { ToggleVisible(); });
            menu.Items.Add(miShow);
            menu.Items.Add(new ToolStripMenuItem("切换颜色    Ctrl+Alt+C", null, delegate { NextColor(); }));
            menu.Items.Add(new ToolStripMenuItem("切换样式    Ctrl+Alt+S", null, delegate { NextStyle(); }));
            menu.Items.Add(new ToolStripMenuItem("放大    Ctrl+Alt+↑", null, delegate { AdjustLength(2); }));
            menu.Items.Add(new ToolStripMenuItem("缩小    Ctrl+Alt+↓", null, delegate { AdjustLength(-2); }));
            miDot = new ToolStripMenuItem("中心点    Ctrl+Alt+D", null, delegate { ToggleDot(); });
            menu.Items.Add(miDot);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("关于 " + VersionInfo.FullName, null, delegate { ShowAbout(); }));
            menu.Items.Add(new ToolStripMenuItem("退出    Ctrl+Alt+Q", null, delegate { Exit(); }));

            Tray.ContextMenuStrip = menu;
            UpdateTray();
        }

        internal void UpdateTray()
        {
            if (Tray == null) return;
            if (miShow != null) miShow.Text = (Cfg.Visible ? "隐藏准星" : "显示准星") + "    Ctrl+Alt+X";
            if (miDot != null) miDot.Checked = Cfg.Dot;
            string text = VersionInfo.Name + " | " + (Cfg.Visible ? "显示中" : "已隐藏") + " | " + Cfg.ColorName + " | 长度 " + Cfg.Length;
            if (text.Length > 63) text = text.Substring(0, 63);
            Tray.Text = text;
        }

        // ---------------------------------------------------------- 生命周期
        internal void OnOverlayReady()
        {
            Autostart.Sync(Cfg.RunAtStartup);

            if (Cfg.ShowPanelOnStart)
            {
                ShowPanel();
                if (launchedByStartup && Cfg.StartupMinimized && Panel != null)
                {
                    Panel.SaveGeometry();
                    Panel.WindowState = FormWindowState.Minimized;
                }
            }
            if (Cfg.ShowGuide) ShowGuide(false);
            if (Panel != null && !Panel.IsDisposed) Panel.UpdateStatus();
        }

        internal void ShowPanel()
        {
            if (Exiting) return;
            if (Panel == null || Panel.IsDisposed)
            {
                Panel = new ControlPanel(this);
                Panel.Show();
            }
            else
            {
                if (Panel.WindowState == FormWindowState.Minimized)
                {
                    Panel.WindowState = FormWindowState.Normal;
                }
                Panel.Show();
                Panel.BringToFront();
                Panel.Activate();
            }
            Panel.SyncFromConfig();
            Panel.UpdateStatus();
        }

        internal void HandlePanelClose()
        {
            if (Panel == null || Panel.IsDisposed) return;
            int action = Cfg.CloseAction;
            if (action == 0)
            {
                bool remember;
                action = CloseActionDialog.Ask(Panel, out remember);
                if (action == 0) return;
                if (remember)
                {
                    Cfg.CloseAction = action;
                    Cfg.Save();
                }
            }
            if (action == 1)
            {
                Panel.SaveGeometry();
                Panel.WindowState = FormWindowState.Minimized;
            }
            else if (action == 2)
            {
                Exit();
            }
        }

        internal void ShowGuide(bool manual)
        {
            IWin32Window owner = (Panel != null && Panel.Visible) ? (IWin32Window)Panel : null;
            GuideDialog.Run(owner);
            // 自动弹出的欢迎提示只显示一次；之后可以从「设置」或托盘菜单再次打开
            if (!manual && Cfg.ShowGuide)
            {
                Cfg.ShowGuide = false;
                Cfg.Save();
            }
        }

        internal void ShowAbout()
        {
            IWin32Window owner = (Panel != null && Panel.Visible) ? (IWin32Window)Panel : null;
            AboutDialog.Run(owner);
        }

        internal void Exit()
        {
            if (Exiting) return;
            Exiting = true;
            try
            {
                if (Panel != null && !Panel.IsDisposed)
                {
                    Panel.SaveGeometry();
                    Panel.ForceClose();
                }
                Panel = null;
                Cfg.Save();
                Autostart.Sync(Cfg.RunAtStartup);
                if (Tray != null)
                {
                    Tray.Visible = false;
                    Tray.Dispose();
                    Tray = null;
                }
                if (Overlay != null && !Overlay.IsDisposed) Overlay.Close();
            }
            catch
            {
            }
        }

        // ---------------------------------------------------------- 准星操作
        internal void ToggleVisible()
        {
            SetCrosshairVisible(!Cfg.Visible);
        }

        internal void SetCrosshairVisible(bool visible)
        {
            Cfg.Visible = visible;
            if (visible)
            {
                Overlay.Show();
                Overlay.ApplyConfig();
            }
            else
            {
                Overlay.Hide();
            }
            Cfg.Save();
            UpdateTray();
            if (Panel != null && !Panel.IsDisposed) Panel.SyncFromConfig();
        }

        internal void NextColor()
        {
            if (Cfg.ColorIndex < 0)
            {
                Cfg.ColorIndex = 0;
                Cfg.ColorArgb = Config.Palette[0].ToArgb();
            }
            else
            {
                Cfg.ColorIndex = (Cfg.ColorIndex + 1) % Config.Palette.Length;
                Cfg.ColorArgb = Config.Palette[Cfg.ColorIndex].ToArgb();
            }
            NotifyConfigChanged();
        }

        internal void NextStyle()
        {
            Cfg.Style = (Cfg.Style + 1) % Config.StyleNames.Length;
            NotifyConfigChanged();
        }

        internal void AdjustLength(int delta)
        {
            int value = Cfg.Length + delta;
            if (value < 2) value = 2;
            if (value > 100) value = 100;
            Cfg.Length = value;
            NotifyConfigChanged();
        }

        internal void ToggleDot()
        {
            Cfg.Dot = !Cfg.Dot;
            NotifyConfigChanged();
        }

        internal void NotifyConfigChanged()
        {
            Cfg.Save();
            if (Overlay != null && !Overlay.IsDisposed)
            {
                Overlay.ApplyConfig();
            }
            UpdateTray();
            if (Panel != null && !Panel.IsDisposed)
            {
                Panel.SyncFromConfig();
                Panel.UpdateStatus(true);
            }
        }
    }

    // ---------------------------------------------------------------- 入口
    internal static class Program
    {
        private const string MutexName = @"Local\MiniCrosshair.SingleInstance";
        private const string EventName = @"Local\MiniCrosshair.ShowPanel";

        private static Mutex instanceMutex;
        private static EventWaitHandle showPanelEvent;

        [STAThread]
        private static void Main(string[] args)
        {
            bool launchedByStartup = false;
            foreach (string arg in args)
            {
                if (string.Equals(arg, "--startup", StringComparison.OrdinalIgnoreCase)) launchedByStartup = true;
            }

            bool createdNew;
            instanceMutex = new Mutex(true, MutexName, out createdNew);
            if (!createdNew)
            {
                if (!launchedByStartup)
                {
                    try
                    {
                        using (EventWaitHandle ev = EventWaitHandle.OpenExisting(EventName))
                        {
                            ev.Set();
                        }
                    }
                    catch
                    {
                    }
                }
                return;
            }

            showPanelEvent = new EventWaitHandle(false, EventResetMode.AutoReset, EventName);

            Native.SetProcessDPIAware();
            Dpi.Init();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += delegate(object sender, ThreadExceptionEventArgs e)
            {
                ReportException(e.Exception);
            };
            AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
            {
                ReportException(e.ExceptionObject as Exception);
            };

            try
            {
                App app = new App();

                Thread waiter = new Thread(delegate()
                {
                    while (true)
                    {
                        try
                        {
                            showPanelEvent.WaitOne();
                            OverlayForm overlay = app.Overlay;
                            if (overlay != null && !overlay.IsDisposed)
                            {
                                overlay.BeginInvoke((Action)delegate { app.ShowPanel(); });
                            }
                        }
                        catch
                        {
                            // 继续等待下一次唤起
                        }
                    }
                });
                waiter.IsBackground = true;
                waiter.Name = "ShowPanelWaiter";
                waiter.Start();

                app.Run(launchedByStartup);
            }
            catch (Exception ex)
            {
                ReportException(ex);
            }
        }

        private static void ReportException(Exception ex)
        {
            if (ex == null) return;
            try
            {
                Directory.CreateDirectory(Config.FolderPath);
                File.AppendAllText(Path.Combine(Config.FolderPath, "error.log"),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + ex + Environment.NewLine + Environment.NewLine);
            }
            catch
            {
            }
            try
            {
                MessageBox.Show("MiniCrosshair 遇到错误：\r\n\r\n" + ex.Message + "\r\n\r\n详细信息已写入：\r\n" +
                    Path.Combine(Config.FolderPath, "error.log"), VersionInfo.Name,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch
            {
            }
            try
            {
                if (showPanelEvent != null) showPanelEvent.Close();
                if (instanceMutex != null) instanceMutex.ReleaseMutex();
            }
            catch
            {
            }
        }
    }
}
