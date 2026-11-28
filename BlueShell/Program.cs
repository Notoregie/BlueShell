using BlueShell.Application;
using BlueShell.Application.Commands;
using BlueShell.Application.Execution;
using BlueShell.Application.Helper;
using BlueShell.Application.Plugins;
using BlueShell.Core.State;
using BlueShell.Infrastructure.Configuration;
using BlueShell.Infrastructure.Plugins;

namespace BlueShell.Cli;

internal static class Program
{
    public static void Main(string[] args)
    {
        StartUp();

        var jsonService = new JsonConfigurationService();

        var registry = new CommandRegistry(typeof(CommandExecutor).Assembly);
        var pluginManager = new PluginManager(new PluginLoader(), registry);
        var context = new ShellContext
        {
            Configuration = jsonService.LoadConfiguration()
        };

        var app = new ShellApplication(pluginManager, registry, context);
        app.Run();
    }

    private static void StartUp()
    {
        Console.Title = "BlueShell";
        ConsoleHelper.ShowTitelbar();
    }
}