using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Core.Configuration
{
    public sealed class ShellConfiguration
    {
        public static ShellConfiguration Default { get; } = new(Path.Combine(AppContext.BaseDirectory, "plugins"));
        public ShellConfiguration(string pluginDirectory)
        {
            PluginDirectory = pluginDirectory;
        }

        public string PluginDirectory { get; set; }
    }
}
