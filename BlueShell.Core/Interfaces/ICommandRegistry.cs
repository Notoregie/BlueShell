using BlueShell.Core.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;

namespace BlueShell.Core.Interfaces
{
    public interface ICommandRegistry
    {
        IReadOnlyDictionary<string, RegisteredCommand> Commands { get; }
        void RegisterFromAssembly(Assembly assembly);
        bool TryGetCommand(string commandId, [MaybeNullWhen(false)] out RegisteredCommand registeredCommand);
    }
}
