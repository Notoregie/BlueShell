using BlueShell.Application.Execution;
using BlueShell.Application.Helper;
using BlueShell.Application.Parsing;
using BlueShell.Core.Configuration;
using BlueShell.Core.Interfaces;
using BlueShell.Core.Models;
using BlueShell.Core.State;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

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

            _pluginManager.LoadPlugins(_context.Configuration.PluginDirectory);

            while (true)
            {
                ConsoleHelper.WriteColoredLine($"\nMode: {_context.CurrentMode}", ConsoleColor.Yellow);
                Console.Write(_context.WorkingDirectory + ">\t");
                string userInput = InputHelper.AutoReadLine(_commandRegistry.Commands.Keys);

                if (string.IsNullOrWhiteSpace(userInput))
                {
                    ConsoleHelper.WriteErrorLine("No command entered. Please enter a command.");
                    continue;
                }

                CommandLine commandLine = CommandParser.Parse(userInput);

                if (!_commandRegistry.TryGetCommand(commandLine.Command, out var registeredCommand))
                {
                    ConsoleHelper.WriteErrorLine($"Command '{commandLine.Command}' not found.");
                    continue;
                }

                Console.WriteLine();
                CommandExecutor.ExecuteCommand(registeredCommand, _context, commandLine);
            }
        }
    }
}
