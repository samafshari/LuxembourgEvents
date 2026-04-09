namespace WhatsUpLuxembourg.Modules.Transport;

public class Departure
{
    public string Line { get; set; } = "";
    public string Direction { get; set; } = "";
    public string DepartureTime { get; set; } = "";
    public int DelayMinutes { get; set; }
    public string Product { get; set; } = ""; // Bus, Train, Tram
    public string Stop { get; set; } = "";
}

public class TransportStop
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
