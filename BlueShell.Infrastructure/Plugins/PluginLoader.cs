using BlueShell.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BlueShell.Infrastructure.Plugins
{
    public class PluginLoader : IPluginLoader
    {
        public IEnumerable<Assembly> LoadPlugins(string directoryPath)
        {
            foreach (var dll in Directory.GetFiles(directoryPath, "*.dll"))
            {
                Assembly assembly = Assembly.LoadFrom(dll);
                yield return assembly;
            }
        }
    }
}
