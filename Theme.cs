using System; using System.Drawing; using System.Drawing.Drawing2D; using System.IO; using System.Media; using System.Runtime.InteropServices; using System.Windows.Forms;
namespace SoulsTrainer {
public static class T { // look and scaling
  public static float K = 1;
  public static readonly Color Bg = Color.FromArgb(21, 23, 28), Card = Color.FromArgb(31, 34, 41), Line = Color.FromArgb(52, 58, 69), Txt = Color.FromArgb(234, 238, 242), Dim = Color.FromArgb(146, 155, 168), Green = Color.FromArgb(52, 168, 83), Off = Color.FromArgb(66, 73, 86), Red = Color.FromArgb(226, 88, 80), Gold = Color.FromArgb(232, 180, 79), Pick = Color.FromArgb(44, 74, 116);
  [DllImport("uxtheme", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string a, string b);
  public static void Dark(Control c, string t) { c.HandleCreated += delegate { try { SetWindowTheme(c.Handle, t, null); } catch (Exception) { } }; }
  public static int Z(double v) { return (int)Math.Round(v * K); }
  public static Font F(float s, bool b) { return new Font("Segoe UI", s, b ? FontStyle.Bold : FontStyle.Regular); }
  public static Label L(Control p, string t, int x, int y, Color c, float s = 10, bool b = false) { var l = new Label { Text = t, AutoSize = true, Location = new Point(Z(x), Z(y)), ForeColor = c, Font = F(s, b), UseMnemonic = false, BackColor = Color.Transparent }; p.Controls.Add(l); return l; }
  public static Label W(Control p, int x, int y, int w, int h, Color c, float s = 10, bool b = false) { var l = L(p, "", x, y, c, s, b); l.AutoSize = false; l.AutoEllipsis = true; l.Size = new Size(Z(w), Z(h)); return l; }
  public static Btn B(Control p, string t, int x, int y, int w, int h, Color c, EventHandler f) { var b = new Btn { Text = t, Location = new Point(Z(x), Z(y)), Size = new Size(Z(w), Z(h)), BackColor = c, ForeColor = Txt, Font = F(10, false) }; b.Click += f; p.Controls.Add(b); return b; }
  public static TextBox E(Control p, int x, int y, int w) { var e = new TextBox { Location = new Point(Z(x), Z(y)), Width = Z(w), BackColor = Line, ForeColor = Txt, BorderStyle = BorderStyle.FixedSingle, Font = F(10, false) }; p.Controls.Add(e); return e; }
  public static GraphicsPath Round(RectangleF r, float d) { var g = new GraphicsPath(); g.AddArc(r.X, r.Y, d, d, 180, 90); g.AddArc(r.Right - d, r.Y, d, d, 270, 90); g.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); g.AddArc(r.X, r.Bottom - d, d, d, 90, 90); g.CloseFigure(); return g; }
  public static void Text(Graphics g, string t, Font f, Rectangle r, Color c, TextFormatFlags x) { TextRenderer.DrawText(g, t, f, r, c, x | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis); }
}
public class Btn : Control {
  bool hot;
  public Btn() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); SetStyle(ControlStyles.Selectable, false); Cursor = Cursors.Hand; }
  protected override void OnMouseEnter(EventArgs e) { hot = true; Invalidate(); base.OnMouseEnter(e); }
  protected override void OnMouseLeave(EventArgs e) { hot = false; Invalidate(); base.OnMouseLeave(e); }
  protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
  public void Go() { OnClick(EventArgs.Empty); }
  protected override void OnPaint(PaintEventArgs e) { var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor); using (var p = T.Round(new RectangleF(0, 0, Width - 1, Height - 1), T.Z(8))) using (var b = new SolidBrush(hot ? ControlPaint.Light(BackColor, 0.25f) : BackColor)) g.FillPath(b, p); T.Text(g, Text, Font, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter); }
}
public enum Look { Off, On, Failed, Table }
public class Pill : Control {
  public Look State { get; private set; }
  public void Show(Look s) { if (State != s) { State = s; Invalidate(); } }
  public Pill() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true); SetStyle(ControlStyles.Selectable, false); Cursor = Cursors.Hand; }
  protected override void OnPaint(PaintEventArgs e) {
    var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor); float h = Height - 2; var c = State == Look.Failed ? T.Red : State == Look.On ? T.Green : State == Look.Table ? T.Gold : T.Off;
    using (var p = T.Round(new RectangleF(1, 1, Width - 3, h), h - 1)) using (var b = new SolidBrush(c)) g.FillPath(b, p);
    if (State == Look.Table) { T.Text(g, "TABLE", Font, ClientRectangle, T.Bg, TextFormatFlags.HorizontalCenter); return; }
    bool on = State == Look.On; float d = h - T.Z(6), x = on ? Width - 2 - T.Z(3) - d : 1 + T.Z(3); g.FillEllipse(Brushes.White, x, 1 + T.Z(3), d, d); int k = (int)d + T.Z(4);
    T.Text(g, State == Look.Failed ? "!" : on ? "ON" : "OFF", Font, on ? new Rectangle(T.Z(4), 0, Width - k - T.Z(4), Height) : new Rectangle(k, 0, Width - k - T.Z(2), Height), Color.White, TextFormatFlags.HorizontalCenter); }
}
public class Win : Form {
  [DllImport("dwmapi")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int s);
  public Win(string t, int w, int h) { Text = t; try { using (var i = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("icon.ico")) if (i != null) Icon = new Icon(i, 256, 256); } catch (Exception) { } AutoScaleMode = AutoScaleMode.None; ClientSize = new Size(T.Z(w), T.Z(h)); BackColor = T.Bg; ForeColor = T.Txt; Font = T.F(10, false); FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen; DoubleBuffered = true; }
  protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); int v = 1; try { DwmSetWindowAttribute(Handle, 20, ref v, 4); } catch (Exception) { } }
}
public class DList : ListBox {
  public Action<Graphics, int, Rectangle, bool> Draw;
  public DList() { DrawMode = DrawMode.OwnerDrawFixed; BorderStyle = BorderStyle.None; BackColor = T.Card; ForeColor = T.Txt; IntegralHeight = false; T.Dark(this, "DarkMode_Explorer"); }
  protected override void OnDrawItem(DrawItemEventArgs e) { if (e.Index < 0 || e.Index >= Items.Count) return; bool s = (e.State & DrawItemState.Selected) != 0; using (var b = new SolidBrush(s ? T.Pick : T.Card)) e.Graphics.FillRectangle(b, e.Bounds); Draw(e.Graphics, e.Index, e.Bounds, s); }
}
public static class Snd {
  static SoundPlayer a, b; public static bool Mute;
  static SoundPlayer Make(double f) { int n = 3300; var m = new MemoryStream(); var w = new BinaryWriter(m); w.Write(0x46464952); w.Write(36 + n * 2); w.Write(0x45564157); w.Write(0x20746D66); w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(44100); w.Write(88200); w.Write((short)2); w.Write((short)16); w.Write(0x61746164); w.Write(n * 2); for (int i = 0; i < n; i++) w.Write((short)(Math.Sin(i * f * 2 * Math.PI / 44100) * 5000 * Math.Min(1, i / 200.0) * (1 - i / (double)n))); m.Position = 0; return new SoundPlayer(m); }
  public static void Play(bool on) { if (Mute) return; try { if (a == null) { a = Make(990); b = Make(520); } var s = on ? a : b; s.Stream.Position = 0; s.Play(); } catch (Exception) { } }
}
}
