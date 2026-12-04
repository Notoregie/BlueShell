using BlueShell.Application.Commands;
using BlueShell.Core.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;

namespace BlueShell.Application.Interfaces
{
    public interface ICommandRegistry
    {
        IReadOnlyDictionary<string, RegisteredCommand> Commands { get; }

        /// <summary>
        /// Tries to register commands from the specified assembly. 
        /// If the assembly has already been registered, it will not be registered again.
        /// </summary>
        /// <param name="assembly">The assembly from which to register commands.</param>
        /// <param name="results">The list to populate with registration results.</param>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns><see langword="true"/> if the assembly was registered, <see langword="false"/> if it was already registered.</returns>
        bool TryRegisterFromAssembly(Assembly assembly, out List<CommandRegisterResult> results);
        bool TryGetCommand(string commandId, [MaybeNullWhen(false)] out RegisteredCommand registeredCommand);
    }
}
