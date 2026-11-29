using BlueShell.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Application.Plugins
{
    public class PluginManager : IPluginManager
    {
        private readonly IPluginLoader _pluginLoader;
        private readonly ICommandRegistry _commandRegistry;

        public PluginManager(IPluginLoader pluginLoader, ICommandRegistry commandRegistry)
        {
            _pluginLoader = pluginLoader;
            _commandRegistry = commandRegistry;
        }

        public void LoadPlugins(string directoryPath)
        {
            var assemblies = _pluginLoader.LoadPlugins(directoryPath);
            foreach (var assembly in assemblies)
            {
                if (!_commandRegistry.RegisterFromAssembly(assembly))
                {

                }
            }
                
        }
    }
}
