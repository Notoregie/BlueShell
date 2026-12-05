using BlueShell.Commands;
using BlueShell.Core.Attributes;
using BlueShell.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Moq;
using BlueShell.Core.Interfaces;
using BlueShell.Core.State;
using BlueShell.Application.Execution;
using BlueShell.Application.Interfaces;

namespace BlueShell.Application.Tests.Execution
{
    public class CommandExecutorTests
    {
        [Fact]
        public void TestExecuteCommand_WhenInsufficientArgumentsProvided_DoesNotExecuteCommand()
        {
            ShellContext context = new ShellContext
            {
                Output = new Mock<IOutput>().Object,
                Input = new Mock<IInput>().Object
            };
            CommandLine commandLine = new CommandLine("test", new string[] { "arg1" }, false);
            var mockCommand = new Mock<IShellCommand>();
            mockCommand.SetupGet(command => command.MinArgs)
                .Returns(2);

            RegisteredCommand registeredCommand = new RegisteredCommand
            {
                Implementation = mockCommand.Object,
                Metadata = new CommandAttribute("test", "Test command", "test <arg1> <arg2>"),
                Source = "test.dll"
            };

            CommandExecutor.ExecuteCommand(registeredCommand, context, commandLine);

            mockCommand.Verify(command => command.Execute(
                It.IsAny<ShellContext>(), 
                It.IsAny<string[]>())
            ,Times.Never);

        }
        [Fact]
        public void TestExecuteCommand_WhenHelpIsRequested_UsesDetailedHelp()
        {
            ShellContext context = new ShellContext
            {
                Output = new Mock<IOutput>().Object,
                Input = new Mock<IInput>().Object
            };
            CommandLine commandLine = new CommandLine("test", [], true);
            CommandHelp detailedHelp = new CommandHelp("usage", "description");

            var mockCommand = new Mock<IShellCommand>();
            mockCommand.SetupGet(command => command.MinArgs)
                .Returns(2);

            var detailedHelpProviderMock = mockCommand.As<IDetailedHelpProvider>();
            detailedHelpProviderMock.Setup(helpProvider => helpProvider.GetDetailedHelp())
                .Returns(detailedHelp);

            RegisteredCommand registeredCommand = new RegisteredCommand
            {
                Implementation = mockCommand.Object,
                Metadata = new CommandAttribute("test", "Test command", "test <arg1> <arg2>"),
                Source = "test.dll"
            };

            CommandExecutor.ExecuteCommand(registeredCommand, context, commandLine);

            detailedHelpProviderMock.Verify(help => help.GetDetailedHelp(), Times.Once);

            mockCommand.Verify(command => command.Execute(
                It.IsAny<ShellContext>(), 
                It.IsAny<string[]>())
            ,Times.Never);

        }

        [Fact]
        public void ExecuteCommand_WhenArgumentsAreValid_ExecutesCommandWithSameContextAndArguments()
        {
            var outputMock = new Mock<IOutput>();
            var context = new ShellContext
            {
                Output = outputMock.Object,
                Input = new Mock<IInput>().Object
            };
            var arguments = new[] { "first", "second" };
            var commandLine = new CommandLine("test", arguments, false);
            var commandMock = new Mock<IShellCommand>();
            commandMock.SetupGet(command => command.MinArgs).Returns(2);

            var registeredCommand = new RegisteredCommand
            {
                Implementation = commandMock.Object,
                Metadata = new CommandAttribute("test", "Test command", "test <arg1> <arg2>"),
                Source = "test.dll"
            };

            CommandExecutor.ExecuteCommand(registeredCommand, context, commandLine);

            commandMock.Verify(command => command.Execute(context, arguments), Times.Once);
            outputMock.Verify(output => output.WriteErrorLine(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void ExecuteCommand_WhenArgumentIsWhitespace_WritesErrorAndDoesNotExecuteCommand()
        {
            var outputMock = new Mock<IOutput>();
            var context = new ShellContext
            {
                Output = outputMock.Object,
                Input = new Mock<IInput>().Object
            };
            var commandMock = new Mock<IShellCommand>();
            commandMock.SetupGet(command => command.MinArgs).Returns(1);
            var registeredCommand = new RegisteredCommand
            {
                Implementation = commandMock.Object,
                Metadata = new CommandAttribute("test", "Test command", "test <arg>"),
                Source = "test.dll"
            };

            CommandExecutor.ExecuteCommand(
                registeredCommand,
                context,
                new CommandLine("test", new[] { " " }, false));

            outputMock.Verify(output => output.WriteErrorLine("Arguments must not be empty."), Times.Once);
            commandMock.Verify(command => command.Execute(It.IsAny<ShellContext>(), It.IsAny<string[]>()), Times.Never);
        }

        [Fact]
        public void ExecuteCommand_WhenCommandThrows_WritesExceptionMessageToOutput()
        {
            var outputMock = new Mock<IOutput>();
            var context = new ShellContext
            {
                Output = outputMock.Object,
                Input = new Mock<IInput>().Object
            };
            var commandMock = new Mock<IShellCommand>();
            commandMock.SetupGet(command => command.MinArgs).Returns(0);
            commandMock
                .Setup(command => command.Execute(context, It.IsAny<string[]>()))
                .Throws(new InvalidOperationException("command failed"));
            var registeredCommand = new RegisteredCommand
            {
                Implementation = commandMock.Object,
                Metadata = new CommandAttribute("test", "Test command", "test"),
                Source = "test.dll"
            };

            CommandExecutor.ExecuteCommand(
                registeredCommand,
                context,
                new CommandLine("test", Array.Empty<string>(), false));

            outputMock.Verify(
                output => output.WriteErrorLine("An error occurred while executing the command: command failed"),
                Times.Once);
        }
    }
}
