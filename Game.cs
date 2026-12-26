// Demon's Souls (Regaliant) trainer engine. Offline solo play only. Uses no network.
using System; using System.Collections.Generic; using System.Diagnostics; using System.Runtime.InteropServices; using System.Text;
namespace SoulsTrainer {
public class Game {
  [DllImport("kernel32", SetLastError = true)] static extern IntPtr OpenProcess(uint a, bool i, int p); [DllImport("kernel32")] static extern bool CloseHandle(IntPtr h);
  [DllImport("kernel32")] static extern bool ReadProcessMemory(IntPtr h, IntPtr a, byte[] b, IntPtr n, out IntPtr g); [DllImport("kernel32")] static extern bool WriteProcessMemory(IntPtr h, IntPtr a, byte[] b, IntPtr n, out IntPtr g);
  [DllImport("kernel32")] static extern IntPtr VirtualAllocEx(IntPtr h, IntPtr a, IntPtr n, uint t, uint p); [DllImport("kernel32")] static extern bool VirtualProtectEx(IntPtr h, IntPtr a, IntPtr n, uint p, out uint o);
  [DllImport("kernel32")] static extern bool FlushInstructionCache(IntPtr h, IntPtr a, IntPtr n); [DllImport("ntdll")] static extern int NtSuspendProcess(IntPtr h); [DllImport("ntdll")] static extern int NtResumeProcess(IntPtr h);
  // --- fixed places in game version 1.007 (the game always loads at 0x800000000) ---
  public const long NoDead = 0x8027CBC60, NoDamage = 0x8027CBD50, Exterminate = 0x8027CBB70, NoStamina = 0x8027CBF30, EquipLoad = 0x802724710, ItemLoad = 0x802724718;
  const long GameData = 0x8027E6948, ChrMan = 0x8027CF378, NameCheck = 0x8024B1208, CodeCheck = 0x800325975;
  public const long FnAddItem = 0x800432BE0, FnMaxHp = 0x800300100, FnMaxMp = 0x800300180, FnMaxSp = 0x8003001A0;
  const long HookAt = 0x80034D4D0; static readonly byte[] HookOrig = { 0x55, 0x48, 0x89, 0xE5, 0x41, 0x57, 0x41, 0x56, 0x41, 0x55, 0x41, 0x54, 0x53, 0x48, 0x81, 0xEC, 0xD8, 0x01, 0, 0 };
  const long Magic = 0x314C554F53534544; IntPtr h = IntPtr.Zero; long cave; bool hooked; public int Pid; public string Error = "";
  public bool Attached { get { return h != IntPtr.Zero; } }
  // two processes share this name; the game is the big one
  public static int Find() { int id = 0; long best = 500L << 20; foreach (var p in Process.GetProcessesByName("regaliant")) { try { if (p.WorkingSet64 > best) { best = p.WorkingSet64; id = p.Id; } } catch (Exception) { } p.Dispose(); } return id; }
  public byte[] Read(long a, int n) { var b = new byte[n]; IntPtr g; return a >= 65536 && ReadProcessMemory(h, (IntPtr)a, b, (IntPtr)n, out g) && (long)g == n ? b : null; }
  public bool Write(long a, byte[] b) { IntPtr g; return a >= 65536 && WriteProcessMemory(h, (IntPtr)a, b, (IntPtr)b.Length, out g) && (long)g == b.Length; }
  public int I(long a, int bad = -1) { var b = Read(a, 4); return b == null ? bad : BitConverter.ToInt32(b, 0); } public long Q(long a) { var b = Read(a, 8); return b == null ? 0 : BitConverter.ToInt64(b, 0); }
  public bool W(long a, int v) { return Write(a, BitConverter.GetBytes(v)); } public bool WF(long a, float v) { return Write(a, BitConverter.GetBytes(v)); }
  static bool Same(byte[] a, byte[] b) { if (a == null || a.Length != b.Length) return false; for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false; return true; }
  public bool Attach(int pid) { Drop(); h = OpenProcess(0x438 | 0x800, false, pid); if (h == IntPtr.Zero) { Error = "Windows would not let the trainer in. Close the game and start it normally, not as administrator."; return false; }
    var n = Read(NameCheck, 29); if (n == null) { Error = "The game is still loading."; Drop(); return false; }
    var c = Read(CodeCheck, 7); if (Encoding.ASCII.GetString(n) != "cp11_characters_playerNoDead\0" || !Same(c, new byte[] { 0xE7, 0x62, 0x4A, 0x02, 0x80, 0x38, 0x01 })) { Error = "This is not Demon's Souls 1.007. The trainer will not touch it."; Drop(); return false; }
    Pid = pid; cave = 0; hooked = false; // pick up our own hook if the trainer was killed earlier
    var j = Read(HookAt, 14); if (j != null && j[0] == 0xFF && j[1] == 0x25) { long m = BitConverter.ToInt64(j, 6) - 0x200; if (Q(m + 0x70) == Magic) { cave = m; hooked = true; } }
    return true; }
  public void Drop() { if (h != IntPtr.Zero) CloseHandle(h); h = IntPtr.Zero; Pid = 0; cave = 0; hooked = false; }
  public bool Alive() { return Attached && Read(NameCheck, 4) != null; }
  public long Player { get { long g = Q(GameData); return g == 0 ? 0 : Q(g + 0x10); } } public long Chr { get { long g = Q(ChrMan); return g == 0 ? 0 : Q(g + 0x258); } }
  public bool InGame { get { return Player != 0 && Chr != 0; } }
  public string Name(long p) { var b = Read(p + 0x98, 34); if (b == null) return ""; var s = Encoding.Unicode.GetString(b); int i = s.IndexOf('\0'); return i < 0 ? s : s.Substring(0, i); }
  // --- run one of the game's own functions from inside its own character update ---
  public static byte[] Stub(long m, byte[] orig, long back) { var c = new List<byte>(); Action<string> x = s => { foreach (var z in s.Split(' ')) c.Add(Convert.ToByte(z, 16)); };
    x("50 9C 48 B8"); c.AddRange(BitConverter.GetBytes(m)); x("83 38 01 0F 85"); int j1 = c.Count; x("00 00 00 00"); // push rax; pushfq; rax = block; is there a job?
    x("51 52 53 55 56 57 41 50 41 51 41 52 41 53"); x("B9 02 00 00 00 87 08 83 F9 01 0F 85"); int j2 = c.Count; x("00 00 00 00"); // save registers; only one thread may take the job
    x("48 89 E5 48 89 C3 48 81 EC 00 02 00 00 48 83 E4 C0"); // rbp = rsp; rbx = block; make room and align
    for (int i = 0; i < 8; i++) { x("C5 FC 11"); c.Add((byte)(0x84 | i << 3)); c.Add(0x24); c.AddRange(BitConverter.GetBytes(0x40 + i * 32)); } // save ymm0-7
    for (int i = 0; i < 4; i++) { x("48 8B 43"); c.Add((byte)(0x40 + i * 8)); x("48 89 44 24"); c.Add((byte)(i * 8)); } // arguments 7-10
    x("48 8B 7B 10 48 8B 73 18 48 8B 53 20 48 8B 4B 28 4C 8B 43 30 4C 8B 4B 38 31 C0 C5 F8 77 FF 53 08 48 89 43 60"); // arguments 1-6; call; keep the answer
    for (int i = 0; i < 8; i++) { x("C5 FC 10"); c.Add((byte)(0x84 | i << 3)); c.Add(0x24); c.AddRange(BitConverter.GetBytes(0x40 + i * 32)); }
    x("48 89 EC C7 03 03 00 00 00"); int l2 = c.Count; x("41 5B 41 5A 41 59 41 58 5F 5E 5D 5B 5A 59"); int l1 = c.Count; x("9D 58"); c.AddRange(orig); x("FF 25 00 00 00 00"); c.AddRange(BitConverter.GetBytes(back));
    var o = c.ToArray(); BitConverter.GetBytes(l1 - j1 - 4).CopyTo(o, j1); BitConverter.GetBytes(l2 - j2 - 4).CopyTo(o, j2); return o; }
  bool Code(byte[] from, byte[] to) { if (!Same(Read(HookAt, from.Length), from)) return false; uint o, o2; var n = (IntPtr)to.Length; NtSuspendProcess(h); try { if (!VirtualProtectEx(h, (IntPtr)HookAt, n, 0x40, out o)) return false; bool w = Write(HookAt, to); VirtualProtectEx(h, (IntPtr)HookAt, n, o, out o2); FlushInstructionCache(h, (IntPtr)HookAt, n); return w; } finally { NtResumeProcess(h); } }
  byte[] Jump() { var j = new byte[20]; for (int i = 14; i < 20; i++) j[i] = 0x90; j[0] = 0xFF; j[1] = 0x25; BitConverter.GetBytes(cave + 0x200).CopyTo(j, 6); return j; }
  bool Hook() { if (hooked) return true; if (cave == 0) { cave = (long)VirtualAllocEx(h, IntPtr.Zero, (IntPtr)0x1000, 0x3000, 0x40); if (cave == 0) return false; Write(cave + 0x70, BitConverter.GetBytes(Magic)); if (!Write(cave + 0x200, Stub(cave, HookOrig, HookAt + 20))) return false; FlushInstructionCache(h, (IntPtr)cave, (IntPtr)0x1000); } return hooked = Code(HookOrig, Jump()); }
  // the small code block stays in memory on purpose: a game thread may still be passing through it
  public bool Unhook() { if (!Attached || !hooked) return true; bool ok = Code(Jump(), HookOrig); if (ok) hooked = false; return ok; }
  public bool Call(long fn, out int result, params long[] a) { result = -1; if (!InGame || !Hook()) return false; int st = I(cave); if (st == 1 || st == 2) return false; var b = new byte[0x68]; BitConverter.GetBytes(fn).CopyTo(b, 8); for (int i = 0; i < a.Length; i++) BitConverter.GetBytes(a[i]).CopyTo(b, 0x10 + i * 8); Write(cave, b); W(cave, 1);
    for (int t = 0; t < 150; t++) { System.Threading.Thread.Sleep(10); if (I(cave) == 3) { result = I(cave + 0x60); return true; } } 
    if (I(cave) == 1) W(cave, 0); return false; }
  public long Scratch { get { return cave + 0x80; } }
  // --- items ---
  public static uint Kind(char t) { return t == 'W' ? 0u : t == 'A' ? 0x10000000u : t == 'R' ? 0x20000000u : 0x40000000u; }
  public string Give(char t, int id, int qty) { if (!InGame) return "Load your character first."; if (!Hook()) return "Could not connect to the game's item code."; W((long)Scratch, 0); int r; long p = Player; if (!Call(FnAddItem, out r, p + 0x130, Scratch, Kind(t), id, qty, 1, 1, 1, 0, 1)) return "The game did not answer. Unpause it and try again."; if (r != -1) return "";
    int why = I(p + 0x130 + 0x25C); return why == 1 ? "Too heavy. Turn on No weight limit first." : why == 2 ? "You already hold the most you can carry." : "The game does not accept that item."; }
  // base stat -> new maximum, keeping any bonus from rings
  public bool Refresh(int stat, int val) { long fn = stat == 0 ? FnMaxHp : stat == 1 ? FnMaxMp : FnMaxSp; int po = stat == 0 ? 0x18 : stat == 1 ? 0x24 : 0x34, co = stat == 0 ? 0x718 : stat == 1 ? 0x720 : 0x728, nb; long p = Player, c = Chr; int max = I(p + po), bas = I(p + po + 4); if (!Call(fn, out nb, val) || nb < 1 || nb > 9999 || bas < 1) return false; int nm = (int)((long)nb * max / bas); return W(p + po + 4, nb) && W(p + po, nm) && W(c + co, nm); }
}
}
