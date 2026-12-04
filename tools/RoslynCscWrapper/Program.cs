using System.Diagnostics;

var dotnetPath = Environment.ExpandEnvironmentVariables(@"%ProgramFiles%\dotnet\dotnet.exe");
var compilerPath = Environment.ExpandEnvironmentVariables(@"%ProgramFiles%\dotnet\sdk\10.0.300\Roslyn\bincore\csc.dll");

if (!File.Exists(dotnetPath))
{
    Console.Error.WriteLine("dotnet.exe not found: " + dotnetPath);
    return 1;
}

if (!File.Exists(compilerPath))
{
    Console.Error.WriteLine("Roslyn compiler not found: " + compilerPath);
    return 1;
}

var startInfo = new ProcessStartInfo
{
    FileName = dotnetPath,
    UseShellExecute = false
};

startInfo.ArgumentList.Add("exec");
startInfo.ArgumentList.Add(compilerPath);

foreach (var arg in args)
{
    startInfo.ArgumentList.Add(arg);
}

using var process = Process.Start(startInfo);
if (process == null)
{
    Console.Error.WriteLine("Failed to start Roslyn compiler process.");
    return 1;
}

process.WaitForExit();
return process.ExitCode;
