using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BlueShell.Core.Interfaces
{
    public interface IPluginLoader
    {
        IEnumerable<Assembly> LoadPlugins(string directoryPath);
    }
}
