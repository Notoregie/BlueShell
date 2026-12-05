using BlueShell.Core.Attributes;
using BlueShell.Core.Interfaces;
using BlueShell.Core.Models;
using BlueShell.Core.State;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Application.Execution
{
    public static class CommandExecutor
    {
        public static void ExecuteCommand(RegisteredCommand command, ShellContext context, CommandLine commandLine)
        {
            ExecuteCommand(command, context, commandLine, NullLogger.Instance);
        }

        public static void ExecuteCommand(
            RegisteredCommand command,
            ShellContext context,
            CommandLine commandLine,
            ILogger logger)
        {
            if (commandLine.HelpRequested)
            {
                logger.LogInformation("Displaying help for command {CommandId}.", command.Metadata.Id);

                if (command.Implementation is IDetailedHelpProvider detailedHelpProvider)
                    PrintDetailedHelp(detailedHelpProvider, context);
                else
                    PrintBasicHelp(command.Metadata, context);

                return;
            }

            if (!EnsureArgs(command.Metadata.Id, command.Implementation.MinArgs, commandLine.Arguments, context, logger))
                return;

            try
            {
                logger.LogInformation(
                    "Executing command {CommandId} with {ArgumentCount} arguments.",
                    command.Metadata.Id,
                    commandLine.Arguments.Length);

                command.Implementation.Execute(context, commandLine.Arguments);
                logger.LogInformation("Command {CommandId} completed successfully.", command.Metadata.Id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Command {CommandId} failed.", command.Metadata.Id);
                context.Output.WriteErrorLine($"An error occurred while executing the command: {ex.Message}");
            }
        }

        private static bool EnsureArgs(
            string commandId,
            int minArgs,
            string[] args,
            ShellContext context,
            ILogger logger)
        {
            if (args.Length < minArgs)
            {
                logger.LogWarning(
                    "Command {CommandId} was rejected because it requires at least {MinimumArguments} arguments but received {ArgumentCount}.",
                    commandId,
                    minArgs,
                    args.Length);
                context.Output.WriteErrorLine("Too few arguments. Necessary arguments: " + minArgs);
                return false;
            }

            if (args.Any(string.IsNullOrWhiteSpace))
            {
                logger.LogWarning("Command {CommandId} was rejected because it contains an empty argument.", commandId);
                context.Output.WriteErrorLine("Arguments must not be empty.");
                return false;
            }

            return true;
        }

        private static void PrintDetailedHelp(IDetailedHelpProvider detailedHelpProvider, ShellContext context)
        {
            var help = detailedHelpProvider.GetDetailedHelp();
            context.Output.WriteInfoLine($"Usage: {help.Usage}");
            context.Output.WriteInfoLine($"Description: {help.Description}");
            if (help.Examples != null && help.Examples.Count > 0)
            {
                context.Output.WriteInfoLine("Examples:");
                foreach (var example in help.Examples)
                    context.Output.WriteInfoLine(example);
            }
            if (help.Notes != null && help.Notes.Count > 0)
            {
                context.Output.WriteInfoLine("Notes:");
                foreach (var note in help.Notes)
                    context.Output.WriteInfoLine(note);
            }
        }

        private static void PrintBasicHelp(CommandAttribute commandAttribute, ShellContext context)
        {
            context.Output.WriteInfoLine($"Usage: {commandAttribute.Usage}");
            context.Output.WriteInfoLine($"Description: {commandAttribute.Description}");
        }
    }
}
