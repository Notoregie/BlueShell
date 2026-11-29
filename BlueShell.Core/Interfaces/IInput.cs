using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Application.Interfaces
{
    public interface IInput
    {
        string ReadLine();
        ConsoleKeyInfo ReadKey(bool intercept = false);

        /// <summary>
        /// Reads an interactive console line with tab completion, history navigation,
        /// and basic input editing.
        /// </summary>
        /// <param name="options">
        /// Available options for tab completion.
        /// </param>
        /// <returns>The line confirmed by the user.</returns>
        string ReadInteractiveLine(IEnumerable<string> options);
    }
}
