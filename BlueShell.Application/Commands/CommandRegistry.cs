using BlueShell.Application.Helper;
using BlueShell.Application.Interfaces;
using BlueShell.Commands;
using BlueShell.Core.Attributes;
using BlueShell.Core.Interfaces;
using BlueShell.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;

namespace BlueShell.Application.Commands
{
    public sealed class CommandRegistry : ICommandRegistry
    {
        private readonly HashSet<Assembly> _registeredAssemblies = new();
        private readonly Dictionary<string, RegisteredCommand> _commands = new(StringComparer.OrdinalIgnoreCase);
        public IReadOnlyDictionary<string, RegisteredCommand> Commands => _commands;

        public CommandRegistry(Assembly assembly)
        {
            TryRegisterFromAssembly(assembly, out _);
        }

        public bool TryRegisterFromAssembly(Assembly assembly, out List<CommandRegisterResult> results)
        {
            results = new List<CommandRegisterResult>();

            if (!_registeredAssemblies.Add(assembly))
                return false;


            IEnumerable<Type> commandTypes;

            try
            {
                commandTypes = assembly.GetTypes().Where(command => IsCommand(command) && HasParameterlessConstructor(command));
            }
            catch (ReflectionTypeLoadException ex)
            {
                var loaderExceptions = ex.LoaderExceptions.Where(e => e is not null).Select(e => e!.Message);
                throw new InvalidOperationException($"Failed to load types from assembly '{assembly.FullName}'. Loader exceptions: {string.Join("; ", loaderExceptions)}", ex);
            }
            catch (ArgumentNullException ex)
            {
                throw new ArgumentNullException($"The assembly '{assembly.FullName}' is null.", ex);
            }

            foreach (var commandType in commandTypes)
            {
                results.Add(RegisterCommand(commandType));
            }
            return true;
        }

        private CommandRegisterResult RegisterCommand(Type commandType)
        {
            CommandAttribute attribute = commandType.GetCustomAttribute<CommandAttribute>()!; // We know this is not null because of the filter in RegisterCommandsFromAssembly from IsCommand
            string commandId = attribute.Id;


            if (string.IsNullOrWhiteSpace(commandId))
                return CommandRegisterResult.Failure("Empty ID", new InvalidOperationException("The command ID cannot be null or whitespace."));

            if (_commands.ContainsKey(commandId))
                return CommandRegisterResult.Failure(commandId, new InvalidOperationException("A command with this ID has already been registered."));

            IShellCommand? commandInstance = CreateCommand(commandType);

            if (commandInstance is null)
                return CommandRegisterResult.Failure(commandId, new InvalidOperationException("Failed to create an instance of the command."));

            _commands[commandId] = new RegisteredCommand
            {
                Metadata = attribute,
                Implementation = commandInstance,
                Source = commandType.Assembly.GetName().Name ?? "Unknown Assembly"
            };
            return CommandRegisterResult.Success(commandId);
        }

        private IShellCommand? CreateCommand(Type commandType)
        {
            //Exception handling for HelpCommand to pass the registered commands to its constructor
            if (commandType == typeof(HelpCommand))
                return new HelpCommand(() => Commands.Values);

            IShellCommand? shellCommand;

            try
            {
                shellCommand = Activator.CreateInstance(commandType) as IShellCommand;
            }
            catch
            {
                shellCommand = null;
            }

            return shellCommand;
        }

        private bool IsCommand(Type type)
        {
            return typeof(IShellCommand).IsAssignableFrom(type) 
                && !type.IsAbstract 
                && !type.IsInterface 
                && type.GetCustomAttribute<CommandAttribute>() is not null;
        }

        private bool HasParameterlessConstructor(Type type)
        {
            return type.GetConstructor(Type.EmptyTypes) is not null;
        }

        public bool TryGetCommand(string commandId, [MaybeNullWhen(false)]out RegisteredCommand registeredCommand)
        {
            return _commands.TryGetValue(commandId, out registeredCommand);
        }
    }
}
