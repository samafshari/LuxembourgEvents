namespace WhatsUpLuxembourg.Modules;

/// <summary>
/// Defines metadata for a dashboard module/plugin.
/// Each module represents one data source or feature on the terminal.
/// </summary>
public interface IModule
{
    string Name { get; }
    string Icon { get; }
    string Description { get; }
    string Route { get; }
}
