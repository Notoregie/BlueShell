using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Core.Configuration
{
    public sealed class ShellConfiguration
    {
        public static ShellConfiguration Default => new ShellConfiguration($"{AppContext.BaseDirectory}\\plugins\\");
        public ShellConfiguration(string pluginDirectory)
        {
            PluginDirectory = pluginDirectory;
        }

        public string PluginDirectory { get; set; }
    }
}
