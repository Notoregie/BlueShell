using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Application.Interfaces
{
    public interface IPluginManager
    {
        void LoadPlugins(string directoryPath);
    }
}
