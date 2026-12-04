using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Application.Commands
{
    public sealed class CommandRegisterResult
    {
        private CommandRegisterResult(string commandName, Exception? exception)
        {
            CommandName = commandName;
            Exception = exception;
        }
        public string CommandName { get; }
        public Exception? Exception { get; }
        public bool IsSuccess => Exception is null;
        public static CommandRegisterResult Success(string commandName) => new CommandRegisterResult(commandName, null);
        public static CommandRegisterResult Failure(string commandName, Exception exception) => new CommandRegisterResult(commandName, exception);
    }
}
