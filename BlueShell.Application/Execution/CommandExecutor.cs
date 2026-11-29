using BlueShell.Core.Attributes;
using BlueShell.Core.Interfaces;
using BlueShell.Core.Models;
using BlueShell.Core.State;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Application.Execution
{
    public static class CommandExecutor
    {
        public static void ExecuteCommand(RegisteredCommand command, ShellContext context, CommandLine commandLine)
        {
            if (commandLine.HelpRequested)
            {
                if (command.Implementation is IDetailedHelpProvider detailedHelpProvider)
                    PrintDetailedHelp(detailedHelpProvider, context);
                else
                    PrintBasicHelp(command.Metadata, context);

                return;
            }

            if (!EnsureArgs(command.Implementation.MinArgs, commandLine.Arguments, context))
                return;

            try
            {
                command.Implementation.Execute(context, commandLine.Arguments);
            }
            catch (Exception ex)
            {
                context.Output.WriteErrorLine($"An error occurred while executing the command: {ex.Message}");
            }
        }

        private static bool EnsureArgs(int minArgs, string[] args, ShellContext context)
        {
            if (args.Length < minArgs)
            {
                context.Output.WriteErrorLine("Too few arguments. Necessary arguments: " + minArgs);
                return false;
            }

            if (args.Any(string.IsNullOrWhiteSpace))
            {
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
