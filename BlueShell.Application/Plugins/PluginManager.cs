using BlueShell.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Microsoft.Extensions.Logging;

namespace BlueShell.Application.Plugins
{
    public sealed class PluginManager
    {
        private readonly IPluginLoader _pluginLoader;
        private readonly ICommandRegistry _commandRegistry;
        private readonly ILogger<PluginManager> _logger;

        public PluginManager(
            IPluginLoader pluginLoader,
            ICommandRegistry commandRegistry,
            ILogger<PluginManager> logger)
        {
            _pluginLoader = pluginLoader;
            _commandRegistry = commandRegistry;
            _logger = logger;
        }

        public IReadOnlyList<PluginLoadResult> LoadPlugins(string directoryPath)
        {
            _logger.LogInformation("Loading plugins from directory {PluginDirectory}.", directoryPath);

            if (!Directory.Exists(directoryPath))
            {
                _logger.LogError("Plugin directory {PluginDirectory} does not exist.", directoryPath);
                throw new ArgumentException("Directory path does not exist.", nameof(directoryPath));
            }

            var results = new List<PluginLoadResult>();

            foreach (var assemblyFile in _pluginLoader.FindPluginAssemblies(directoryPath))
            {
                results.Add(LoadPlugin(assemblyFile));
            }

            _logger.LogInformation("Finished loading plugins from {PluginDirectory}. Processed {PluginCount} assemblies.", directoryPath, results.Count);
            return results;
        }

        private PluginLoadResult LoadPlugin(string assemblyFile)
        {
            Assembly plugin;

            try
            {
                plugin = _pluginLoader.LoadPlugin(assemblyFile);
                _logger.LogInformation("Loaded plugin assembly {AssemblyFile}.", assemblyFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load plugin assembly {AssemblyFile}.", assemblyFile);
                return new PluginLoadResult(assemblyFile, null, ex, null);
            }

            try
            {
                bool registered = _commandRegistry.TryRegisterFromAssembly(plugin, out var registrationResults);

                if (!registered)
                {
                    _logger.LogWarning("Plugin assembly {AssemblyFile} was already registered.", assemblyFile);
                    return new PluginLoadResult(assemblyFile, plugin, new InvalidOperationException("The plugin assembly was already registered."), registrationResults);
                }

                _logger.LogInformation("Registered commands from plugin assembly {AssemblyFile}.", assemblyFile);
                return new PluginLoadResult(assemblyFile, plugin, null, registrationResults);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to register commands from plugin assembly {AssemblyFile}.", assemblyFile);
                return new PluginLoadResult(assemblyFile, plugin, ex, null);
            }
        }
    }
}
