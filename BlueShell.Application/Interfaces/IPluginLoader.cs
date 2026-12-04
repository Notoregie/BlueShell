using BlueShell.Application.Plugins;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BlueShell.Application.Interfaces
{
    public interface IPluginLoader
    {
        Assembly LoadPlugin(string assemblyFile);


        /// <exception cref="DirectoryNotFoundException"></exception>
        /// <exception cref="UnauthorizedAccessException"></exception>
        IEnumerable<string> FindPluginAssemblies(string directoryPath);
    }
}
