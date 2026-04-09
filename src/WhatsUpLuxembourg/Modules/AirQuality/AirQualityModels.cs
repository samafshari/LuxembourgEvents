namespace WhatsUpLuxembourg.Modules.AirQuality;

public class AirQualityData
{
    public int Aqi { get; set; }
    public string Level { get; set; } = "";
    public string Color { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public string Station { get; set; } = "";
    public List<Pollutant> Pollutants { get; set; } = new();
}

public class Pollutant
{
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public double Value { get; set; }
    public string Unit { get; set; } = "µg/m³";
    public double Limit { get; set; }
}
