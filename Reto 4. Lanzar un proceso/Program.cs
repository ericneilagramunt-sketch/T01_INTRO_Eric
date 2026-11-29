using System;
using System.Diagnostics;

var info = new ProcessStartInfo("dotnet", "--version")
{
    RedirectStandardOutput = true,
    UseShellExecute = false
};

using var p = Process.Start(info);
string salida = p.StandardOutput.ReadToEnd();
p.WaitForExit();

Console.WriteLine($"{salida} (código {p.ExitCode})");