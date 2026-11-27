using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SyloDesktop.ViewModels;
using SyloDesktop.Views;
using SyloDesktop.Services;
using System.Threading.Tasks;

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
            var options = new SyloProcessOptions
            {
                FileName = "sylo",
                Arguments = "server",
                RequestTimeout = null,
            };

            SyloProcessService sylo = new SyloProcessService(options);

            Task.Run(() => sylo.StartAsync()).GetAwaiter().GetResult();

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(sylo),
            };

            desktop.Exit += (_, _) =>
            {
                Task.Run(async () => {
                    await sylo.InvokeAsync("shutdown", new object?[] {});
                    await sylo.InvokeAsync("exit", new object?[] {});
                }).GetAwaiter().GetResult();

                sylo.DisposeAsync().AsTask().GetAwaiter().GetResult();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}