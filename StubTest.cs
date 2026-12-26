// runs the call stub inside this test program against a stand-in function, never the game
using System; using System.Runtime.InteropServices; using System.Collections.Generic; using SoulsTrainer;
static class StubTest { [DllImport("kernel32")] static extern IntPtr VirtualAlloc(IntPtr a, IntPtr n, uint t, uint p); delegate long F(long a, long b, long c, long d);
  static void Main() { long m = (long)VirtualAlloc(IntPtr.Zero, (IntPtr)0x2000, 0x3000, 0x40); long target = m + 0x800, entry = m + 0xA00, tail = m + 0xC00;
    // target(SysV): rax = rdi + 2*rsi + 3*rdx + 4*rcx + 5*r8 + 6*r9 + args 7..10 ; also trashes caller-saved registers
    P(target, "48 8D 04 77 48 8D 14 52 48 01 D0 48 8D 04 88 4F 8D 04 80 4C 01 C0 4F 8D 0C 49 4A 8D 04 48 48 03 44 24 08 48 03 44 24 10 48 03 44 24 18 48 03 44 24 20 31 C9 31 D2 31 F6 31 FF 45 31 C0 45 31 C9 45 31 D2 45 31 DB C5 FC 57 C0 C3");
    byte[] orig = B("90 90 90 90 90 90 90 90 90 90 90 90 90 90 90 90 90 90 90 90"); var s = Game.Stub(m, orig, tail); Marshal.Copy(s, 0, (IntPtr)(m + 0x200), s.Length); Console.WriteLine("stub bytes " + s.Length); System.IO.File.WriteAllBytes("stub.bin", s);
    P(tail, "48 8D 04 11 4C 01 C0 4C 01 C8 C3"); // returns rcx+rdx+r8+r9, so lost registers show up
    var f = (F)Marshal.GetDelegateForFunctionPointer((IntPtr)(m + 0x200), typeof(F)); long r = f(1, 20, 300, 4000); Ck("no job: passes through", r == 4321 && Marshal.ReadInt32((IntPtr)m) == 0);
    Marshal.WriteInt64((IntPtr)(m + 8), target); long want = 0; int[] w = { 1, 2, 3, 4, 5, 6, 1, 1, 1, 1 }; for (int i = 0; i < 10; i++) { long v = 7 + i * 11; Marshal.WriteInt64((IntPtr)(m + 0x10 + i * 8), v); want += v * w[i]; }
    Marshal.WriteInt32((IntPtr)m, 1); r = f(1, 20, 300, 4000); Ck("job: registers survive", r == 4321); Ck("job: answer " + Marshal.ReadInt64((IntPtr)(m + 0x60)) + " want " + want, Marshal.ReadInt64((IntPtr)(m + 0x60)) == want); Ck("job: marked done", Marshal.ReadInt32((IntPtr)m) == 3); r = f(1, 20, 300, 4000); Ck("runs once only", r == 4321 && Marshal.ReadInt32((IntPtr)m) == 3); }
  static byte[] B(string s) { var q = s.Split(' '); var b = new byte[q.Length]; for (int i = 0; i < b.Length; i++) b[i] = Convert.ToByte(q[i], 16); return b; } static void P(long a, string s) { var b = B(s); Marshal.Copy(b, 0, (IntPtr)a, b.Length); } static void Ck(string n, bool ok) { Console.WriteLine((ok ? "PASS " : "FAIL ") + n); } }
