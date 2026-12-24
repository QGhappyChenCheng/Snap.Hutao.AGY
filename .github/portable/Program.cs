using System.Diagnostics;
using System.Runtime.InteropServices;

internal static class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int MessageBoxW(nint window, string text, string caption, uint type);

    private static int Main(string[] args)
    {
        try
        {
            string folder = Path.GetDirectoryName(Environment.ProcessPath!)!;
            string app = Path.Combine(folder, "App");
            string executable = Path.Combine(app, "Snap.Hutao.Remastered.exe");
            string profile = Path.Combine(folder, "Snap.Hutao.Data");
            if (!File.Exists(executable) || !File.Exists(Path.Combine(app, "resources.pri")))
            {
                throw new FileNotFoundException("未找到 App 目录下的程序或资源文件，请完整解压便携包后运行。", executable);
            }

            Directory.CreateDirectory(profile);
            var start = new ProcessStartInfo(executable)
            {
                WorkingDirectory = app,
                UseShellExecute = false,
            };
            start.Environment["SNAP_HUTAO_PROFILE_ROOT"] = profile;
            foreach (string arg in args)
            {
                start.ArgumentList.Add(arg);
            }

            using Process? child = Process.Start(start);
            if (child is null)
            {
                throw new InvalidOperationException("无法启动 Snap Hutao Remastered。");
            }

            return 0;
        }
        catch (Exception ex)
        {
            if (OperatingSystem.IsWindows())
            {
                MessageBoxW(0, ex.Message, "Snap Hutao Remastered 便携版 (0.1.1.261224)", 0x10);
            }
            else
            {
                Console.Error.WriteLine(ex);
            }

            return 1;
        }
    }
}
