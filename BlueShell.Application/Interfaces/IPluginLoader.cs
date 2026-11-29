using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BlueShell.Application.Interfaces
{
    public interface IPluginLoader
    {
        IEnumerable<Assembly> LoadPlugins(string directoryPath);
    }
}
