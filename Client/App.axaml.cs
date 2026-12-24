using System;
using System.Reflection;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Client.Helpers;
using Client.ViewModels;
using Client.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Client;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var builder = Host.CreateApplicationBuilder();

            builder.Configuration.AddUserSecrets(
                Assembly.GetExecutingAssembly());

            var connectionString =
                builder.Configuration.GetConnectionString("pgsql")
                ?? throw new InvalidOperationException(
                    "Connection string saknas.");

            var collection = new ServiceCollection();

            collection.AddApplicationServices(connectionString);

            collection.AddSingleton<SuppliersViewModel>();
            collection.AddSingleton<IngredientsViewModel>();
            collection.AddSingleton<MainViewModel>();

            _serviceProvider = collection.BuildServiceProvider();

            desktop.MainWindow = new MainWindow
            {
                DataContext = _serviceProvider
                    .GetRequiredService<MainViewModel>()
            };

            desktop.Exit += (_, _) => _serviceProvider.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }
}