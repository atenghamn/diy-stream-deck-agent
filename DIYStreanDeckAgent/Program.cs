using System.Diagnostics;
using System.IO.Ports;
using System.Runtime.InteropServices;

// Find the right port (like COM3 on Win, /dev/ttyACM0 on Linux)
var portName = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "COM3" : "/dev/ttyACM0";
using var port = new SerialPort(portName, 115200);
port.Open();

Console.WriteLine($"Listening on {portName}...");

while (true)
{
    var command = port.ReadLine().Trim();
    Console.WriteLine($"Received: {command}");

    switch (command)
    {
        case "RIDER":
            LaunchApp(win: "rider64.exe", linux: "rider");
            break;
        case "VIVALDI":
            LaunchApp(win: "vivaldi.exe", linux: "vivaldi-stable");
            break;
        case "TEAMS":
            // Teams likely to start via protocol
            LaunchUrl("msteams:/"); 
            break;
    }
}

void LaunchApp(string win, string linux)
{
    var cmd = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? win : linux;
    Process.Start(new ProcessStartInfo(cmd) { UseShellExecute = true });
}

void LaunchUrl(string url)
{
    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
}