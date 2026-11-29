using BlueShell.Application.Execution;
using BlueShell.Application.Interfaces;
using BlueShell.Application.Parsing;
using BlueShell.Core.Models;
using BlueShell.Core.State;

namespace BlueShell.Application
{
    public class ShellApplication
    {
        private readonly IPluginManager _pluginManager;
        private readonly ICommandRegistry _commandRegistry;
        private readonly ShellContext _context;

        public ShellApplication(IPluginManager pluginManager, ICommandRegistry commandRegistry, ShellContext context)
        {
            _pluginManager = pluginManager;
            _commandRegistry = commandRegistry;
            _context = context;
        }

        public void Run()
        {
            DisplayCopyright();
            //_pluginManager.LoadPlugins(_context.Configuration.PluginDirectory);





            while (true)
            {
                _context.Output.WriteLine($"\nMode: {_context.CurrentMode}");
                _context.Output.Write(_context.WorkingDirectory + ">\t");
                string userInput = _context.Input.ReadInteractiveLine(_commandRegistry.Commands.Keys);

                if (string.IsNullOrWhiteSpace(userInput))
                {
                    _context.Output.WriteErrorLine("No command entered. Please enter a command.");
                    continue;
                }

                CommandLine commandLine = CommandParser.Parse(userInput);

                if (!_commandRegistry.TryGetCommand(commandLine.Command, out var registeredCommand))
                {
                    _context.Output.WriteErrorLine($"Command '{commandLine.Command}' not found.");
                    continue;
                }

                _context.Output.WriteLine();
                CommandExecutor.ExecuteCommand(registeredCommand, _context, commandLine);
            }
        }

        private void DisplayCopyright()
        {
            _context.Output.WriteLine("BlueShell [Version 0.7]\n(c) Notoregy Corporation. All rights reserved.\n");
            _context.Output.WriteLine("Type 'help' to show all commands.");
        }
    }
}
