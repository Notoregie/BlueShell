using BlueShell.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BlueShell.Application.Plugins
{
    public sealed class PluginManager
    {
        private readonly IPluginLoader _pluginLoader;
        private readonly ICommandRegistry _commandRegistry;
        public PluginManager(IPluginLoader pluginLoader, ICommandRegistry commandRegistry)
        {
            _pluginLoader = pluginLoader;
            _commandRegistry = commandRegistry;
        }

        public IReadOnlyList<PluginLoadResult> LoadPlugins(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                throw new ArgumentException("Directory path does not exist.", nameof(directoryPath));

            var results = new List<PluginLoadResult>();

            foreach (var assemblyFile in _pluginLoader.FindPluginAssemblies(directoryPath))
            {
                results.Add(LoadPlugin(assemblyFile));
            }

            return results;
        }

        private PluginLoadResult LoadPlugin(string assemblyFile)
        {
            Assembly plugin;

            try
            {
                plugin = _pluginLoader.LoadPlugin(assemblyFile);
            }
            catch (Exception ex)
            {
                return new PluginLoadResult(assemblyFile, null, ex, null);
            }

            try
            {
                bool registered = _commandRegistry.TryRegisterFromAssembly(plugin, out var registrationResults);

                if (!registered)
                {
                    return new PluginLoadResult(assemblyFile, plugin, new InvalidOperationException("The plugin assembly was already registered."), registrationResults);
                }

                return new PluginLoadResult(assemblyFile, plugin, null, registrationResults);
            }
            catch (Exception ex)
            {
                return new PluginLoadResult(assemblyFile, plugin, ex, null);
            }
        }
    }
}
