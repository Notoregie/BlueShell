using BlueShell.Application.Commands;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BlueShell.Application.Plugins
{
    public sealed class PluginLoadResult
    {
        public PluginLoadResult(string filePath, Assembly? assembly, Exception? exception, IReadOnlyList<CommandRegisterResult>? commandRegisterResults)
        {
            FilePath = filePath;
            Assembly = assembly;
            Exception = exception;
            CommandRegisterResults = commandRegisterResults;
        }

        public string FilePath { get; }

        public Assembly? Assembly { get; }

        public Exception? Exception { get; }

        public IReadOnlyList<CommandRegisterResult>? CommandRegisterResults { get; }
        public bool IsSuccess => Assembly is not null && Exception is null;
    }
}
