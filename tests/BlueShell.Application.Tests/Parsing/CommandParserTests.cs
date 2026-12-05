using BlueShell.Application.Parsing;
using BlueShell.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Application.Tests.Parsing
{
    public class CommandParserTests
    {
        [Fact]
        public void TestParseCommandLine()
        {
            string input = "command \"arg1\" \"arg2\"";
            string expectedCommand = "command";
            var expectedArguments = new List<string> { "arg1", "arg2" };

            var commandLine = CommandParser.Parse(input);

            Assert.Equal(expectedCommand, commandLine.Command);
            Assert.Equal(expectedArguments, commandLine.Arguments);
        }

        [Fact]
        public void TestParseCommandLine_WithHelpAlias()
        {
            string input = "command help";
            string expectedCommand = "command";
            var commandLine = CommandParser.Parse(input);
            Assert.Equal(expectedCommand, commandLine.Command);
            Assert.True(commandLine.HelpRequested);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\t")]
        public void Parse_WhenInputIsEmptyOrWhitespace_ReturnsEmptyCommandLine(string input)
        {
            var result = CommandParser.Parse(input);

            Assert.Same(CommandLine.Empty, result);
        }

        [Fact]
        public void Parse_WhenCommandHasNoArguments_ReturnsCommandWithoutArguments()
        {
            var result = CommandParser.Parse("echo");

            Assert.Equal("echo", result.Command);
            Assert.Empty(result.Arguments);
            Assert.False(result.HelpRequested);
        }

        [Theory]
        [InlineData("command ?")]
        [InlineData("command help extra")]
        public void Parse_WhenHelpAliasIsUsed_IgnoresArgumentsAndRequestsHelp(string input)
        {
            var result = CommandParser.Parse(input);

            Assert.True(result.HelpRequested);
            Assert.Empty(result.Arguments);
        }

        [Fact]
        public void ParseArguments_WhenQuotesAreUnclosed_IgnoresIncompleteArgument()
        {
            var result = CommandParser.ParseArguments("command \"complete\" \"incomplete");

            Assert.Equal(new[] { "complete" }, result);
        }
    }
}
