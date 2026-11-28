using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SyloDesktop.ViewModels;
using SyloDesktop.Views;
using SyloDesktop.Services;

namespace SyloDesktop;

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
            SyloClient sylo = new SyloClient();

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(sylo),
            };

            desktop.Startup += async (_, _) => await sylo.Initialize();
            desktop.Exit += async (_, _) => await sylo.Shutdown();
        }

        base.OnFrameworkInitializationCompleted();
    }
}