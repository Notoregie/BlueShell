using BlueShell.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Infrastructure.IO
{
    public class ConsoleOutput : IOutput
    {
        #region Color Constants
        public static readonly ConsoleColor DefaultColor = ConsoleColor.White;
        public static readonly ConsoleColor ErrorColor = ConsoleColor.Red;
        public static readonly ConsoleColor WarningColor = ConsoleColor.Yellow;
        public static readonly ConsoleColor SuccessColor = ConsoleColor.Green;
        public static readonly ConsoleColor InfoColor = ConsoleColor.Cyan;

        #endregion

        public void Clear() => Console.Clear();

        public void WriteColoredLine(string message, ConsoleColor color)
        {
            ConsoleColor previousColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            WriteLine(message);
            Console.ForegroundColor = previousColor;
        }

        public void Write(string message) => Console.Write(message);
        public void WriteLine(string message) => Console.WriteLine(message);

        public void WriteErrorLine(string message) => WriteColoredLine(message, ErrorColor);

        public void WriteWarningLine(string message) => WriteColoredLine(message, WarningColor);

        public void WriteSuccessLine(string message) => WriteColoredLine(message, SuccessColor);

        public void WriteInfoLine(string message) => WriteColoredLine(message, InfoColor);
    }
}
