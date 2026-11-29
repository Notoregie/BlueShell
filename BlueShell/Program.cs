using BlueShell.Application;
using BlueShell.Application.Commands;
using BlueShell.Application.Configuration;
using BlueShell.Application.Execution;
using BlueShell.Application.Helper;
using BlueShell.Application.Interfaces;
using BlueShell.Application.Plugins;
using BlueShell.Core.State;
using BlueShell.Infrastructure.Configuration;
using BlueShell.Infrastructure.IO;
using BlueShell.Infrastructure.Plugins;

namespace BlueShell.Cli;

internal static class Program
{
    public static void Main(string[] args)
    {
        Console.Title = "BlueShell";

        IConfigurationService jsonService = new JsonConfigurationService();
        ICommandRegistry registry = new CommandRegistry(typeof(CommandExecutor).Assembly);
        IPluginManager pluginManager = new PluginManager(new PluginLoader(), registry);
        IOutput output = new ConsoleOutput();
        IInput input = new ConsoleInput();

        var context = new ShellContext
        {
            Configuration = jsonService.LoadConfiguration(),
            Input = input,
            Output = output
        };

        var app = new ShellApplication(pluginManager, registry, context);
        app.Run();
    }
}