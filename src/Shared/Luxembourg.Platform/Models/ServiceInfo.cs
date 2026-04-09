namespace Luxembourg.Platform.Models;

/// <summary>
/// Defines a service in the Luxembourg.lu ecosystem.
/// </summary>
public class ServiceInfo
{
    public required string Name { get; init; }
    public required string Domain { get; init; }
    public required string Description { get; init; }
    public required string Icon { get; init; }
    public required string Color { get; init; }

    public static readonly ServiceInfo WhatsUp = new()
    {
        Name = "What's Up!",
        Domain = "whatsup.lu",
        Description = "Your Luxembourg terminal — events, transport, weather & open data",
        Icon = "▶",
        Color = "#f59e0b"
    };

    public static readonly ServiceInfo Hire = new()
    {
        Name = "Hire.lu",
        Domain = "hire.lu",
        Description = "Luxembourg jobs — find talent, find work",
        Icon = "💼",
        Color = "#3b82f6"
    };

    public static readonly ServiceInfo Offer = new()
    {
        Name = "Offer.lu",
        Domain = "offer.lu",
        Description = "Luxembourg marketplace — buy, sell, rent",
        Icon = "🏷️",
        Color = "#10b981"
    };

    public static readonly ServiceInfo Appetite = new()
    {
        Name = "Appetite.lu",
        Domain = "appetite.lu",
        Description = "Luxembourg food ordering — pickup & delivery",
        Icon = "🍽️",
        Color = "#ef4444"
    };

    public static readonly ServiceInfo[] All = { WhatsUp, Hire, Offer, Appetite };
}
