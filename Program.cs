using Avalonia;
using System;

namespace SptLauncher;

class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            // .WithDeveloperTools() <--- УДАЛИ ЭТУ СТРОКУ
            .LogToTrace();
}