using BlueShell.Application.Interfaces;
using BlueShell.Core.Configuration;
using BlueShell.Core.Models;

namespace BlueShell.Core.State;

public sealed class ShellContext
{
    public ShellMode CurrentMode { get; set; } = ShellMode.Shell;

    public string WorkingDirectory { get; set; } =
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public ShellConfiguration Configuration { get; set; } = ShellConfiguration.Default;

    public required IInput Input { get; set; } 

    public required IOutput Output { get; set; }
}
