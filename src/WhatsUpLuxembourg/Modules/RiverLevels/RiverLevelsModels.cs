namespace WhatsUpLuxembourg.Modules.RiverLevels;

public class RiverStation
{
    public string River { get; set; } = "";
    public string Station { get; set; } = "";
    public double Level { get; set; } // cm
    public double NormalLevel { get; set; } // cm
    public double FloodLevel { get; set; } // cm
    public string AlertLevel { get; set; } = ""; // normal, watch, warning, danger
    public double Trend { get; set; } // cm/h positive = rising
    public DateTime LastUpdate { get; set; }
}
