using System;
using System.Diagnostics;
using System.IO;

class OpenCs
{
    static void Main(string[] args)
    {
        string dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
        string root = Path.GetDirectoryName(dir);
        string sln = "";
        try
        {
            string[] found = Directory.GetFiles(root, "*.sln");
            if (found.Length > 0) sln = found[0];
        }
        catch { }

        try
        {
            if (sln.Length > 0)
            {
                ProcessStartInfo fix = new ProcessStartInfo("powershell",
                    "-NoProfile -ExecutionPolicy Bypass -File \"" + Path.Combine(dir, "fix_sln.ps1") + "\" \"" + sln + "\"");
                fix.UseShellExecute = false;
                fix.CreateNoWindow = true;
                Process p = Process.Start(fix);
                p.WaitForExit(15000);
            }
        }
        catch { }

        string dev = @"C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe";
        if (!File.Exists(dev))
            dev = @"C:\Program Files (x86)\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe";
        if (!File.Exists(dev))
            return;

        ProcessStartInfo psi = new ProcessStartInfo(dev);
        string a = "";
        for (int i = 0; i < args.Length; i++)
        {
            if (a.Length > 0) a += " ";
            a += "\"" + args[i] + "\"";
        }
        psi.Arguments = a;
        psi.UseShellExecute = true;
        Process.Start(psi);
    }
}