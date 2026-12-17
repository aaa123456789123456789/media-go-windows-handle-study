using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32.SafeHandles;

internal static class MediaGoLauncher
{
    // Set to the absolute path of your trusted local installation before building.
    private const string Player = "";
    private const string Build191 = "E6ABBD21A861D2A5D96619B40F5A4C0435500280AC9EC1297EDDC3E3F5F32DDC";
    private const uint Query = 0x08, AdjustDefault = 0x80;
    private const int Elevation = 20, VirtualizationEnabled = 24;

    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool OpenProcessToken(IntPtr process, uint access, out SafeAccessTokenHandle token);

    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool GetTokenInformation(IntPtr token, int kind, out int value, int size, out int length);

    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool SetTokenInformation(SafeAccessTokenHandle token, int kind, ref int value, int size);

    private static int ReadFlag(IntPtr token, int kind)
    {
        int value, length;
        if (!GetTokenInformation(token, kind, out value, sizeof(int), out length))
            throw new Win32Exception();
        if (length != sizeof(int)) throw new InvalidOperationException("状態を確認できません。");
        return value;
    }

    private static void CheckPlayer(Process child, bool configure)
    {
        SafeAccessTokenHandle token;
        if (!OpenProcessToken(child.Handle, configure ? Query | AdjustDefault : Query, out token))
            throw new Win32Exception();
        using (token)
        {
            IntPtr handle = token.DangerousGetHandle();
            if (ReadFlag(handle, Elevation) != 0)
                throw new InvalidOperationException("Media Go が管理者権限で起動しています。");
            int off = 0;
            if (configure && ReadFlag(handle, VirtualizationEnabled) != off &&
                !SetTokenInformation(token, VirtualizationEnabled, ref off, sizeof(int)))
                throw new Win32Exception();
            if (ReadFlag(handle, VirtualizationEnabled) != off)
                throw new InvalidOperationException("Media Go の仮想化が有効です。");
            GC.KeepAlive(token);
        }
    }

    private static bool AlreadyOpen()
    {
        using (Process self = Process.GetCurrentProcess())
        {
            Process[] players = Process.GetProcessesByName("MediaGo");
            try
            {
                foreach (Process player in players)
                    if (player.SessionId == self.SessionId) return true;
                return false;
            }
            finally { foreach (Process player in players) player.Dispose(); }
        }
    }

    private static int Warn(string detail)
    {
        MessageBox.Show(detail, "Media Go（ハンドル対策版）", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return 1;
    }

    [STAThread]
    private static int Main(string[] args)
    {
        bool started = false;
        try
        {
            if (String.IsNullOrWhiteSpace(Player))
                return Warn("Set Player in the source to the local MediaGo.exe path and rebuild.");
            if (Player.Length < 4 || !Char.IsLetter(Player[0]) || Player[1] != ':' ||
                Player[2] != '\\' || !String.Equals(Path.GetFileName(Player), "MediaGo.exe", StringComparison.OrdinalIgnoreCase) ||
                new DriveInfo(Path.GetPathRoot(Player)).DriveType != DriveType.Fixed)
                return Warn("Expected a fixed local drive and MediaGo.exe.");
            if (args.Length != 0) return Warn("ファイルを渡さずに起動してください。");
            using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
                if (ReadFlag(identity.Token, Elevation) != 0)
                    return Warn("「管理者として実行」は使わず、通常の権限で起動してください。");
            bool first;
            using (var gate = new Mutex(false, @"Local\MediaGoLauncher.Start.Build191", out first))
            {
                if (!first) return 2;
                if (AlreadyOpen())
                    return Warn("Media Go はすでに起動中です。開いている Media Go を終了してから、このショートカットで起動してください。");

                // Keep the verified file open through launch. Never accept another executable.
                using (var file = File.OpenRead(Player))
                using (var sha = SHA256.Create())
                {
                    if (BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "") != Build191)
                        return Warn("確認済みの Media Go 3.2 Build 191 と本体が異なるため、起動を中止しました。");
                    var start = new ProcessStartInfo(Player) {
                        WorkingDirectory = Path.GetDirectoryName(Player),
                        UseShellExecute = false
                    };
                    using (Process child = Process.Start(start))
                    {
                        if (child == null) return Warn("Media Go を起動できませんでした。");
                        started = true;
                        CheckPlayer(child, true);
                        child.WaitForInputIdle(10000);
                        if (child.WaitForExit(1200)) return Warn("Media Go が起動中に終了しました。");
                        CheckPlayer(child, false);
                    }
                }
            }
            return 0;
        }
        catch (Exception e)
        {
            return Warn((started ? "対策を確認できませんでした。Media Go が開いていたら通常の手順で終了してください。"
                                 : "Media Go の起動を中止しました。") + "\n\n" + e.Message);
        }
    }
}
