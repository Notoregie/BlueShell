using BlueShell.Application.Interfaces;
using BlueShell.Application.Plugins;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Microsoft.Extensions.Logging;

namespace BlueShell.Infrastructure.Plugins
{
    public class PluginLoader : IPluginLoader
    {
        private readonly ILogger<PluginLoader> _logger;

        public PluginLoader(ILogger<PluginLoader> logger)
        {
            _logger = logger;
        }

        public Assembly LoadPlugin(string assemblyFile)
        {
            _logger.LogDebug("Loading plugin assembly from {AssemblyFile}.", assemblyFile);
            return Assembly.LoadFrom(assemblyFile);
        }

        public IEnumerable<string> FindPluginAssemblies(string directoryPath)
        {
            var dllFiles = Directory.GetFiles(directoryPath, "*.dll", SearchOption.AllDirectories);
            _logger.LogInformation("Found {AssemblyCount} plugin assembly candidates in {PluginDirectory}.", dllFiles.Length, directoryPath);
            return dllFiles;
        }
    }
}
