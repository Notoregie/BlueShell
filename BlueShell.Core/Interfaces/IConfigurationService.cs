using BlueShell.Core.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlueShell.Core.Interfaces
{
    public interface IConfigurationService 
    {
        ShellConfiguration LoadConfiguration();
        bool TrySaveConfiguration(ShellConfiguration configuration, out string errorMessage);
    }
}
