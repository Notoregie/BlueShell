using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Application.Interfaces
{
    public interface IOutput
    {
        void Clear();
        void Write(string message);
        void WriteLine(string message = "");
        void WriteErrorLine(string message);

        void WriteWarningLine(string message);

        void WriteSuccessLine(string message);

        void WriteInfoLine(string message);
    }
}
