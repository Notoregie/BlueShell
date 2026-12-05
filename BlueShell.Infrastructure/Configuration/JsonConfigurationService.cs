using BlueShell.Application.Configuration;
using BlueShell.Core.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace BlueShell.Infrastructure.Configuration
{
    public sealed class JsonConfigurationService : IConfigurationService
    {
        private readonly ILogger<JsonConfigurationService> _logger;

        public JsonConfigurationService(ILogger<JsonConfigurationService> logger)
        {
            _logger = logger;
        }

        public string ConfigurationFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BlueShell", "config.json");

        public ShellConfiguration LoadConfiguration()
        {
            _logger.LogInformation("Loading shell configuration from {ConfigurationFilePath}.", ConfigurationFilePath);

            if (!File.Exists(ConfigurationFilePath))
            {
                _logger.LogWarning("Configuration file {ConfigurationFilePath} does not exist. Creating the default configuration.", ConfigurationFilePath);
                var defaultConfig = ShellConfiguration.Default;
                if (!TrySaveConfiguration(defaultConfig, out string errorMessage))
                    _logger.LogWarning("Could not save the default configuration: {ErrorMessage}", errorMessage);

                return defaultConfig;
            }

            try
            {
                string json = File.ReadAllText(ConfigurationFilePath);
                ShellConfiguration configuration = JsonSerializer.Deserialize<ShellConfiguration>(json) ?? ShellConfiguration.Default;
                _logger.LogInformation("Shell configuration loaded successfully.");
                return configuration;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load shell configuration from {ConfigurationFilePath}.", ConfigurationFilePath);
                throw;
            }
        }

        public bool TrySaveConfiguration(ShellConfiguration configuration, out string errorMessage)
        {
            errorMessage = string.Empty;
            string? directoryPath = Path.GetDirectoryName(ConfigurationFilePath);
            string json = JsonSerializer.Serialize(configuration, new JsonSerializerOptions { WriteIndented = true });

            try
            {
                
                if (!string.IsNullOrEmpty(directoryPath) && !Directory.Exists(directoryPath))
                    Directory.CreateDirectory(directoryPath);

                File.WriteAllText(ConfigurationFilePath, json);
                _logger.LogInformation("Shell configuration saved to {ConfigurationFilePath}.", ConfigurationFilePath);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Failed to save configuration: {ex.Message}";
                _logger.LogError(ex, "Failed to save shell configuration to {ConfigurationFilePath}.", ConfigurationFilePath);
                return false;
            }
        }
    }
}
