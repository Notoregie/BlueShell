using BlueShell.Application.Configuration;
using BlueShell.Core.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace BlueShell.Infrastructure.Configuration
{
    public sealed class JsonConfigurationService : IConfigurationService
    {
        public string ConfigurationFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BlueShell", "config.json");

        public ShellConfiguration LoadConfiguration()
        {
            if (!File.Exists(ConfigurationFilePath))
            {
                var defaultConfig = ShellConfiguration.Default;
                TrySaveConfiguration(defaultConfig, out _);
                return defaultConfig;
            }

            string json = File.ReadAllText(ConfigurationFilePath);
            return JsonSerializer.Deserialize<ShellConfiguration>(json) ?? ShellConfiguration.Default;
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
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Failed to save configuration: {ex.Message}";
                return false;
            }
        }
    }
}
