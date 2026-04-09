namespace WhatsUpLuxembourg.Modules.Events;

public class LuxEvent
{
    public string Title { get; set; } = "";
    public string Address { get; set; } = "";
    public DateTime StartDate { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
