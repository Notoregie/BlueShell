using BlueShell.Application;
using BlueShell.Application.Commands;
using BlueShell.Application.Configuration;
using BlueShell.Application.Execution;
using BlueShell.Application.Interfaces;
using BlueShell.Application.Plugins;
using BlueShell.Core.State;
using BlueShell.Infrastructure.Configuration;
using BlueShell.Infrastructure.IO;
using BlueShell.Infrastructure.Plugins;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace BlueShell.Cli;

internal static class Program
{
    public static void Main(string[] args)
    {
        Console.Title = "BlueShell";

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        Log.Information("Logger initialized. Base directory: {BaseDirectory}", AppContext.BaseDirectory);

        try
        {
            var services = new ServiceCollection();
            services.AddLogging(builder =>
            {
                builder.AddSerilog(Log.Logger, dispose: true);
            });

            services.AddSingleton<IConfigurationService, JsonConfigurationService>();
            services.AddSingleton<ICommandRegistry, CommandRegistry>(serviceProvider =>
            {
                return new CommandRegistry(
                    typeof(CommandExecutor).Assembly,
                    serviceProvider.GetRequiredService<ILogger<CommandRegistry>>());
            });
            services.AddSingleton<IOutput, ConsoleOutput>();
            services.AddSingleton<IInput, ConsoleInput>();
            services.AddSingleton<IPluginLoader, PluginLoader>();
            services.AddSingleton<ShellContext>(serviceProvider =>
            {
                var configurationService = serviceProvider.GetRequiredService<IConfigurationService>();

                return new ShellContext
                {
                    Configuration = configurationService.LoadConfiguration(),
                    Input = serviceProvider.GetRequiredService<IInput>(),
                    Output = serviceProvider.GetRequiredService<IOutput>()
                };
            });

            services.AddSingleton<PluginManager>();
            services.AddSingleton<ShellApplication>();
            using ServiceProvider provider = services.BuildServiceProvider();

            Log.Information("Starting BlueShell...");
            provider.GetRequiredService<ShellApplication>().Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "BlueShell unexpectedly terminated");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}