namespace WhatsUpLuxembourg.Modules.Parking;

public class ParkingLot
{
    public string Name { get; set; } = "";
    public int TotalSpaces { get; set; }
    public int AvailableSpaces { get; set; }
    public string Status { get; set; } = ""; // open, full, closed
    public string Trend { get; set; } = ""; // filling, emptying, stable
    public DateTime LastUpdate { get; set; }
    public double OccupancyPercent => TotalSpaces > 0 ? (1.0 - (double)AvailableSpaces / TotalSpaces) * 100 : 100;
}
