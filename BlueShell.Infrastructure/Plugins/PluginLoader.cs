using BlueShell.Application.Interfaces;
using BlueShell.Application.Plugins;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BlueShell.Infrastructure.Plugins
{
    public class PluginLoader : IPluginLoader
    {
        public Assembly LoadPlugin(string assemblyFile)
        {
                return Assembly.LoadFrom(assemblyFile);
        }

        public IEnumerable<string> FindPluginAssemblies(string directoryPath)
        {
            var dllFiles = Directory.GetFiles(directoryPath, "*.dll", SearchOption.AllDirectories);
            return dllFiles;
        }
    }
}
