using BlueShell.Application.Commands;
using BlueShell.Application.Execution;
using BlueShell.Application.Interfaces;
using BlueShell.Application.Parsing;
using BlueShell.Application.Plugins;
using BlueShell.Core.Models;
using BlueShell.Core.State;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;

namespace BlueShell.Application
{
    public class ShellApplication
    {
        private readonly ICommandRegistry _commandRegistry;
        private readonly PluginManager _pluginManager;
        private readonly ShellContext _context;
        private readonly ILogger<ShellApplication> _logger;

        public ShellApplication(
            PluginManager pluginManager,
            ICommandRegistry commandRegistry,
            ShellContext context,
            ILogger<ShellApplication> logger)
        {
            _pluginManager = pluginManager;
            _commandRegistry = commandRegistry;
            _context = context;
            _logger = logger;
        }

        public void Run()
        {
            _logger.LogInformation(
                "Shell started in working directory {WorkingDirectory} with {CommandCount} registered commands.",
                _context.WorkingDirectory,
                _commandRegistry.Commands.Count);

            DisplayCopyright();


            try
            {
                var pluginResults = _pluginManager.LoadPlugins(_context.Configuration.PluginDirectory);
                _logger.LogInformation(
                    "Plugin loading completed. Found {PluginCount} plugin assemblies.",
                    pluginResults.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Plugin loading failed for directory {PluginDirectory}.",
                    _context.Configuration.PluginDirectory);
                _context.Output.WriteErrorLine($"Error occurred while loading plugins: {ex.Message}");
            }


            while (true)
            {
                //_context.Output.WriteLine($"\nMode: {_context.CurrentMode}");
                _context.Output.WriteLine();
                _context.Output.Write(_context.WorkingDirectory + ">\t");
                string userInput = _context.Input.ReadInteractiveLine(_commandRegistry.Commands.Keys);

                if (string.IsNullOrWhiteSpace(userInput))
                {
                    _logger.LogWarning("Received an empty command input.");
                    _context.Output.WriteErrorLine("No command entered. Please enter a command.");
                    continue;
                }

                CommandLine commandLine = CommandParser.Parse(userInput);
                _logger.LogInformation("Received command {CommandId}.", commandLine.Command);

                if (!_commandRegistry.TryGetCommand(commandLine.Command, out var registeredCommand))
                {
                    _logger.LogWarning("Command {CommandId} was not found.", commandLine.Command);
                    _context.Output.WriteErrorLine($"Command '{commandLine.Command}' not found.");
                    continue;
                }

                _context.Output.WriteLine();
                CommandExecutor.ExecuteCommand(registeredCommand, _context, commandLine, _logger);
            }
        }

        private void DisplayCopyright()
        {
            _context.Output.WriteLine("BlueShell [Version 0.7]\n(c) Notoregy Corporation. All rights reserved.\n");
            _context.Output.WriteLine("Type 'help' to show all commands."); // doesn' really belong here, but it is a good place to put it for now (hopefully I dont forget)
        }

        private void DisplayLoadedPlugins(IReadOnlyList<PluginLoadResult> pluginLoadResults)
        {
            foreach (var result in pluginLoadResults)
            {
                if (result.IsSuccess)
                {
                    _context.Output.WriteInfoLine($"Successfully loaded plugin: {result.FilePath}");
                    _context.Output.WriteInfoLine(new string('-', 30));
                    DisplayLoadedCommands(result.CommandRegisterResults!); // We know this is not null because IsSuccess is true
                }
                else
                {
                    _context.Output.WriteErrorLine($"Failed to load plugin: {result.FilePath}. Error: {result.Exception?.Message}");
                }
                _context.Output.WriteLine();
            }
        }

        private void DisplayLoadedCommands(IReadOnlyList<CommandRegisterResult> commandRegistrationResults)
        {
            foreach (var result in commandRegistrationResults)
            {
                if (result.IsSuccess)
                {
                    _context.Output.WriteInfoLine($"Successfully registered command: {result.CommandName}");
                }
                else
                {
                    _context.Output.WriteErrorLine($"Failed to register command: {result.CommandName}. Error: {result.Exception?.Message}");
                }
            }
        }
    }
}
