namespace WhatsUpLuxembourg.Modules.BikeSharing;

public class BikeStation
{
    public string Name { get; set; } = "";
    public int AvailableBikes { get; set; }
    public int AvailableDocks { get; set; }
    public int TotalDocks { get; set; }
    public bool IsOpen { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
