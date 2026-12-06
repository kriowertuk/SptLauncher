using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SptLauncher.ViewModels;
using SptLauncher.Views;

namespace SptLauncher;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = new MainWindow();
            mainWindow.DataContext = new MainWindowViewModel(mainWindow);
            desktop.MainWindow = mainWindow;

            mainWindow.Closing += (_, _) =>
            {
                if (mainWindow.DataContext is MainWindowViewModel vm)
                {
                    vm.Cleanup();
                }
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}